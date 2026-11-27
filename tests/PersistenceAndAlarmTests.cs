using ClosedXML.Excel;
using Microsoft.Data.Sqlite;
using ModbusStudio.Core.Models;
using ModbusStudio.Discovery;
using ModbusStudio.Persistence;

namespace ModbusStudio.Tests;

public sealed class PersistenceAndAlarmTests : IDisposable
{
    private readonly string _tempDir;

    public PersistenceAndAlarmTests()
    {
        _tempDir = Path.Combine(Path.GetTempPath(), $"ModbusStudioTests_{Guid.NewGuid():N}");
        Directory.CreateDirectory(_tempDir);
    }

    [Fact]
    public async Task Repository_LoadsSampleMeterJson_AndMatchesFc43Identity()
    {
        string samplePath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "profiles", "sample_meter.json"));
        Assert.True(File.Exists(samplePath), $"Sample meter profile not found at {samplePath}");

        var repo = new DeviceProfileRepository();
        DeviceProfile profile = await repo.LoadAsync(samplePath);

        Assert.Equal("ornek-enerji-analizoru-v1", profile.ProfileId);
        Assert.Equal(4, profile.Registers.Count);
        Assert.Empty(repo.Validate(profile));

        var identity = new DeviceIdentity { VendorName = "SampleCorp", ProductCode = "PM-100" };
        Assert.True(DeviceIdReader.IsProfileMatch(identity, profile));

        string profilesDir = Path.GetDirectoryName(samplePath)!;
        var matched = await repo.FindMatchingProfileAsync(identity, profilesDir);
        Assert.NotNull(matched);
        Assert.Equal("ornek-enerji-analizoru-v1", matched.Value.Profile.ProfileId);
    }

    [Fact]
    public async Task Repository_LoadsAndValidates_AutonicsTm4Profile()
    {
        string tm4Path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "profiles", "autonics_tm4.json"));
        Assert.True(File.Exists(tm4Path), $"Autonics TM4 profile not found at {tm4Path}");

        var repo = new DeviceProfileRepository();
        DeviceProfile profile = await repo.LoadAsync(tm4Path);

        Assert.Equal("autonics-tm4-v1", profile.ProfileId);
        Assert.Empty(repo.Validate(profile));
        Assert.Equal(234, profile.Registers.Count);

        Assert.Equal((ushort)1000, profile.Registers.Single(r => r.Id == "ch1_pv").Address);
        Assert.Equal((ushort)1018, profile.Registers.Single(r => r.Id == "ch4_pv").Address);
        Assert.Equal((ushort)3000, profile.Registers.Single(r => r.Id == "ch4_sv").Address);
        Assert.Equal((ushort)300, profile.Registers.Single(r => r.Id == "comm_baud_rate").Address);
    }

    [Fact]
    public async Task Repository_LoadsAndValidates_CarelUChillerProfile()
    {
        string chillerPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "profiles", "carel_uchiller.json"));
        Assert.True(File.Exists(chillerPath), $"Carel uChiller profile not found at {chillerPath}");

        var repo = new DeviceProfileRepository();
        DeviceProfile profile = await repo.LoadAsync(chillerPath);

        Assert.Equal("carel-uchiller-v1", profile.ProfileId);
        Assert.Empty(repo.Validate(profile));
        Assert.Equal(3, profile.Registers.Count);
        Assert.Equal(ModbusDataType.Float32, profile.Registers.Single(r => r.Id == "setc_cooling_setpoint").DataType);
        Assert.Equal((ushort)307, profile.Registers.Single(r => r.Id == "setc_cooling_setpoint").Address);
    }

    [Fact]
    public async Task Repository_LoadsAndValidates_FujiPumaProfile()
    {
        string fujiPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "profiles", "fuji_puma_pumb.json"));
        Assert.True(File.Exists(fujiPath), $"Fuji PUMA/B profile not found at {fujiPath}");

        var repo = new DeviceProfileRepository();
        DeviceProfile profile = await repo.LoadAsync(fujiPath);

        Assert.Equal("fuji-puma-pumb-v1", profile.ProfileId);
        Assert.Empty(repo.Validate(profile));
        Assert.Equal(411, profile.Registers.Count);
        Assert.Equal((ushort)1, profile.Registers.Single(r => r.Id == "ch1_pv").Address);
        Assert.Equal((ushort)1006, profile.Registers.Single(r => r.Id == "ch1_alarm_status").Address);
        Assert.Equal((ushort)0, profile.Registers.Single(r => r.Id == "ch1_local_sv").Address);
        Assert.Equal((ushort)1101, profile.Registers.Single(r => r.Id == "ch1_pid_p").Address);
        Assert.Equal((ushort)114, profile.Registers.Single(r => r.Id == "rs485_baud_rate").Address);
    }

    [Fact]
    public async Task Repository_LoadsAndValidates_OmronEj1Profile()
    {
        string ej1Path = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "profiles", "omron_ej1.json"));
        Assert.True(File.Exists(ej1Path), $"Omron EJ1 profile not found at {ej1Path}");

        var repo = new DeviceProfileRepository();
        DeviceProfile profile = await repo.LoadAsync(ej1Path);

        Assert.Equal("omron-ej1-v1", profile.ProfileId);
        Assert.Empty(repo.Validate(profile));
        Assert.Equal(810, profile.Registers.Count);
        Assert.Equal((ushort)0x0000, profile.Registers.Single(r => r.Id == "device_a_status").Address);
        Assert.Equal((ushort)0x0080, profile.Registers.Single(r => r.Id == "c0_ch1_pv").Address);
        Assert.Equal((ushort)0x00C0, profile.Registers.Single(r => r.Id == "c1_ch1_present_sp").Address);
        Assert.Equal((ushort)0x0200, profile.Registers.Single(r => r.Id == "ch1_pv").Address);
        Assert.Equal((ushort)0x0240, profile.Registers.Single(r => r.Id == "ch1_bank0_sp").Address);
        Assert.Equal((ushort)0x02C0, profile.Registers.Single(r => r.Id == "ch1_present_bank_sp").Address);
        Assert.Equal((ushort)0xA220, profile.Registers.Single(r => r.Id == "port_b_protocol").Address);
        Assert.Equal((ushort)0xA430, profile.Registers.Single(r => r.Id == "bus_out1_assignment").Address);
    }

    [Fact]
    public async Task Repository_LoadsAndValidates_OmronE5dcProfile()
    {
        string e5dcPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "profiles", "omron_e5dc.json"));
        Assert.True(File.Exists(e5dcPath), $"Omron E5DC profile not found at {e5dcPath}");

        var repo = new DeviceProfileRepository();
        DeviceProfile profile = await repo.LoadAsync(e5dcPath);

        Assert.Equal("omron-e5dc-v1", profile.ProfileId);
        Assert.Empty(repo.Validate(profile));
        Assert.Equal(217, profile.Registers.Count);
        Assert.Equal((ushort)0x2000, profile.Registers.Single(r => r.Id == "pv").Address);
        Assert.Equal((ushort)0x2001, profile.Registers.Single(r => r.Id == "status_low").Address);
        Assert.Equal((ushort)0x2103, profile.Registers.Single(r => r.Id == "set_point").Address);
        Assert.Equal((ushort)0x2407, profile.Registers.Single(r => r.Id == "status_high").Address);
        Assert.Equal((ushort)0x2600, profile.Registers.Single(r => r.Id == "manual_mv").Address);
        Assert.Equal((ushort)0x2A00, profile.Registers.Single(r => r.Id == "prop_band").Address);
        Assert.Equal((ushort)0x2C00, profile.Registers.Single(r => r.Id == "input_type").Address);
        Assert.Equal((ushort)0x3100, profile.Registers.Single(r => r.Id == "protocol_setting").Address);
        Assert.Equal((ushort)0x3335, profile.Registers.Single(r => r.Id == "lct_cool_min_on_time").Address);
    }

    [Fact]
    public async Task Repository_LoadsAndValidates_PulsHgx1050Profile()
    {
        string hgxPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "profiles", "puls_hgx1050.json"));
        Assert.True(File.Exists(hgxPath), $"Puls HGX-1050 profile not found at {hgxPath}");

        var repo = new DeviceProfileRepository();
        DeviceProfile profile = await repo.LoadAsync(hgxPath);

        Assert.Equal("puls-hgx1050-v1", profile.ProfileId);
        Assert.Empty(repo.Validate(profile));
        Assert.Equal(12, profile.Registers.Count);
        Assert.Equal((ushort)0, profile.Registers.Single(r => r.Id == "weight_display_hi").Address);
        Assert.Equal((ushort)2, profile.Registers.Single(r => r.Id == "status_word").Address);
        Assert.Equal((ushort)3, profile.Registers.Single(r => r.Id == "control_word").Address);
        Assert.Equal((ushort)4, profile.Registers.Single(r => r.Id == "active_recipe_no").Address);
        Assert.Equal((ushort)9, profile.Registers.Single(r => r.Id == "seth_target_weight_hi").Address);
        Assert.Equal((ushort)11, profile.Registers.Single(r => r.Id == "firmware_version").Address);
    }

    [Fact]
    public async Task Repository_LoadsAndValidates_StauffLpm2PlusProfile()
    {
        string stauffPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "profiles", "stauff_lpm2_plus.json"));
        Assert.True(File.Exists(stauffPath), $"Stauff LPM-II-plus profile not found at {stauffPath}");

        var repo = new DeviceProfileRepository();
        DeviceProfile profile = await repo.LoadAsync(stauffPath);

        Assert.Equal("stauff-lpm2-plus-v1", profile.ProfileId);
        Assert.Empty(repo.Validate(profile));
        Assert.Equal(75, profile.Registers.Count);
        Assert.Equal((ushort)0, profile.Registers.Single(r => r.Id == "product_id").Address);
        Assert.Equal((ushort)21, profile.Registers.Single(r => r.Id == "command_register").Address);
        Assert.Equal((ushort)30, profile.Registers.Single(r => r.Id == "status_code").Address);
        Assert.Equal((ushort)31, profile.Registers.Single(r => r.Id == "status_flags").Address);
        Assert.Equal((ushort)33, profile.Registers.Single(r => r.Id == "fluid_temperature").Address);
        Assert.Equal((ushort)34, profile.Registers.Single(r => r.Id == "moisture_rh").Address);
        Assert.Equal((ushort)40, profile.Registers.Single(r => r.Id == "particle_count_4um").Address);
        Assert.Equal((ushort)56, profile.Registers.Single(r => r.Id == "result_code_4um_basic").Address);
        Assert.Equal((ushort)123, profile.Registers.Single(r => r.Id == "calibration_led_level_initial").Address);
    }

    [Fact]
    public async Task Repository_RoundTrips_Json_Yaml_And_Csv()
    {
        var repo = new DeviceProfileRepository();
        var original = new DeviceProfile
        {
            ProfileId = "test-device",
            DeviceInfo = new DeviceInfoMetadata { Name = "Test Cihazı", VendorName = "Acme", ProductCode = "T1" },
            Registers =
            [
                new RegisterDefinition
                {
                    Id = "v_l1",
                    Name = "Gerilim L1",
                    Area = ModbusArea.InputRegister,
                    FunctionCode = 4,
                    Address = 10,
                    Length = 1,
                    DataType = ModbusDataType.UInt16,
                    Scale = 0.1,
                    Unit = "V"
                }
            ]
        };

        string jsonFile = Path.Combine(_tempDir, "test.json");
        string yamlFile = Path.Combine(_tempDir, "test.yaml");
        string csvFile = Path.Combine(_tempDir, "test.csv");

        await repo.SaveAsync(original, jsonFile);
        await repo.SaveAsync(original, yamlFile);
        await repo.SaveAsync(original, csvFile);

        DeviceProfile fromJson = await repo.LoadAsync(jsonFile);
        DeviceProfile fromYaml = await repo.LoadAsync(yamlFile);
        DeviceProfile fromCsv = await repo.LoadAsync(csvFile);

        Assert.Equal("Test Cihazı", fromJson.DeviceInfo.Name);
        Assert.Equal("Test Cihazı", fromYaml.DeviceInfo.Name);
        Assert.Single(fromCsv.Registers);
        Assert.Equal(0.1, fromCsv.Registers[0].Scale, precision: 3);
    }

    [Fact]
    public async Task TabularProfileImporter_ImportsCsvAndExcelWithOneBasedConversion()
    {
        var importer = new TabularProfileImporter();

        string csvPath = Path.Combine(_tempDir, "map.csv");
        await File.WriteAllTextAsync(csvPath,
            "Adres;Ad;Alan;Tip;BaytSirasi;Olcek;Birim\n" +
            "40001;Motor Akımı;Holding;Float32;CDAB;0.1;A\n" +
            "30005;Ortam Sıcaklığı;Input;Int16;ABCD;0.1;°C\n");

        TabularImportPreview csvPreview = await importer.ReadPreviewAsync(csvPath);
        var mapping = new TabularColumnMapping
        {
            AddressColumn = "Adres",
            NameColumn = "Ad",
            AreaOrFcColumn = "Alan",
            DataTypeColumn = "Tip",
            ByteOrderColumn = "BaytSirasi",
            ScaleColumn = "Olcek",
            UnitColumn = "Birim",
            SourceAddressBase = 1
        };

        DeviceProfile csvProfile = importer.ConvertToProfile(csvPreview, mapping, new DeviceInfoMetadata { Name = "CSV Cihazı" });
        Assert.Equal(2, csvProfile.Registers.Count);
        Assert.Equal((ushort)0, csvProfile.Registers[0].Address);
        Assert.Equal(ByteOrder.CDAB, csvProfile.Registers[0].ByteOrder);
        Assert.Equal((ushort)4, csvProfile.Registers[1].Address);
        Assert.Equal((byte)4, csvProfile.Registers[1].FunctionCode);

        string xlsxPath = Path.Combine(_tempDir, "map.xlsx");
        using (var wb = new XLWorkbook())
        {
            IXLWorksheet ws = wb.Worksheets.Add("RegisterMap");
            ws.Cell(1, 1).Value = "Adres";
            ws.Cell(1, 2).Value = "Ad";
            ws.Cell(1, 3).Value = "Tip";
            ws.Cell(2, 1).Value = 100;
            ws.Cell(2, 2).Value = "Basınç";
            ws.Cell(2, 3).Value = "UInt16";
            wb.SaveAs(xlsxPath);
        }

        TabularImportPreview xlsxPreview = await importer.ReadPreviewAsync(xlsxPath);
        DeviceProfile xlsxProfile = importer.ConvertToProfile(xlsxPreview, new TabularColumnMapping
        {
            AddressColumn = "Adres",
            NameColumn = "Ad",
            DataTypeColumn = "Tip",
            SourceAddressBase = 0
        }, new DeviceInfoMetadata { Name = "Excel Cihazı" });

        Assert.Single(xlsxProfile.Registers);
        Assert.Equal((ushort)100, xlsxProfile.Registers[0].Address);
        Assert.Equal("Basınç", xlsxProfile.Registers[0].Name);
    }

    [Fact]
    public async Task DataLoggerService_WritesCsvAndSqlite_And_AlarmManagerTracksTransitions()
    {
        string csvLog = Path.Combine(_tempDir, "log.csv");
        string dbLog = Path.Combine(_tempDir, "log.db");

        var reg = new RegisterDefinition
        {
            Id = "temp",
            Name = "Sıcaklık",
            Unit = "°C",
            AlarmLow = 0,
            AlarmHigh = 85
        };

        var result = new PollResult
        {
            RegisterId = "temp",
            IsSuccess = true,
            RawDisplay = "0x42B4 0x0000",
            NumericValue = 90.0,
            DisplayValue = "90",
            AlarmState = AlarmState.HighAlarm
        };

        await using (var logger = new DataLoggerService())
        {
            await logger.StartAsync(csvLog, dbLog);
            await logger.LogSampleAsync("p1", reg, result);
            await logger.StopAsync();
        }

        string csvText = await File.ReadAllTextAsync(csvLog);
        Assert.Contains("Sıcaklık", csvText);
        Assert.Contains("HighAlarm", csvText);

        await using (var conn = new SqliteConnection($"Data Source={dbLog}"))
        {
            await conn.OpenAsync();
            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM TelemetrySamples";
            long count = (long)(await cmd.ExecuteScalarAsync())!;
            Assert.Equal(1L, count);
        }

        var alarmMgr = new AlarmManager();
        AlarmEvent? ev1 = alarmMgr.Evaluate(reg, result);
        AlarmEvent? evDuplicate = alarmMgr.Evaluate(reg, result);
        AlarmEvent? evCleared = alarmMgr.Evaluate(reg, new PollResult
        {
            RegisterId = "temp",
            IsSuccess = true,
            NumericValue = 45.0,
            DisplayValue = "45",
            AlarmState = AlarmState.Normal
        });

        Assert.NotNull(ev1);
        Assert.Equal(AlarmState.HighAlarm, ev1!.State);
        Assert.Null(evDuplicate);
        Assert.NotNull(evCleared);
        Assert.Equal(AlarmState.Normal, evCleared!.State);
    }

    public void Dispose()
    {
        try
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }
        catch
        {
            // Ignore locked SQLite file cleanup on Windows temp dir
        }
    }
}
