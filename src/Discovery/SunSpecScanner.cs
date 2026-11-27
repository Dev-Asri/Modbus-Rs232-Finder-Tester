using System.Globalization;
using ModbusStudio.Core.Decoding;
using ModbusStudio.Core.Interfaces;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Discovery;

/// <summary>
/// Scans Modbus Holding Registers for the SunSpec "SunS" (0x53756E53) signature
/// and walks the SunSpec Model ID + Length chain, decoding Model 1 and Scale Factors.
/// </summary>
public sealed class SunSpecScanner
{
    private static readonly ushort[] DefaultCandidateAddresses = [40000, 50000, 0];

    public async Task<SunSpecScanResult> ScanAsync(
        IModbusTransport transport,
        byte unitId,
        ushort? customBaseAddress = null,
        CancellationToken cancellationToken = default)
    {
        ushort[] candidates = customBaseAddress.HasValue
            ? new[] { customBaseAddress.Value }.Concat(DefaultCandidateAddresses).Distinct().ToArray()
            : DefaultCandidateAddresses;

        ushort? foundBase = null;
        foreach (ushort addr in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                ushort[] sig = await transport.ReadHoldingRegistersAsync(unitId, addr, 2, cancellationToken).ConfigureAwait(false);
                if (sig.Length == 2 && sig[0] == 0x5375 && sig[1] == 0x6E53)
                {
                    foundBase = addr;
                    break;
                }
            }
            catch (Exception) when (!cancellationToken.IsCancellationRequested)
            {
                // Address not mapped, timed out, or not SunSpec; try next candidate.
            }
        }

        if (!foundBase.HasValue)
        {
            return new SunSpecScanResult
            {
                Found = false,
                Message = "Cihazda SunSpec 'SunS' imzası (0x53756E53) 40000, 50000 veya 0 adreslerinde bulunamadı. (Not: SunSpec yalnızca Solar İnverter ve SunSpec uyumlu Enerji Analizörlerinde bulunur; standart cihazlar için sağdaki Register Adres Tarayıcıyı kullanın.)"
            };
        }

        var models = new List<SunSpecModelBlock>();
        string manufacturer = string.Empty;
        string model = string.Empty;
        string version = string.Empty;
        string serial = string.Empty;

        int cursor = foundBase.Value + 2;
        for (int guard = 0; guard < 64 && cursor <= ushort.MaxValue - 2; guard++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ushort[] header;
            try
            {
                header = await transport.ReadHoldingRegistersAsync(unitId, (ushort)cursor, 2, cancellationToken).ConfigureAwait(false);
            }
            catch (ModbusProtocolException)
            {
                break;
            }

            ushort modelId = header[0];
            ushort blockLen = header[1];
            if (modelId == 0xFFFF)
                break;

            ushort payloadStart = (ushort)(cursor + 2);
            ushort[] raw = blockLen > 0
                ? await ReadBlockChunkedAsync(transport, unitId, payloadStart, blockLen, cancellationToken).ConfigureAwait(false)
                : Array.Empty<ushort>();

            var decodedPoints = DecodeKnownModel(modelId, payloadStart, raw, ref manufacturer, ref model, ref version, ref serial);
            models.Add(new SunSpecModelBlock
            {
                ModelId = modelId,
                StartAddress = (ushort)cursor,
                Length = blockLen,
                ModelName = GetModelName(modelId),
                RawRegisters = raw,
                Points = decodedPoints
            });

            cursor += 2 + blockLen;
        }

