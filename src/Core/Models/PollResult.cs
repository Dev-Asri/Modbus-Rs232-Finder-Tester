namespace ModbusStudio.Core.Models;

/// <summary>
/// Result of polling or decoding a single register/coil definition.
/// </summary>
public sealed class PollResult
{
    public string RegisterId { get; init; } = string.Empty;
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.Now;
    public bool IsSuccess { get; init; }
    public ushort[] RawRegisters { get; init; } = Array.Empty<ushort>();
    public bool[] RawCoils { get; init; } = Array.Empty<bool>();
    public string RawDisplay { get; init; } = string.Empty;
    public string DisplayValue { get; init; } = string.Empty;
    public double? NumericValue { get; init; }
    public string BitSummary { get; init; } = string.Empty;
    public AlarmState AlarmState { get; init; } = AlarmState.Normal;
    public byte? ExceptionCode { get; init; }
    public string? ErrorMessage { get; init; }
}

/// <summary>
/// Device identification response returned by FC 43/14 (MEI 0x0E).
/// </summary>
public sealed class DeviceIdentity
{
    public byte ConformityLevel { get; init; }
    public bool MoreFollows { get; init; }
    public byte NextObjectId { get; init; }
    public string VendorName { get; init; } = string.Empty;
    public string ProductCode { get; init; } = string.Empty;
    public string MajorMinorRevision { get; init; } = string.Empty;
    public string VendorUrl { get; init; } = string.Empty;
    public string ProductName { get; init; } = string.Empty;
    public string ModelName { get; init; } = string.Empty;
    public string UserApplicationName { get; init; } = string.Empty;
    public IReadOnlyDictionary<byte, string> AllObjects { get; init; } = new Dictionary<byte, string>();
}

/// <summary>
/// SunSpec discovery result containing base address and detected models.
/// </summary>
public sealed class SunSpecScanResult
{
    public bool Found { get; init; }
    public ushort BaseAddress { get; init; }
    public string Manufacturer { get; init; } = string.Empty;
    public string Model { get; init; } = string.Empty;
    public string Version { get; init; } = string.Empty;
    public string SerialNumber { get; init; } = string.Empty;
    public List<SunSpecModelBlock> Models { get; init; } = new();
    public string? Message { get; init; }
}

/// <summary>
/// Represents a single SunSpec model block discovered in the device map.
/// </summary>
public sealed class SunSpecModelBlock
{
    public ushort ModelId { get; init; }
    public ushort StartAddress { get; init; }
    public ushort Length { get; init; }
    public string ModelName { get; init; } = string.Empty;
    public ushort[] RawRegisters { get; init; } = Array.Empty<ushort>();
    public List<SunSpecDecodedPoint> Points { get; init; } = new();
}

/// <summary>
/// Decoded SunSpec point with optional scale factor resolution.
/// </summary>
public sealed class SunSpecDecodedPoint
{
    public string Name { get; init; } = string.Empty;
    public ushort Address { get; init; }
    public string RawValue { get; init; } = string.Empty;
    public string ScaledValue { get; init; } = string.Empty;
    public string Unit { get; init; } = string.Empty;
}

/// <summary>
/// Outcome of scanning a single address during Auto-Scan.
/// </summary>
public enum AddressScanStatus
{
    Active,
    Exception02,
    OtherException,
    TimeoutOrError
}

/// <summary>
/// Result row for a single scanned address.
/// </summary>
public sealed class AddressScanEntry
{
    public ushort Address { get; init; }
    public ModbusArea Area { get; init; }
    public AddressScanStatus Status { get; init; }
    public ushort? RawRegister { get; init; }
    public bool? RawCoil { get; init; }
    public string Detail { get; init; } = string.Empty;
}

/// <summary>
/// Progress report emitted during an address range scan.
/// </summary>
public sealed record AddressScanProgress(int Completed, int Total, AddressScanEntry? LatestEntry);

/// <summary>
/// Timestamped alarm history entry.
/// </summary>
public sealed class AlarmEvent
{
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.Now;
    public string RegisterId { get; init; } = string.Empty;
    public string RegisterName { get; init; } = string.Empty;
    public double Value { get; init; }
    public double? Threshold { get; init; }
    public string Unit { get; init; } = string.Empty;
    public AlarmState State { get; init; }
    public string Message { get; init; } = string.Empty;

    public string TimestampFormatted => Timestamp.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss.fff");
}
