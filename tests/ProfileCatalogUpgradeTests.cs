using ModbusStudio.Core.Models;
using ModbusStudio.Persistence;

namespace ModbusStudio.Tests;

public sealed class ProfileCatalogUpgradeTests
{
    [Fact]
    public async Task AllBuiltInProfiles_AreValid_AndUpgradedWithPlcAndHmiAddresses()
    {
        // Verify the exact example from user: HoldingRegister @ Offset 150 -> Monitouch "4-00151", Modicon "40151", FC "x03 / x06"
        var sampleReg = new RegisterDefinition
        {
            Id = "tm4_ch1_input_type",
            Name = "CH1 Input Sensor Type",
            Area = ModbusArea.HoldingRegister,
            FunctionCode = 3,
            WriteFunctionCode = 6,
            Address = 150,
            Length = 1,
            DataType = ModbusDataType.UInt16,
            Access = RegisterAccess.ReadWrite
        };

        Assert.Equal("0x0096", sampleReg.HexAddress);
        Assert.Equal("4-00151", sampleReg.HmiMonitouchAddress);
        Assert.Equal("400151", RegisterDefinition.FormatHmiSixDigitAddress(sampleReg.Area, sampleReg.Address));
        Assert.Equal("40151", sampleReg.ModiconAddress);
        Assert.Equal("x03 / x06", sampleReg.FunctionCodeSummary);
        Assert.Contains("Offset: 150 (0x0096)", sampleReg.PlcAddressSummary);

        string profilesDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "profiles"));
        Assert.True(Directory.Exists(profilesDir), $"Profiles directory not found: {profilesDir}");

        var repo = new DeviceProfileRepository();
        string[] jsonFiles = Directory.GetFiles(profilesDir, "*.json")
            .Where(f => !Path.GetFileName(f).Equals("schema.json", StringComparison.OrdinalIgnoreCase))
            .ToArray();

        Assert.True(jsonFiles.Length >= 19, $"Expected at least 19 profile files, found {jsonFiles.Length}");

        foreach (string file in jsonFiles)
        {
            DeviceProfile profile = await repo.LoadAsync(file);
            IReadOnlyList<string> errors = repo.Validate(profile);
            Assert.Empty(errors);
            Assert.NotEmpty(profile.Registers);

            // Re-save profile so all JSON files on disk contain hexAddress, modiconAddress, hmiMonitouchAddress, functionCodeSummary, plcAddressSummary
            await repo.SaveAsync(profile, file);

            string updatedJson = await File.ReadAllTextAsync(file);
            Assert.Contains("\"hmiMonitouchAddress\"", updatedJson);
            Assert.Contains("\"modiconAddress\"", updatedJson);
            Assert.Contains("\"functionCodeSummary\"", updatedJson);
            Assert.Contains("\"plcAddressSummary\"", updatedJson);
        }
    }
}