        return new SunSpecScanResult
        {
            Found = true,
            BaseAddress = foundBase.Value,
            Manufacturer = manufacturer,
            Model = model,
            Version = version,
            SerialNumber = serial,
            Models = models,
            Message = $"SunSpec bulundu (Taban adres: {foundBase.Value}, {models.Count} model)."
        };
    }

    private static async Task<ushort[]> ReadBlockChunkedAsync(
        IModbusTransport transport,
        byte unitId,
        ushort start,
        ushort count,
        CancellationToken ct)
    {
        var result = new ushort[count];
        int offset = 0;
        while (offset < count)
        {
            ushort chunk = (ushort)Math.Min(125, count - offset);
            ushort[] regs = await transport.ReadHoldingRegistersAsync(unitId, (ushort)(start + offset), chunk, ct).ConfigureAwait(false);
            regs.CopyTo(result, offset);
            offset += chunk;
        }
        return result;
    }

    private static List<SunSpecDecodedPoint> DecodeKnownModel(
        ushort modelId,
        ushort payloadStart,
        ushort[] raw,
        ref string manufacturer,
        ref string model,
        ref string version,
        ref string serial)
    {
        var points = new List<SunSpecDecodedPoint>();

        if (modelId == 1 && raw.Length >= 64)
        {
            manufacturer = DataDecoder.DecodeAscii(raw.AsSpan(0, 16), ByteOrder.ABCD);
            model = DataDecoder.DecodeAscii(raw.AsSpan(16, 16), ByteOrder.ABCD);
            string options = DataDecoder.DecodeAscii(raw.AsSpan(32, 8), ByteOrder.ABCD);
            version = DataDecoder.DecodeAscii(raw.AsSpan(40, 8), ByteOrder.ABCD);
            serial = DataDecoder.DecodeAscii(raw.AsSpan(48, 16), ByteOrder.ABCD);

            points.Add(new SunSpecDecodedPoint { Name = "Üretici (Mn)", Address = payloadStart, RawValue = manufacturer, ScaledValue = manufacturer });
            points.Add(new SunSpecDecodedPoint { Name = "Model (Md)", Address = (ushort)(payloadStart + 16), RawValue = model, ScaledValue = model });
            points.Add(new SunSpecDecodedPoint { Name = "Seçenekler (Opt)", Address = (ushort)(payloadStart + 32), RawValue = options, ScaledValue = options });
            points.Add(new SunSpecDecodedPoint { Name = "Sürüm (Vr)", Address = (ushort)(payloadStart + 40), RawValue = version, ScaledValue = version });
            points.Add(new SunSpecDecodedPoint { Name = "Seri No (SN)", Address = (ushort)(payloadStart + 48), RawValue = serial, ScaledValue = serial });
            return points;
        }

        if (modelId is >= 201 and <= 204 && raw.Length >= 10)
        {
            points.Add(DecodeWithSf("Akım (A)", payloadStart, raw[0], unchecked((short)raw[1]), "A"));
            points.Add(DecodeWithSf("Faz Gerilimi (PhV)", (ushort)(payloadStart + 2), raw[2], unchecked((short)raw[3]), "V"));
            points.Add(DecodeWithSf("Frekans (Hz)", (ushort)(payloadStart + 4), raw[4], unchecked((short)raw[5]), "Hz"));
            points.Add(DecodeWithSf("Aktif Güç (W)", (ushort)(payloadStart + 6), unchecked((short)raw[6]), unchecked((short)raw[7]), "W"));
            points.Add(DecodeWithSf("Güç Faktörü (PF)", (ushort)(payloadStart + 8), unchecked((short)raw[8]), unchecked((short)raw[9]), ""));
            return points;
        }

        for (int i = 0; i < raw.Length; i++)
        {
            points.Add(new SunSpecDecodedPoint
            {
                Name = $"Reg[{i}]",
                Address = (ushort)(payloadStart + i),
                RawValue = $"0x{raw[i]:X4} ({raw[i]})",
                ScaledValue = raw[i].ToString(CultureInfo.InvariantCulture)
            });
        }

        return points;
    }

    private static SunSpecDecodedPoint DecodeWithSf(string name, ushort address, double rawVal, short scaleFactor, string unit)
    {
        double scaled = scaleFactor is >= -10 and <= 10
            ? rawVal * Math.Pow(10, scaleFactor)
            : rawVal;

        return new SunSpecDecodedPoint
        {
            Name = name,
            Address = address,
            RawValue = $"{rawVal} (SF={scaleFactor})",
            ScaledValue = scaled.ToString("0.###", CultureInfo.InvariantCulture),
            Unit = unit
        };
    }

    private static string GetModelName(ushort modelId) => modelId switch
    {
        1 => "Ortak Model (Common)",
        101 => "Tek Faz İnverter",
        103 => "Üç Faz İnverter",
        201 => "Tek Faz Sayaç",
        203 => "Üç Faz Yıldız Sayaç (Wye Meter)",
        204 => "Üç Faz Üçgen Sayaç (Delta Meter)",
        _ => $"SunSpec Model {modelId}"
    };
}
