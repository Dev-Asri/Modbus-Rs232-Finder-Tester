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

    [JsonPropertyName("hexAddress")]
    public string HexAddress
    {
        get => $"0x{Address:X4}";
        set { }
    }

    [JsonPropertyName("modiconAddress")]
    public string ModiconAddress
    {
        get => FormatModiconAddress(Area, Address);
        set { }
    }

    [JsonPropertyName("hmiMonitouchAddress")]
    public string HmiMonitouchAddress
    {
        get => FormatHmiMonitouchAddress(Area, Address);
        set { }
    }

    [JsonPropertyName("functionCodeSummary")]
    public string FunctionCodeSummary
    {
        get => FormatFunctionCodeSummary(Area, FunctionCode, WriteFunctionCode, Access, Length);
        set { }
    }

    [JsonPropertyName("plcAddressSummary")]
    public string PlcAddressSummary
    {
        get => FormatPlcAddressSummary(Area, Address, FunctionCode, WriteFunctionCode, Access, Length);
        set { }
    }

    public static byte GetEffectiveReadFunctionCode(ModbusArea area, byte configuredFc = 0) => area switch
    {
        ModbusArea.Coil => 1,
        ModbusArea.DiscreteInput => 2,
        ModbusArea.InputRegister => 4,
        ModbusArea.HoldingRegister => 3,
        _ => configuredFc > 0 ? configuredFc : (byte)3
    };

    public static byte? GetEffectiveWriteFunctionCode(ModbusArea area, byte? configuredWriteFc, RegisterAccess access, ushort length)
    {
        if (access == RegisterAccess.ReadOnly || area is ModbusArea.DiscreteInput or ModbusArea.InputRegister)
            return null;

        if (configuredWriteFc is > 0)
        {
            if (area == ModbusArea.HoldingRegister && length > 1 && configuredWriteFc == 6)
                return 16;
            return configuredWriteFc;
        }

        if (area == ModbusArea.Coil)
            return length > 1 ? (byte)15 : (byte)5;

        return length > 1 ? (byte)16 : (byte)6;
    }

    public static string FormatFunctionCodeSummary(ModbusArea area, byte readFc, byte? writeFc, RegisterAccess access, ushort length)
    {
        byte rFc = GetEffectiveReadFunctionCode(area, readFc);
        byte? wFc = GetEffectiveWriteFunctionCode(area, writeFc, access, length);

        if (access == RegisterAccess.WriteOnly && wFc.HasValue)
            return $"WO: x{wFc.Value:00}";

        return wFc.HasValue
            ? $"x{rFc:00} / x{wFc.Value:00}"
            : $"x{rFc:00} (RO)";
    }

    public static string FormatHmiMonitouchAddress(ModbusArea area, ushort zeroBasedAddress)
    {
        char tableDigit = area switch
        {
            ModbusArea.Coil => '0',
            ModbusArea.DiscreteInput => '1',
            ModbusArea.InputRegister => '3',
            _ => '4'
        };
        int oneBasedOffset = zeroBasedAddress + 1;
        return $"{tableDigit}-{oneBasedOffset:D5}";
    }

    public static string FormatHmiSixDigitAddress(ModbusArea area, ushort zeroBasedAddress)
    {
        char tableDigit = area switch
        {
            ModbusArea.Coil => '0',
            ModbusArea.DiscreteInput => '1',
            ModbusArea.InputRegister => '3',
            _ => '4'
        };
        int oneBasedOffset = zeroBasedAddress + 1;
        return $"{tableDigit}{oneBasedOffset:D5}";
    }

    public static string FormatModiconAddress(ModbusArea area, ushort zeroBasedAddress)
    {
        int oneBasedOffset = zeroBasedAddress + 1;
        char tableDigit = area switch
        {
            ModbusArea.Coil => '0',
            ModbusArea.DiscreteInput => '1',
            ModbusArea.InputRegister => '3',
            _ => '4'
        };

        return oneBasedOffset <= 9999
            ? $"{tableDigit}{oneBasedOffset:D4}"
            : $"{tableDigit}{oneBasedOffset:D5}";
    }

    public static string FormatPlcAddressSummary(ModbusArea area, ushort zeroBasedAddress, byte readFc, byte? writeFc, RegisterAccess access, ushort length)
    {
        byte rFc = GetEffectiveReadFunctionCode(area, readFc);
        byte? wFc = GetEffectiveWriteFunctionCode(area, writeFc, access, length);
        string writePart = wFc.HasValue ? $"FC{wFc.Value:00} (x{wFc.Value:00})" : "Yok (RO)";
        return $"Offset: {zeroBasedAddress} (0x{zeroBasedAddress:X4}) | Oku: FC{rFc:00} (x{rFc:00}) | Yaz: {writePart}";
    }
}
