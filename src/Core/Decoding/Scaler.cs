using ModbusStudio.Core.Models;

namespace ModbusStudio.Core.Decoding;

/// <summary>
/// Applies linear engineering unit scaling (Value = Raw * Scale + Offset) and its inverse.
/// </summary>
public static class Scaler
{
    public static double Apply(double rawValue, double scale, double offset)
        => rawValue * scale + offset;

    public static double Reverse(double scaledValue, double scale, double offset)
    {
        if (Math.Abs(scale) < double.Epsilon)
            throw new DivideByZeroException("Ölçek katsayısı (scale) sıfır olamaz.");

        return (scaledValue - offset) / scale;
    }
}

/// <summary>
/// Converts between UI/template 1-based Modbus notation (e.g. 40001) and internal 0-based protocol addresses.
/// </summary>
public static class AddressConverter
{
    public static ushort ToZeroBased(int displayAddress, int addressBase, ModbusArea area)
    {
        if (addressBase == 0)
            return checked((ushort)Math.Clamp(displayAddress, 0, ushort.MaxValue));

        int offset = area switch
        {
            ModbusArea.Coil when displayAddress >= 1 && displayAddress <= 9999 => 1,
            ModbusArea.DiscreteInput when displayAddress >= 10001 && displayAddress <= 19999 => 10001,
            ModbusArea.InputRegister when displayAddress >= 30001 && displayAddress <= 39999 => 30001,
            ModbusArea.HoldingRegister when displayAddress >= 40001 && displayAddress <= 49999 => 40001,
            ModbusArea.DiscreteInput when displayAddress >= 100001 => 100001,
            ModbusArea.InputRegister when displayAddress >= 300001 => 300001,
            ModbusArea.HoldingRegister when displayAddress >= 400001 => 400001,
            _ => 1
        };

        int zeroBased = displayAddress - offset;
        return checked((ushort)Math.Clamp(zeroBased, 0, ushort.MaxValue));
    }

    public static int ToDisplayAddress(ushort zeroBasedAddress, int addressBase, ModbusArea area)
    {
        if (addressBase == 0)
            return zeroBasedAddress;

        int baseOffset = area switch
        {
            ModbusArea.Coil => 1,
            ModbusArea.DiscreteInput => 10001,
            ModbusArea.InputRegister => 30001,
            ModbusArea.HoldingRegister => 40001,
            _ => 1
        };

        return zeroBasedAddress + baseOffset;
    }
}
