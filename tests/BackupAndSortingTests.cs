using System.Text.Json;
using System.Text.Json.Serialization;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Tests;

public sealed class BackupAndSortingTests
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public void DeviceBackupFile_RoundTripsRawRegistersAndCoilsLosslessly()
    {
        var backup = new DeviceBackupFile
        {
            BackupName = "Hat1_TM4_Yedek",
            DeviceName = "Autonics TM4",
            ProfileId = "autonics-tm4-v1",
            Source = "AutoScan",
            UnitId = 1,
            ConnectionSummary = "COM4, Rtu, 9600, 8, 2, N",
            Notes = "Test backup",
            Entries =
            [
                new BackupRegisterRecord
                {
                    Id = "hr_150",
                    Name = "CH1 Input Type",
                    Area = ModbusArea.HoldingRegister,
                    FunctionCode = 3,
                    WriteFunctionCode = 6,
                    Address = 150,
                    Length = 1,
                    DataType = ModbusDataType.UInt16,
                    Access = RegisterAccess.ReadWrite,
                    RawRegisters = [5],
                    DisplayValue = "5",
                    RawHexDisplay = "0x0005"
                },
                new BackupRegisterRecord
                {
                    Id = "coil_0",
                    Name = "CH1 RUN/STOP",
                    Area = ModbusArea.Coil,
                    FunctionCode = 1,
                    WriteFunctionCode = 5,
                    Address = 0,
                    Length = 1,
                    DataType = ModbusDataType.Bool,
                    Access = RegisterAccess.ReadWrite,
                    RawCoil = true,
                    DisplayValue = "1 (ON)",
                    RawHexDisplay = "0x01"
                }
            ]
        };

        string json = JsonSerializer.Serialize(backup, JsonOptions);
        DeviceBackupFile? loaded = JsonSerializer.Deserialize<DeviceBackupFile>(json, JsonOptions);

        Assert.NotNull(loaded);
        Assert.Equal("Hat1_TM4_Yedek", loaded!.BackupName);
        Assert.Equal(2, loaded.Entries.Count);
        Assert.Equal((ushort)150, loaded.Entries[0].Address);
        Assert.Equal("4-00151", loaded.Entries[0].HmiMonitouchAddress);
        Assert.Equal("x03 / x06", loaded.Entries[0].FunctionCodeSummary);
        Assert.Equal([5], loaded.Entries[0].RawRegisters);
        Assert.True(loaded.Entries[1].RawCoil);
    }
}
