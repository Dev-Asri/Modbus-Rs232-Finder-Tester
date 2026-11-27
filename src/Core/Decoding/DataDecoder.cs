using System.Globalization;
using System.Text;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Core.Decoding;

/// <summary>
/// Live multi-type preview snapshot for 1 to 4 raw Modbus registers.
/// </summary>
public sealed class InspectorSnapshot
{
    public string RawHex { get; init; } = "-";
    public string Int16 { get; init; } = "-";
    public string UInt16 { get; init; } = "-";
    public string Int32Abcd { get; init; } = "-";
    public string Int32Cdab { get; init; } = "-";
    public string UInt32Abcd { get; init; } = "-";
    public string Float32Abcd { get; init; } = "-";
    public string Float32Cdab { get; init; } = "-";
    public string Float32Dcba { get; init; } = "-";
    public string Float32Badc { get; init; } = "-";
    public string Float64Abcd { get; init; } = "-";
    public string Binary { get; init; } = "-";
    public string Ascii { get; init; } = "-";
}

/// <summary>
/// Decodes raw Modbus registers and coils into typed engineering values and formatted strings.
/// </summary>
public static class DataDecoder
{
    public static PollResult DecodeRegister(RegisterDefinition definition, ReadOnlySpan<ushort> rawRegisters)
    {
        if (rawRegisters.Length == 0)
        {
            return new PollResult
            {
                RegisterId = definition.Id,
                IsSuccess = false,
                ErrorMessage = "Register verisi boş."
            };
        }

        string rawDisplay = string.Join(" ", rawRegisters.ToArray().Select(r => $"0x{r:X4}"));
        double? numericValue = null;
        string displayValue;
        string bitSummary = string.Empty;

        try
        {
            switch (definition.DataType)
            {
                case ModbusDataType.Bool:
                    bool flag = rawRegisters[0] != 0;
                    numericValue = flag ? 1.0 : 0.0;
                    displayValue = flag ? "1 (AÇIK)" : "0 (KAPALI)";
                    break;

                case ModbusDataType.Int16:
                    numericValue = Scaler.Apply(EndianConverter.ToInt16(rawRegisters[0], definition.ByteOrder), definition.Scale, definition.Offset);
                    displayValue = FormatNumber(numericValue.Value, definition.Scale);
                    break;

                case ModbusDataType.UInt16:
                    numericValue = Scaler.Apply(EndianConverter.ToUInt16(rawRegisters[0], definition.ByteOrder), definition.Scale, definition.Offset);
                    displayValue = FormatNumber(numericValue.Value, definition.Scale);
                    break;

                case ModbusDataType.Int32:
                    EnsureLength(rawRegisters, 2, definition.DataType);
                    numericValue = Scaler.Apply(EndianConverter.ToInt32(rawRegisters, definition.ByteOrder), definition.Scale, definition.Offset);
                    displayValue = FormatNumber(numericValue.Value, definition.Scale);
                    break;

                case ModbusDataType.UInt32:
                    EnsureLength(rawRegisters, 2, definition.DataType);
                    numericValue = Scaler.Apply(EndianConverter.ToUInt32(rawRegisters, definition.ByteOrder), definition.Scale, definition.Offset);
                    displayValue = FormatNumber(numericValue.Value, definition.Scale);
                    break;

                case ModbusDataType.Float32:
                    EnsureLength(rawRegisters, 2, definition.DataType);
                    numericValue = Scaler.Apply(EndianConverter.ToFloat32(rawRegisters, definition.ByteOrder), definition.Scale, definition.Offset);
                    displayValue = double.IsNaN(numericValue.Value) || double.IsInfinity(numericValue.Value)
                        ? numericValue.Value.ToString(CultureInfo.InvariantCulture)
                        : numericValue.Value.ToString("0.###", CultureInfo.InvariantCulture);
                    break;

                case ModbusDataType.Float64:
                    EnsureLength(rawRegisters, 4, definition.DataType);
                    numericValue = Scaler.Apply(EndianConverter.ToFloat64(rawRegisters, definition.ByteOrder), definition.Scale, definition.Offset);
                    displayValue = double.IsNaN(numericValue.Value) || double.IsInfinity(numericValue.Value)
                        ? numericValue.Value.ToString(CultureInfo.InvariantCulture)
                        : numericValue.Value.ToString("0.#####", CultureInfo.InvariantCulture);
                    break;

                case ModbusDataType.Hex:
                    displayValue = rawDisplay;
                    numericValue = rawRegisters[0];
                    break;

                case ModbusDataType.Binary:
                    ulong bitValue = rawRegisters.Length >= 2
                        ? ((ulong)rawRegisters[0] << 16) | rawRegisters[1]
                        : rawRegisters[0];
                    int totalBits = rawRegisters.Length >= 2 ? 32 : 16;
                    displayValue = FormatBinary(bitValue, totalBits);
                    numericValue = bitValue;
                    bitSummary = BuildBitSummary(bitValue, definition.BitLabels);
                    break;

                case ModbusDataType.AsciiString:
                    displayValue = DecodeAscii(rawRegisters, definition.ByteOrder);
                    break;

                default:
                    displayValue = rawDisplay;
                    break;
            }
        }
        catch (Exception ex)
        {
            return new PollResult
            {
                RegisterId = definition.Id,
                IsSuccess = false,
                RawRegisters = rawRegisters.ToArray(),
                RawDisplay = rawDisplay,
                ErrorMessage = ex.Message
            };
        }

        AlarmState alarmState = EvaluateAlarm(definition, numericValue);

        return new PollResult
        {
            RegisterId = definition.Id,
            IsSuccess = true,
            RawRegisters = rawRegisters.ToArray(),
            RawDisplay = rawDisplay,
            DisplayValue = displayValue,
            NumericValue = numericValue,
            BitSummary = bitSummary,
            AlarmState = alarmState
        };
    }

