using System.Text.Json.Serialization;

namespace ModbusStudio.Core.Models;

/// <summary>
/// Root device profile template matching profiles/schema.json and profiles/sample_meter.json.
/// </summary>
public sealed class DeviceProfile
{
    [JsonPropertyName("schemaVersion")]
    public string SchemaVersion { get; set; } = "1.0";

    [JsonPropertyName("profileId")]
    public string ProfileId { get; set; } = string.Empty;

    [JsonPropertyName("deviceInfo")]
    public DeviceInfoMetadata DeviceInfo { get; set; } = new();

    [JsonPropertyName("defaults")]
    public ProfileDefaults Defaults { get; set; } = new();

    [JsonPropertyName("notes")]
    public string Notes { get; set; } = string.Empty;

    [JsonPropertyName("registers")]
    public List<RegisterDefinition> Registers { get; set; } = new();
}

/// <summary>
/// Device identification metadata used for display and FC 43/14 auto-matching.
/// </summary>
public sealed class DeviceInfoMetadata
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("vendorName")]
    public string VendorName { get; set; } = string.Empty;

    [JsonPropertyName("productCode")]
    public string ProductCode { get; set; } = string.Empty;

    [JsonPropertyName("revision")]
    public string Revision { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("autoMatchFc43")]
    public bool AutoMatchFc43 { get; set; } = true;
}

/// <summary>
/// Default polling and decoding parameters for a device profile.
/// </summary>
public sealed class ProfileDefaults
{
    [JsonPropertyName("addressBase")]
    public int AddressBase { get; set; }

    [JsonPropertyName("byteOrder")]
    public ByteOrder ByteOrder { get; set; } = ByteOrder.ABCD;

    [JsonPropertyName("pollIntervalMs")]
    public int PollIntervalMs { get; set; } = 1000;

    [JsonPropertyName("timeoutMs")]
    public int TimeoutMs { get; set; } = 1000;

    [JsonPropertyName("retryCount")]
    public int RetryCount { get; set; } = 2;
}

/// <summary>
/// Single register or coil definition inside a device profile.
/// Internal protocol operations always normalize Address to 0-based.
/// </summary>
public sealed class RegisterDefinition
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("area")]
    public ModbusArea Area { get; set; } = ModbusArea.HoldingRegister;

    [JsonPropertyName("functionCode")]
    public byte FunctionCode { get; set; } = 3;

    [JsonPropertyName("writeFunctionCode")]
    public byte? WriteFunctionCode { get; set; }

    [JsonPropertyName("address")]
    public ushort Address { get; set; }

    [JsonPropertyName("length")]
    public ushort Length { get; set; } = 1;

    [JsonPropertyName("dataType")]
    public ModbusDataType DataType { get; set; } = ModbusDataType.UInt16;

    [JsonPropertyName("byteOrder")]
    public ByteOrder ByteOrder { get; set; } = ByteOrder.ABCD;

    [JsonPropertyName("scale")]
    public double Scale { get; set; } = 1.0;

    [JsonPropertyName("offset")]
    public double Offset { get; set; }

    [JsonPropertyName("unit")]
    public string Unit { get; set; } = string.Empty;

    [JsonPropertyName("access")]
    public RegisterAccess Access { get; set; } = RegisterAccess.ReadOnly;

    [JsonPropertyName("alarmLow")]
    public double? AlarmLow { get; set; }

    [JsonPropertyName("alarmHigh")]
    public double? AlarmHigh { get; set; }

    [JsonPropertyName("minValue")]
    public double? MinValue { get; set; }

    [JsonPropertyName("maxValue")]
    public double? MaxValue { get; set; }

    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    [JsonPropertyName("bitLabels")]
    public Dictionary<string, string>? BitLabels { get; set; }
}
