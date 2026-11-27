using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using ClosedXML.Excel;
using CsvHelper;
using CsvHelper.Configuration;
using ModbusStudio.Core.Decoding;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Persistence;

/// <summary>
/// Preview table loaded from an Excel (.xlsx) or CSV file before column mapping.
/// </summary>
public sealed class TabularImportPreview
{
    public string FilePath { get; init; } = string.Empty;
    public List<string> SheetNames { get; init; } = new();
    public string SelectedSheet { get; init; } = string.Empty;
    public List<string> Columns { get; init; } = new();
    public List<Dictionary<string, string>> Rows { get; init; } = new();
}

/// <summary>
/// Column mapping selected by the user in the CSV / Excel import wizard.
/// </summary>
public sealed class TabularColumnMapping
{
    public string AddressColumn { get; set; } = string.Empty;
    public string NameColumn { get; set; } = string.Empty;
    public string? AreaOrFcColumn { get; set; }
    public string? DataTypeColumn { get; set; }
    public string? ByteOrderColumn { get; set; }
    public string? ScaleColumn { get; set; }
    public string? OffsetColumn { get; set; }
    public string? UnitColumn { get; set; }
    public string? AccessColumn { get; set; }
    public string? DescriptionColumn { get; set; }
    public string? AlarmLowColumn { get; set; }
    public string? AlarmHighColumn { get; set; }
    public int SourceAddressBase { get; set; }
}

/// <summary>
/// Imports manufacturer register maps from CSV or Excel (.xlsx) into DeviceProfile templates.
/// </summary>
public sealed class TabularProfileImporter
{
    public Task<TabularImportPreview> ReadPreviewAsync(
        string filePath,
        string? sheetName = null,
        string? csvDelimiter = null,
        CancellationToken cancellationToken = default)
    {
        if (!File.Exists(filePath))
            throw new FileNotFoundException($"Dosya bulunamadı: {filePath}", filePath);

        string ext = Path.GetExtension(filePath).ToLowerInvariant();
        return ext switch
        {
            ".xlsx" or ".xlsm" => Task.Run(() => ReadExcel(filePath, sheetName), cancellationToken),
            ".csv" or ".txt" => Task.Run(() => ReadCsv(filePath, csvDelimiter), cancellationToken),
            _ => throw new NotSupportedException($"Desteklenmeyen dosya formatı: {ext} (Yalnızca CSV ve Excel .xlsx desteklenir)")
        };
    }

    public DeviceProfile ConvertToProfile(
        TabularImportPreview preview,
        TabularColumnMapping mapping,
        DeviceInfoMetadata deviceInfo,
        string? profileId = null)
    {
        if (string.IsNullOrWhiteSpace(mapping.AddressColumn))
            throw new ArgumentException("Adres sütunu seçilmelidir.");
        if (string.IsNullOrWhiteSpace(mapping.NameColumn))
            throw new ArgumentException("Ad sütunu seçilmelidir.");

        var registers = new List<RegisterDefinition>();
        var usedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var row in preview.Rows)
        {
            string rawAddrText = GetValue(row, mapping.AddressColumn);
            string name = GetValue(row, mapping.NameColumn);
            if (string.IsNullOrWhiteSpace(rawAddrText) || string.IsNullOrWhiteSpace(name))
                continue;

            if (!TryParseAddress(rawAddrText, out int parsedAddress))
                continue;

            ModbusArea area = ParseArea(GetValue(row, mapping.AreaOrFcColumn), parsedAddress, mapping.SourceAddressBase);
            byte fc = area switch
            {
                ModbusArea.Coil => 1,
                ModbusArea.DiscreteInput => 2,
                ModbusArea.InputRegister => 4,
                _ => 3
            };

            ushort zeroBasedAddress = AddressConverter.ToZeroBased(parsedAddress, mapping.SourceAddressBase, area);
            ModbusDataType dataType = ParseDataType(GetValue(row, mapping.DataTypeColumn), area);
            ByteOrder byteOrder = ParseByteOrder(GetValue(row, mapping.ByteOrderColumn));
            double scale = TryParseDouble(GetValue(row, mapping.ScaleColumn), 1.0);
            double offset = TryParseDouble(GetValue(row, mapping.OffsetColumn), 0.0);
            string unit = GetValue(row, mapping.UnitColumn);
            RegisterAccess access = ParseAccess(GetValue(row, mapping.AccessColumn), area);
            string description = GetValue(row, mapping.DescriptionColumn);
            double? alarmLow = TryParseNullableDouble(GetValue(row, mapping.AlarmLowColumn));
            double? alarmHigh = TryParseNullableDouble(GetValue(row, mapping.AlarmHighColumn));

            string baseId = Slugify(name);
            string id = baseId;
            int suffix = 2;
            while (!usedIds.Add(id))
                id = $"{baseId}_{suffix++}";

            registers.Add(new RegisterDefinition
            {
                Id = id,
                Name = name.Trim(),
                Area = area,
                FunctionCode = fc,
                WriteFunctionCode = access == RegisterAccess.ReadWrite
                    ? (area == ModbusArea.Coil ? (byte)5 : (byte)6)
                    : null,
                Address = zeroBasedAddress,
                Length = DeviceProfileRepository.GetDefaultLength(dataType),
                DataType = dataType,
                ByteOrder = byteOrder,
                Scale = scale,
                Offset = offset,
                Unit = unit.Trim(),
                Access = access,
                AlarmLow = alarmLow,
                AlarmHigh = alarmHigh,
                Description = description.Trim()
            });
        }