    public static PollResult DecodeCoil(RegisterDefinition definition, bool coilState)
    {
        double numeric = coilState ? 1.0 : 0.0;
        return new PollResult
        {
            RegisterId = definition.Id,
            IsSuccess = true,
            RawCoils = [coilState],
            RawDisplay = coilState ? "1" : "0",
            DisplayValue = coilState ? "1 (AÇIK)" : "0 (KAPALI)",
            NumericValue = numeric,
            AlarmState = EvaluateAlarm(definition, numeric)
        };
    }

    public static ushort[] EncodeRegisterWrite(RegisterDefinition definition, string inputText)
    {
        if (definition.DataType == ModbusDataType.AsciiString)
        {
            return EncodeAscii(inputText, Math.Max(1, (int)definition.Length), definition.ByteOrder);
        }

        if (definition.DataType == ModbusDataType.Hex)
        {
            string cleaned = inputText.Replace("0x", "", StringComparison.OrdinalIgnoreCase).Replace(" ", "");
            ushort val = ushort.Parse(cleaned, NumberStyles.HexNumber, CultureInfo.InvariantCulture);
            return [val];
        }

        if (definition.DataType == ModbusDataType.Binary)
        {
            string cleaned = inputText.Replace(" ", "");
            ushort val = Convert.ToUInt16(cleaned, 2);
            return [val];
        }

        if (!double.TryParse(inputText.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double engineeringValue))
            throw new FormatException($"Geçersiz sayısal değer: '{inputText}'");

        if (definition.MinValue.HasValue && engineeringValue < definition.MinValue.Value)
            throw new ArgumentOutOfRangeException(nameof(inputText), $"Değer alt sınırın ({definition.MinValue.Value}) altında.");

        if (definition.MaxValue.HasValue && engineeringValue > definition.MaxValue.Value)
            throw new ArgumentOutOfRangeException(nameof(inputText), $"Değer üst sınırın ({definition.MaxValue.Value}) üzerinde.");

        double raw = Scaler.Reverse(engineeringValue, definition.Scale, definition.Offset);

        return definition.DataType switch
        {
            ModbusDataType.Bool => [raw != 0 ? (ushort)1 : (ushort)0],
            ModbusDataType.Int16 => EndianConverter.FromInt16(Convert.ToInt16(Math.Round(raw)), definition.ByteOrder),
            ModbusDataType.UInt16 => EndianConverter.FromUInt16(Convert.ToUInt16(Math.Round(raw)), definition.ByteOrder),
            ModbusDataType.Int32 => EndianConverter.FromInt32(Convert.ToInt32(Math.Round(raw)), definition.ByteOrder),
            ModbusDataType.UInt32 => EndianConverter.FromUInt32(Convert.ToUInt32(Math.Round(raw)), definition.ByteOrder),
            ModbusDataType.Float32 => EndianConverter.FromFloat32((float)raw, definition.ByteOrder),
            ModbusDataType.Float64 => EndianConverter.FromFloat64(raw, definition.ByteOrder),
            _ => throw new NotSupportedException($"Yazma işlemi bu veri tipi için desteklenmiyor: {definition.DataType}")
        };
    }

