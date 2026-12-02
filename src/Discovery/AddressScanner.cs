using ModbusStudio.Core.Interfaces;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Discovery;

/// <summary>
/// Scans a range of Modbus addresses and classifies each address as active,
/// Exception 02 (unmapped), or other error/timeout.
/// </summary>
public sealed class AddressScanner
{
    public async Task<IReadOnlyList<AddressScanEntry>> ScanRangeAsync(
        IModbusTransport transport,
        byte unitId,
        ModbusArea area,
        ushort startAddress,
        ushort endAddress,
        IProgress<AddressScanProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        if (endAddress < startAddress)
            (startAddress, endAddress) = (endAddress, startAddress);

        int total = endAddress - startAddress + 1;
        var results = new List<AddressScanEntry>(total);

        for (int i = 0; i < total; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            ushort addr = (ushort)(startAddress + i);
            AddressScanEntry entry = await ProbeSingleAddressAsync(transport, unitId, area, addr, cancellationToken).ConfigureAwait(false);
            results.Add(entry);
            progress?.Report(new AddressScanProgress(i + 1, total, entry));
        }

        return results;
    }

    private static async Task<AddressScanEntry> ProbeSingleAddressAsync(
        IModbusTransport transport,
        byte unitId,
        ModbusArea area,
        ushort address,
        CancellationToken cancellationToken)
    {
        try
        {
            switch (area)
            {
                case ModbusArea.Coil:
                    bool[] coils = await transport.ReadCoilsAsync(unitId, address, 1, cancellationToken).ConfigureAwait(false);
                    return new AddressScanEntry
                    {
                        Address = address,
                        Area = area,
                        Status = AddressScanStatus.Active,
                        RawCoil = coils[0],
                        Detail = $"{RegisterDefinition.FormatHmiMonitouchAddress(area, address)} ({RegisterDefinition.FormatModiconAddress(area, address)}) | {(coils[0] ? "ON (1)" : "OFF (0)")}"
                    };

                case ModbusArea.DiscreteInput:
                    bool[] inputs = await transport.ReadDiscreteInputsAsync(unitId, address, 1, cancellationToken).ConfigureAwait(false);
                    return new AddressScanEntry
                    {
                        Address = address,
                        Area = area,
                        Status = AddressScanStatus.Active,
                        RawCoil = inputs[0],
                        Detail = $"{RegisterDefinition.FormatHmiMonitouchAddress(area, address)} ({RegisterDefinition.FormatModiconAddress(area, address)}) | {(inputs[0] ? "ON (1)" : "OFF (0)")}"
                    };

                case ModbusArea.InputRegister:
                    ushort[] inRegs = await transport.ReadInputRegistersAsync(unitId, address, 1, cancellationToken).ConfigureAwait(false);
                    return new AddressScanEntry
                    {
                        Address = address,
                        Area = area,
                        Status = AddressScanStatus.Active,
                        RawRegister = inRegs[0],
                        Detail = $"{RegisterDefinition.FormatHmiMonitouchAddress(area, address)} ({RegisterDefinition.FormatModiconAddress(area, address)}) | 0x{inRegs[0]:X4} ({inRegs[0]} / Int16:{unchecked((short)inRegs[0])})"
                    };

                default:
                    ushort[] holdRegs = await transport.ReadHoldingRegistersAsync(unitId, address, 1, cancellationToken).ConfigureAwait(false);
                    return new AddressScanEntry
                    {
                        Address = address,
                        Area = area,
                        Status = AddressScanStatus.Active,
                        RawRegister = holdRegs[0],
                        Detail = $"{RegisterDefinition.FormatHmiMonitouchAddress(area, address)} ({RegisterDefinition.FormatModiconAddress(area, address)}) | 0x{holdRegs[0]:X4} ({holdRegs[0]} / Int16:{unchecked((short)holdRegs[0])})"
                    };
            }
        }
        catch (ModbusProtocolException ex) when (ex.ExceptionCode == 0x02)
        {
            return new AddressScanEntry
            {
                Address = address,
                Area = area,
                Status = AddressScanStatus.Exception02,
                Detail = "Exception 02 (Tanımsız Adres)"
            };
        }
        catch (ModbusProtocolException ex)
        {
            return new AddressScanEntry
            {
                Address = address,
                Area = area,
                Status = AddressScanStatus.OtherException,
                Detail = ex.Message
            };
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return new AddressScanEntry
            {
                Address = address,
                Area = area,
                Status = AddressScanStatus.TimeoutOrError,
                Detail = ex.Message
            };
        }
    }
}
