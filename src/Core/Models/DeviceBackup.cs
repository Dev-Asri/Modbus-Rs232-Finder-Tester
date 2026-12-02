using System.Text.Json.Serialization;

namespace ModbusStudio.Core.Models;

/// <summary>
/// Portable JSON snapshot of device register/coil values for Backup and selective/full Restore.
/// </summary>
public sealed class DeviceBackupFile
{
    [JsonPropertyName("schemaVersion")]
    public string SchemaVersion { get; set; } = "1.0";

    [JsonPropertyName("backupName")]
    public string BackupName { get; set; } = string.Empty;

    [JsonPropertyName("createdAt")]
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.Now;

    [JsonPropertyName("deviceName")]
    public string DeviceName { get; set; } = string.Empty;

    [JsonPropertyName("profileId")]
    public string ProfileId { get; set; } = string.Empty;

    [JsonPropertyName("source")]
    public string Source { get; set; } = "LiveMonitor";

    [JsonPropertyName("unitId")]
    public byte UnitId { get; set; } = 1;

    [JsonPropertyName("connectionSummary")]
    public string ConnectionSummary { get; set; } = string.Empty;

    [JsonPropertyName("notes")]
    public string Notes { get; set; } = string.Empty;

    [JsonPropertyName("entries")]
    public List<BackupRegisterRecord> Entries { get; set; } = new();
}

/// <summary>
/// Single register or coil entry captured in a DeviceBackupFile, preserving exact raw words/bits for lossless restore.
/// </summary>
public sealed class BackupRegisterRecord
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
    public RegisterAccess Access { get; set; } = RegisterAccess.ReadWrite;

    [JsonPropertyName("rawRegisters")]
    public ushort[] RawRegisters { get; set; } = Array.Empty<ushort>();

    [JsonPropertyName("rawCoil")]
    public bool? RawCoil { get; set; }

    [JsonPropertyName("displayValue")]
    public string DisplayValue { get; set; } = "-";

    [JsonPropertyName("rawHexDisplay")]
    public string RawHexDisplay { get; set; } = "-";

    [JsonPropertyName("hexAddress")]
    public string HexAddress
    {
        get => $"0x{Address:X4}";
        set { }
    }

    [JsonPropertyName("hmiMonitouchAddress")]
    public string HmiMonitouchAddress
    {
        get => RegisterDefinition.FormatHmiMonitouchAddress(Area, Address);
        set { }
    }

    [JsonPropertyName("modiconAddress")]
    public string ModiconAddress
    {
        get => RegisterDefinition.FormatModiconAddress(Area, Address);
        set { }
    }

    [JsonPropertyName("functionCodeSummary")]
    public string FunctionCodeSummary
    {
        get => RegisterDefinition.FormatFunctionCodeSummary(Area, FunctionCode, WriteFunctionCode, Access, Length);
        set { }
    }
}