    public static InspectorSnapshot BuildInspectorSnapshot(ReadOnlySpan<ushort> registers)
    {
        if (registers.Length == 0)
            return new InspectorSnapshot();

        ushort r0 = registers[0];
        string rawHex = string.Join(" ", registers.ToArray().Select(r => $"0x{r:X4}"));
        string binary = FormatBinary(r0, 16);
        string ascii = DecodeAscii(registers, ByteOrder.ABCD);

        string int32Abcd = "-";
        string int32Cdab = "-";
        string uint32Abcd = "-";
        string f32Abcd = "-";
        string f32Cdab = "-";
        string f32Dcba = "-";
        string f32Badc = "-";
        string f64Abcd = "-";

        if (registers.Length >= 2)
        {
            int32Abcd = EndianConverter.ToInt32(registers, ByteOrder.ABCD).ToString(CultureInfo.InvariantCulture);
            int32Cdab = EndianConverter.ToInt32(registers, ByteOrder.CDAB).ToString(CultureInfo.InvariantCulture);
            uint32Abcd = EndianConverter.ToUInt32(registers, ByteOrder.ABCD).ToString(CultureInfo.InvariantCulture);
            f32Abcd = EndianConverter.ToFloat32(registers, ByteOrder.ABCD).ToString("G6", CultureInfo.InvariantCulture);
            f32Cdab = EndianConverter.ToFloat32(registers, ByteOrder.CDAB).ToString("G6", CultureInfo.InvariantCulture);
            f32Dcba = EndianConverter.ToFloat32(registers, ByteOrder.DCBA).ToString("G6", CultureInfo.InvariantCulture);
            f32Badc = EndianConverter.ToFloat32(registers, ByteOrder.BADC).ToString("G6", CultureInfo.InvariantCulture);
        }

        if (registers.Length >= 4)
        {
            f64Abcd = EndianConverter.ToFloat64(registers, ByteOrder.ABCD).ToString("G8", CultureInfo.InvariantCulture);
        }

        return new InspectorSnapshot
        {
            RawHex = rawHex,
            Int16 = unchecked((short)r0).ToString(CultureInfo.InvariantCulture),
            UInt16 = r0.ToString(CultureInfo.InvariantCulture),
            Int32Abcd = int32Abcd,
            Int32Cdab = int32Cdab,
            UInt32Abcd = uint32Abcd,
            Float32Abcd = f32Abcd,
            Float32Cdab = f32Cdab,
            Float32Dcba = f32Dcba,
            Float32Badc = f32Badc,
            Float64Abcd = f64Abcd,
            Binary = binary,
            Ascii = ascii
        };
    }