        return new DeviceProfile
        {
            SchemaVersion = "1.0",
            ProfileId = string.IsNullOrWhiteSpace(profileId) ? Slugify(deviceInfo.Name) : profileId,
            DeviceInfo = deviceInfo,
            Defaults = new ProfileDefaults { AddressBase = 0, ByteOrder = ByteOrder.ABCD },
            Registers = registers
        };
    }

    private static TabularImportPreview ReadExcel(string filePath, string? requestedSheet)
    {
        using var workbook = new XLWorkbook(filePath);
        var sheetNames = workbook.Worksheets.Select(ws => ws.Name).ToList();
        IXLWorksheet sheet = !string.IsNullOrWhiteSpace(requestedSheet) && workbook.Worksheets.Contains(requestedSheet)
            ? workbook.Worksheet(requestedSheet)
            : workbook.Worksheets.First();

        var columns = new List<string>();
        var rows = new List<Dictionary<string, string>>();
        var usedRange = sheet.RangeUsed();
        if (usedRange is null)
        {
            return new TabularImportPreview
            {
                FilePath = filePath,
                SheetNames = sheetNames,
                SelectedSheet = sheet.Name
            };
        }

        var headerRow = usedRange.FirstRow();
        int colCount = usedRange.ColumnCount();
        for (int c = 1; c <= colCount; c++)
        {
            string header = headerRow.Cell(c).GetFormattedString().Trim();
            columns.Add(string.IsNullOrWhiteSpace(header) ? $"Sütun{c}" : header);
        }

        foreach (var dataRow in usedRange.Rows().Skip(1))
        {
            var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            bool anyNonEmpty = false;
            for (int c = 1; c <= colCount; c++)
            {
                string val = dataRow.Cell(c).GetFormattedString().Trim();
                if (!string.IsNullOrEmpty(val))
                    anyNonEmpty = true;
                dict[columns[c - 1]] = val;
            }

            if (anyNonEmpty)
                rows.Add(dict);
        }

        return new TabularImportPreview
        {
            FilePath = filePath,
            SheetNames = sheetNames,
            SelectedSheet = sheet.Name,
            Columns = columns,
            Rows = rows
        };
    }

    private static TabularImportPreview ReadCsv(string filePath, string? delimiter)
    {
        string firstLine = File.ReadLines(filePath, Encoding.UTF8).FirstOrDefault() ?? string.Empty;
        string detectedDelimiter = !string.IsNullOrEmpty(delimiter)
            ? delimiter
            : (firstLine.Count(c => c == ';') > firstLine.Count(c => c == ',') ? ";" : ",");

        using var reader = new StreamReader(filePath, Encoding.UTF8);
        using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
        {
            Delimiter = detectedDelimiter,
            HeaderValidated = null,
            MissingFieldFound = null
        });

        var columns = new List<string>();
        var rows = new List<Dictionary<string, string>>();

        if (csv.Read() && csv.ReadHeader())
        {
            if (csv.HeaderRecord is not null)
                columns.AddRange(csv.HeaderRecord.Select((h, idx) => string.IsNullOrWhiteSpace(h) ? $"Sütun{idx + 1}" : h.Trim()));

            while (csv.Read())
            {
                var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < columns.Count; i++)
                    dict[columns[i]] = (csv.GetField(i) ?? string.Empty).Trim();
                rows.Add(dict);
            }
        }

        return new TabularImportPreview
        {
            FilePath = filePath,
            SheetNames = ["CSV"],
            SelectedSheet = "CSV",
            Columns = columns,
            Rows = rows
        };
    }

    private static string GetValue(Dictionary<string, string> row, string? columnName)
        => !string.IsNullOrWhiteSpace(columnName) && row.TryGetValue(columnName, out string? v) ? v : string.Empty;

    private static bool TryParseAddress(string text, out int address)
    {
        string cleaned = text.Trim();
        if (cleaned.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            return int.TryParse(cleaned[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out address);

        return int.TryParse(cleaned, NumberStyles.Integer, CultureInfo.InvariantCulture, out address);
    }

    private static ModbusArea ParseArea(string text, int rawAddress, int addressBase)
    {
        string t = text.Trim().ToLowerInvariant();
        if (t.Contains("coil") || t is "1" or "fc1" or "fc01" or "01")
            return ModbusArea.Coil;
        if (t.Contains("discrete") || t.Contains("input bit") || t is "2" or "fc2" or "fc02" or "02")
            return ModbusArea.DiscreteInput;
        if (t.Contains("input") || t is "4" or "fc4" or "fc04" or "04")
            return ModbusArea.InputRegister;
        if (t.Contains("holding") || t is "3" or "fc3" or "fc03" or "03")
            return ModbusArea.HoldingRegister;

        if (addressBase == 1)
        {
            if (rawAddress is >= 10001 and <= 19999 or >= 100001 and <= 165536) return ModbusArea.DiscreteInput;
            if (rawAddress is >= 30001 and <= 39999 or >= 300001 and <= 365536) return ModbusArea.InputRegister;
            if (rawAddress is >= 40001 and <= 49999 or >= 400001 and <= 465536) return ModbusArea.HoldingRegister;
            if (rawAddress is >= 1 and <= 9999) return ModbusArea.Coil;
        }

        return ModbusArea.HoldingRegister;
    }

    private static ModbusDataType ParseDataType(string text, ModbusArea area)
    {
        if (area is ModbusArea.Coil or ModbusArea.DiscreteInput)
            return ModbusDataType.Bool;

        string t = text.Trim().ToLowerInvariant().Replace(" ", "").Replace("-", "").Replace("_", "");
        return t switch
        {
            "bool" or "boolean" or "bit" => ModbusDataType.Bool,
            "int16" or "s16" or "short" or "i16" => ModbusDataType.Int16,
            "uint16" or "u16" or "word" or "ushort" => ModbusDataType.UInt16,
            "int32" or "s32" or "dint" or "i32" or "long" => ModbusDataType.Int32,
            "uint32" or "u32" or "dword" or "udint" => ModbusDataType.UInt32,
            "float" or "float32" or "real" or "f32" or "single" => ModbusDataType.Float32,
            "double" or "float64" or "lreal" or "f64" => ModbusDataType.Float64,
            "hex" => ModbusDataType.Hex,
            "binary" or "bin" => ModbusDataType.Binary,
            "ascii" or "string" or "asciistring" => ModbusDataType.AsciiString,
            _ => ModbusDataType.UInt16
        };
    }

    private static ByteOrder ParseByteOrder(string text)
    {
        string t = text.Trim().ToUpperInvariant();
        return t switch
        {
            "DCBA" => ByteOrder.DCBA,
            "CDAB" => ByteOrder.CDAB,
            "BADC" => ByteOrder.BADC,
            _ => ByteOrder.ABCD
        };
    }

    private static RegisterAccess ParseAccess(string text, ModbusArea area)
    {
        if (area is ModbusArea.DiscreteInput or ModbusArea.InputRegister)
            return RegisterAccess.ReadOnly;

        string t = text.Trim().ToLowerInvariant();
        if (t.Contains("rw") || t.Contains("write") || t.Contains("yaz"))
            return RegisterAccess.ReadWrite;

        return RegisterAccess.ReadOnly;
    }

    private static double TryParseDouble(string text, double fallback)
        => double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : fallback;

    private static double? TryParseNullableDouble(string text)
        => double.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double v) ? v : null;

    private static string Slugify(string text)
    {
        string normalized = text.Trim().ToLowerInvariant()
            .Replace('ğ', 'g').Replace('ü', 'u').Replace('ş', 's')
            .Replace('ı', 'i').Replace('ö', 'o').Replace('ç', 'c');
        string slug = Regex.Replace(normalized, @"[^a-z0-9]+", "_").Trim('_');
        return string.IsNullOrEmpty(slug) ? "tag" : slug;
    }
}
