using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CsvHelper;
using CsvHelper.Configuration;
using ModbusStudio.Core.Decoding;
using ModbusStudio.Core.Interfaces;
using ModbusStudio.Core.Models;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace ModbusStudio.Persistence;

/// <summary>
/// Loads, saves, validates, and matches device profiles across JSON, YAML, and CSV formats.
/// </summary>
public sealed class DeviceProfileRepository : IDeviceProfileRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };

    private static readonly ISerializer YamlSerializer = new SerializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .ConfigureDefaultValuesHandling(DefaultValuesHandling.OmitNull)
        .Build();

    private static readonly IDeserializer YamlDeserializer = new DeserializerBuilder()
        .WithNamingConvention(CamelCaseNamingConvention.Instance)
        .IgnoreUnmatchedProperties()
        .Build();

    public async Task<DeviceProfile> LoadAsync(string filePath, CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Profil dosyası bulunamadı: {filePath}", filePath);

        string ext = Path.GetExtension(filePath).ToLowerInvariant();
        string content = await File.ReadAllTextAsync(filePath, Encoding.UTF8, cancellationToken).ConfigureAwait(false);

        DeviceProfile profile = ext switch
        {
            ".json" => JsonSerializer.Deserialize<DeviceProfile>(content, JsonOptions)
                       ?? throw new InvalidDataException("JSON profili çözümlenemedi."),
            ".yaml" or ".yml" => YamlDeserializer.Deserialize<DeviceProfile>(content)
                                 ?? throw new InvalidDataException("YAML profili çözümlenemedi."),
            ".csv" => LoadFromCsv(filePath),
            _ => throw new NotSupportedException($"Desteklenmeyen profil uzantısı: {ext}")
        };

        NormalizeToZeroBased(profile);
        return profile;
    }

    public async Task SaveAsync(DeviceProfile profile, string filePath, CancellationToken cancellationToken = default)
    {
        NormalizeToZeroBased(profile);

        string? dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        string ext = Path.GetExtension(filePath).ToLowerInvariant();
        switch (ext)
        {
            case ".json":
                string json = JsonSerializer.Serialize(profile, JsonOptions);
                await File.WriteAllTextAsync(filePath, json, Encoding.UTF8, cancellationToken).ConfigureAwait(false);
                break;

            case ".yaml":
            case ".yml":
                string yaml = YamlSerializer.Serialize(profile);
                await File.WriteAllTextAsync(filePath, yaml, Encoding.UTF8, cancellationToken).ConfigureAwait(false);
                break;

            case ".csv":
                await SaveToCsvAsync(profile, filePath, cancellationToken).ConfigureAwait(false);
                break;

            default:
                throw new NotSupportedException($"Desteklenmeyen profil uzantısı: {ext}");
        }
    }

    public IReadOnlyList<string> Validate(DeviceProfile profile)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(profile.ProfileId))
            errors.Add("profileId boş olamaz.");
        if (string.IsNullOrWhiteSpace(profile.DeviceInfo.Name))
            errors.Add("deviceInfo.name boş olamaz.");

        var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var reg in profile.Registers)
        {
            if (string.IsNullOrWhiteSpace(reg.Id))
                errors.Add("Register 'id' alanı boş olamaz.");
            else if (!ids.Add(reg.Id))
                errors.Add($"Yinelenen register id: {reg.Id}");

            if (reg.Length is < 1 or > 125)
                errors.Add($"{reg.Id}: Length 1..125 aralığında olmalıdır.");
        }

        return errors;
    }

    public async Task<IReadOnlyList<(string FilePath, DeviceProfile Profile)>> LoadAllFromDirectoryAsync(
        string directoryPath,
        CancellationToken cancellationToken = default)
    {
        var list = new List<(string, DeviceProfile)>();
        if (!Directory.Exists(directoryPath))
            return list;

        IEnumerable<string> files = Directory.EnumerateFiles(directoryPath, "*.*")
            .Where(f =>
            {
                string name = Path.GetFileName(f);
                if (name.Equals("schema.json", StringComparison.OrdinalIgnoreCase))
                    return false;
                string ext = Path.GetExtension(f).ToLowerInvariant();
                return ext is ".json" or ".yaml" or ".yml";
            });

        foreach (string file in files)
        {
            cancellationToken.ThrowIfCancellationRequested();
            try
            {
                DeviceProfile profile = await LoadAsync(file, cancellationToken).ConfigureAwait(false);
                list.Add((file, profile));
            }
            catch
            {
                // Ignore non-profile JSON/YAML files in directory
            }
        }

        return list;
    }

    public async Task<(string FilePath, DeviceProfile Profile)?> FindMatchingProfileAsync(
        DeviceIdentity identity,
        string directoryPath,
        CancellationToken cancellationToken = default)
    {
        var all = await LoadAllFromDirectoryAsync(directoryPath, cancellationToken).ConfigureAwait(false);
        foreach (var item in all)
        {
            if (!item.Profile.DeviceInfo.AutoMatchFc43)
                continue;

            bool vendorOk = string.IsNullOrWhiteSpace(item.Profile.DeviceInfo.VendorName)
                || string.Equals(identity.VendorName.Trim(), item.Profile.DeviceInfo.VendorName.Trim(), StringComparison.OrdinalIgnoreCase);
            bool productOk = !string.IsNullOrWhiteSpace(item.Profile.DeviceInfo.ProductCode)
                && (string.Equals(identity.ProductCode.Trim(), item.Profile.DeviceInfo.ProductCode.Trim(), StringComparison.OrdinalIgnoreCase)
                    || string.Equals(identity.ModelName.Trim(), item.Profile.DeviceInfo.ProductCode.Trim(), StringComparison.OrdinalIgnoreCase));

            if (vendorOk && productOk)
                return item;
        }

        return null;
    }

    private static void NormalizeToZeroBased(DeviceProfile profile)
    {
        bool wasOneBased = profile.Defaults.AddressBase == 1;
        foreach (var reg in profile.Registers)
        {
            if (wasOneBased)
                reg.Address = AddressConverter.ToZeroBased(reg.Address, 1, reg.Area);

            reg.FunctionCode = RegisterDefinition.GetEffectiveReadFunctionCode(reg.Area, reg.FunctionCode);
            reg.WriteFunctionCode = RegisterDefinition.GetEffectiveWriteFunctionCode(reg.Area, reg.WriteFunctionCode, reg.Access, reg.Length);
        }

        if (wasOneBased)
            profile.Defaults.AddressBase = 0;
    }

    private static DeviceProfile LoadFromCsv(string filePath)
    {
        using var reader = new StreamReader(filePath, Encoding.UTF8);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            HeaderValidated = null,
            MissingFieldFound = null
        });

        var records = csv.GetRecords<CsvProfileRow>().ToList();
        var profile = new DeviceProfile
        {
            ProfileId = Path.GetFileNameWithoutExtension(filePath),
            DeviceInfo = new DeviceInfoMetadata { Name = Path.GetFileNameWithoutExtension(filePath), AutoMatchFc43 = false }
        };

        int index = 0;
        foreach (var row in records)
        {
            index++;
            var area = Enum.TryParse<ModbusArea>(row.Area, true, out var parsedArea)
                ? parsedArea
                : ModbusArea.HoldingRegister;
            var dataType = Enum.TryParse<ModbusDataType>(row.DataType, true, out var parsedType)
                ? parsedType
                : ModbusDataType.UInt16;
            var byteOrder = Enum.TryParse<ByteOrder>(row.ByteOrder, true, out var parsedOrder)
                ? parsedOrder
                : ByteOrder.ABCD;
            var access = Enum.TryParse<RegisterAccess>(row.Access, true, out var parsedAccess)
                ? parsedAccess
                : RegisterAccess.ReadOnly;

            byte fc = row.FunctionCode ?? area switch
            {
                ModbusArea.Coil => (byte)1,
                ModbusArea.DiscreteInput => (byte)2,
                ModbusArea.InputRegister => (byte)4,
                _ => (byte)3
            };

            profile.Registers.Add(new RegisterDefinition
            {
                Id = string.IsNullOrWhiteSpace(row.Id) ? $"reg_{index}" : row.Id,
                Name = string.IsNullOrWhiteSpace(row.Name) ? $"Register {row.Address}" : row.Name,
                Area = area,
                FunctionCode = fc,
                Address = row.Address,
                Length = row.Length ?? GetDefaultLength(dataType),
                DataType = dataType,
                ByteOrder = byteOrder,
                Scale = row.Scale ?? 1.0,
                Offset = row.Offset ?? 0.0,
                Unit = row.Unit ?? string.Empty,
                Access = access,
                AlarmLow = row.AlarmLow,
                AlarmHigh = row.AlarmHigh,
                Description = row.Description ?? string.Empty
            });
        }

        return profile;
    }

    private static async Task SaveToCsvAsync(DeviceProfile profile, string filePath, CancellationToken cancellationToken)
    {
        await using var writer = new StreamWriter(filePath, false, new UTF8Encoding(true));
        await using var csv = new CsvWriter(writer, CultureInfo.InvariantCulture);

        var rows = profile.Registers.Select(r => new CsvProfileRow
        {
            Id = r.Id,
            Name = r.Name,
            Area = r.Area.ToString(),
            FunctionCode = r.FunctionCode,
            Address = r.Address,
            Length = r.Length,
            DataType = r.DataType.ToString(),
            ByteOrder = r.ByteOrder.ToString(),
            Scale = r.Scale,
            Offset = r.Offset,
            Unit = r.Unit,
            Access = r.Access.ToString(),
            AlarmLow = r.AlarmLow,
            AlarmHigh = r.AlarmHigh,
            Description = r.Description
        });

        await csv.WriteRecordsAsync(rows, cancellationToken).ConfigureAwait(false);
    }

    internal static ushort GetDefaultLength(ModbusDataType dataType) => dataType switch
    {
        ModbusDataType.Int32 or ModbusDataType.UInt32 or ModbusDataType.Float32 => 2,
        ModbusDataType.Float64 => 4,
        _ => 1
    };

    private sealed class CsvProfileRow
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Area { get; set; }
        public byte? FunctionCode { get; set; }
        public ushort Address { get; set; }
        public ushort? Length { get; set; }
        public string? DataType { get; set; }
        public string? ByteOrder { get; set; }
        public double? Scale { get; set; }
        public double? Offset { get; set; }
        public string? Unit { get; set; }
        public string? Access { get; set; }
        public double? AlarmLow { get; set; }
        public double? AlarmHigh { get; set; }
        public string? Description { get; set; }
    }
}