    public static string DecodeAscii(ReadOnlySpan<ushort> registers, ByteOrder byteOrder)
    {
        bool swapBytes = byteOrder is ByteOrder.BADC or ByteOrder.DCBA;
        var sb = new StringBuilder(registers.Length * 2);

        foreach (ushort reg in registers)
        {
            byte first = swapBytes ? (byte)(reg & 0xFF) : (byte)(reg >> 8);
            byte second = swapBytes ? (byte)(reg >> 8) : (byte)(reg & 0xFF);
            AppendPrintable(sb, first);
            AppendPrintable(sb, second);
        }

        return sb.ToString().TrimEnd('\0', ' ');
    }

    public static ushort[] EncodeAscii(string text, int registerCount, ByteOrder byteOrder)
    {
        bool swapBytes = byteOrder is ByteOrder.BADC or ByteOrder.DCBA;
        byte[] ascii = Encoding.ASCII.GetBytes(text ?? string.Empty);
        var registers = new ushort[registerCount];

        for (int i = 0; i < registerCount; i++)
        {
            byte b0 = i * 2 < ascii.Length ? ascii[i * 2] : (byte)0;
            byte b1 = i * 2 + 1 < ascii.Length ? ascii[i * 2 + 1] : (byte)0;
            registers[i] = swapBytes
                ? (ushort)((b1 << 8) | b0)
                : (ushort)((b0 << 8) | b1);
        }

        return registers;
    }

    public static AlarmState EvaluateAlarm(RegisterDefinition definition, double? numericValue)
    {
        if (!numericValue.HasValue || double.IsNaN(numericValue.Value))
            return AlarmState.Normal;

        if (definition.AlarmHigh.HasValue && numericValue.Value > definition.AlarmHigh.Value)
            return AlarmState.HighAlarm;

        if (definition.AlarmLow.HasValue && numericValue.Value < definition.AlarmLow.Value)
            return AlarmState.LowAlarm;

        return AlarmState.Normal;
    }

    private static string FormatNumber(double value, double scale)
    {
        bool isIntegerScale = Math.Abs(scale - Math.Truncate(scale)) < 1e-9;
        return isIntegerScale && Math.Abs(value - Math.Truncate(value)) < 1e-9
            ? value.ToString("0", CultureInfo.InvariantCulture)
            : value.ToString("0.###", CultureInfo.InvariantCulture);
    }

    private static string FormatBinary(ulong value, int bitCount)
    {
        var sb = new StringBuilder(bitCount + bitCount / 4);
        for (int bit = bitCount - 1; bit >= 0; bit--)
        {
            sb.Append(((value >> bit) & 1UL) == 1UL ? '1' : '0');
            if (bit > 0 && bit % 4 == 0)
                sb.Append(' ');
        }

        return sb.ToString();
    }

    private static string BuildBitSummary(ulong value, Dictionary<string, string>? bitLabels)
    {
        if (bitLabels is null || bitLabels.Count == 0)
            return string.Empty;

        var active = new List<string>();
        foreach (var kvp in bitLabels.OrderBy(k => int.TryParse(k.Key, out int b) ? b : int.MaxValue))
        {
            if (int.TryParse(kvp.Key, out int bitIndex) && bitIndex is >= 0 and < 64)
            {
                if (((value >> bitIndex) & 1UL) == 1UL)
                    active.Add($"B{bitIndex}:{kvp.Value}");
            }
        }

        return active.Count > 0 ? string.Join(", ", active) : "Aktif bit yok";
    }

    private static void AppendPrintable(StringBuilder sb, byte b)
    {
        if (b == 0)
            return;

        sb.Append(b is >= 0x20 and <= 0x7E ? (char)b : '.');
    }

    private static void EnsureLength(ReadOnlySpan<ushort> registers, int required, ModbusDataType dataType)
    {
        if (registers.Length < required)
            throw new ArgumentException($"{dataType} çözümü için en az {required} register gerekli, gelen: {registers.Length}.");
    }
}
