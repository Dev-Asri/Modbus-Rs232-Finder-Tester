namespace ModbusStudio.Core.Models;

/// <summary>
/// Supported Modbus transport protocols.
/// </summary>
public enum ModbusTransportKind
{
    Tcp,
    Rtu,
    RtuOverTcp,
    Ascii
}

/// <summary>
/// Standard Modbus data memory areas.
/// </summary>
public enum ModbusArea
{
    Coil,
    DiscreteInput,
    HoldingRegister,
    InputRegister
}

/// <summary>
/// Supported Modbus function codes.
/// </summary>
public enum ModbusFunctionCode : byte
{
    ReadCoils = 1,
    ReadDiscreteInputs = 2,
    ReadHoldingRegisters = 3,
    ReadInputRegisters = 4,
    WriteSingleCoil = 5,
    WriteSingleRegister = 6,
    WriteMultipleCoils = 15,
    WriteMultipleRegisters = 16,
    EncapsulatedInterfaceTransport = 43
}

/// <summary>
/// Supported decoded data types for registers and coils.
/// </summary>
public enum ModbusDataType
{
    Bool,
    Int16,
    UInt16,
    Int32,
    UInt32,
    Float32,
    Float64,
    Hex,
    Binary,
    AsciiString
}

/// <summary>
/// Byte and word ordering modes for multi-byte values.
/// </summary>
public enum ByteOrder
{
    ABCD,
    DCBA,
    CDAB,
    BADC
}

/// <summary>
/// Register access permissions.
/// </summary>
public enum RegisterAccess
{
    ReadOnly,
    ReadWrite,
    WriteOnly
}

/// <summary>
/// Packet direction for raw frame sniffing.
/// </summary>
public enum FrameDirection
{
    Tx,
    Rx
}

/// <summary>
/// Alarm threshold state for a monitored register.
/// </summary>
public enum AlarmState
{
    Normal,
    LowAlarm,
    HighAlarm
}

/// <summary>
/// Serial port parity options without tying Core to System.IO.Ports.
/// </summary>
public enum ModbusParity
{
    None,
    Odd,
    Even,
    Mark,
    Space
}

/// <summary>
/// Serial port stop bit options without tying Core to System.IO.Ports.
/// </summary>
public enum ModbusStopBits
{
    One,
    OnePointFive,
    Two
}

/// <summary>
/// Standard Modbus protocol exception codes.
/// </summary>
public enum ModbusExceptionCode : byte
{
    IllegalFunction = 0x01,
    IllegalDataAddress = 0x02,
    IllegalDataValue = 0x03,
    ServerDeviceFailure = 0x04,
    Acknowledge = 0x05,
    ServerDeviceBusy = 0x06,
    MemoryParityError = 0x08,
    GatewayPathUnavailable = 0x0A,
    GatewayTargetDeviceFailedToRespond = 0x0B
}

/// <summary>
/// Translates Modbus exception codes into human-readable Turkish messages.
/// </summary>
public static class ModbusExceptionHelper
{
    public static string GetTurkishDescription(byte exceptionCode)
    {
        return exceptionCode switch
        {
            0x01 => "Exception 01 - Geçersiz Fonksiyon: Cihaz bu fonksiyon kodunu desteklemiyor.",
            0x02 => "Exception 02 - Geçersiz Adres: İstenen register veya coil adresi cihaz belleğinde tanımlı değil.",
            0x03 => "Exception 03 - Geçersiz Değer: Yazılmak istenen veri veya adet aralık dışında.",
            0x04 => "Exception 04 - Cihaz Hatası: Hedef cihaz isteği işlerken kurtarılamayan bir iç hata oluştu.",
            0x05 => "Exception 05 - Onay (Acknowledge): Cihaz isteği aldı ancak işlemesi uzun sürüyor.",
            0x06 => "Exception 06 - Cihaz Meşgul: Cihaz şu anda başka bir uzun komutu işliyor.",
            0x08 => "Exception 08 - Bellek Parite Hatası: Genişletilmiş bellek okumasında parite hatası algılandı.",
            0x0A => "Exception 0A - Ağ Geçidi Yolu Kullanılamıyor: Gateway hedef cihaza ulaşamadı.",
            0x0B => "Exception 0B - Hedef Cihaz Yanıt Vermedi: Ağ geçidi arkasındaki alt cihazdan yanıt alınamadı.",
            _ => $"Exception 0x{exceptionCode:X2} - Bilinmeyen Modbus hata kodu."
        };
    }

    public static string GetTurkishDescription(ModbusExceptionCode code) => GetTurkishDescription((byte)code);
}
