using System.Collections.ObjectModel;
using System.Data;
using System.IO;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ModbusStudio.Core.Models;
using ModbusStudio.Persistence;

namespace ModbusStudio.UI.ViewModels;

/// <summary>
/// ViewModel for the CSV / Excel device profile import wizard.
/// </summary>
public sealed partial class ImportWizardViewModel : ObservableObject
{
    private readonly TabularProfileImporter _importer;
    private TabularImportPreview? _preview;

    public ImportWizardViewModel(TabularProfileImporter importer)
    {
        _importer = importer;
    }

    [ObservableProperty]
    private string _filePath = string.Empty;

    [ObservableProperty]
    private string _deviceName = "Yeni İçe Aktarılan Cihaz";

    [ObservableProperty]
    private string _vendorName = string.Empty;

    [ObservableProperty]
    private string _productCode = string.Empty;

    [ObservableProperty]
    private int _sourceAddressBase;

    [ObservableProperty]
    private string? _selectedSheet;

    [ObservableProperty]
    private string? _addressColumn;

    [ObservableProperty]
    private string? _nameColumn;

    [ObservableProperty]
    private string? _areaColumn;

    [ObservableProperty]
    private string? _dataTypeColumn;

    [ObservableProperty]
    private string? _byteOrderColumn;

    [ObservableProperty]
    private string? _scaleColumn;

    [ObservableProperty]
    private string? _offsetColumn;

    [ObservableProperty]
    private string? _unitColumn;

    [ObservableProperty]
    private string? _accessColumn;

    [ObservableProperty]
    private string? _alarmLowColumn;

    [ObservableProperty]
    private string? _alarmHighColumn;

    [ObservableProperty]
    private string? _descriptionColumn;

    [ObservableProperty]
    private DataView? _previewTableView;

    [ObservableProperty]
    private string _statusMessage = "Bir CSV veya Excel (.xlsx) dosyası seçin.";

    public ObservableCollection<string> SheetNames { get; } = new();
    public ObservableCollection<string> AvailableColumns { get; } = new();
    public ObservableCollection<string> OptionalColumns { get; } = new() { "(Yok)" };

    public DeviceProfile? ResultingProfile { get; private set; }

    public async Task LoadFileAsync(string path, string? sheet = null)
    {
        try
        {
            FilePath = path;
            _preview = await _importer.ReadPreviewAsync(path, sheet);

            SheetNames.Clear();
            foreach (string s in _preview.SheetNames)
                SheetNames.Add(s);

            SelectedSheet = _preview.SelectedSheet;

            AvailableColumns.Clear();
            OptionalColumns.Clear();
            OptionalColumns.Add("(Yok)");

            foreach (string col in _preview.Columns)
            {
                AvailableColumns.Add(col);
                OptionalColumns.Add(col);
            }

            AutoGuessMappings(_preview.Columns);
            BuildPreviewDataView(_preview);
            StatusMessage = _preview.Rows.Count > 0
                ? $"{_preview.Rows.Count} satır yüklendi. Sütunları eşleştirin."
                : "Tablo satırı bulunamadı.";
        }
        catch (Exception ex)
        {
            StatusMessage = $"Dosya okuma hatası: {ex.Message}";
        }
    }

    partial void OnSelectedSheetChanged(string? value)
    {
        if (!string.IsNullOrWhiteSpace(FilePath) && !string.IsNullOrWhiteSpace(value) && _preview is not null && _preview.SelectedSheet != value)
            _ = LoadFileAsync(FilePath, value);
    }

    [RelayCommand]
    private void BuildProfile()
    {
        if (_preview is null)
        {
            StatusMessage = "Önce bir dosya yükleyin.";
            return;
        }

        if (string.IsNullOrWhiteSpace(AddressColumn) || string.IsNullOrWhiteSpace(NameColumn))
        {
            StatusMessage = "Adres ve Ad sütunları zorunludur.";
            return;
        }

        var mapping = new TabularColumnMapping
        {
            AddressColumn = AddressColumn,
            NameColumn = NameColumn,
            AreaOrFcColumn = NormalizeOptional(AreaColumn),
            DataTypeColumn = NormalizeOptional(DataTypeColumn),
            ByteOrderColumn = NormalizeOptional(ByteOrderColumn),
            ScaleColumn = NormalizeOptional(ScaleColumn),
            OffsetColumn = NormalizeOptional(OffsetColumn),
            UnitColumn = NormalizeOptional(UnitColumn),
            AccessColumn = NormalizeOptional(AccessColumn),
            AlarmLowColumn = NormalizeOptional(AlarmLowColumn),
            AlarmHighColumn = NormalizeOptional(AlarmHighColumn),
            DescriptionColumn = NormalizeOptional(DescriptionColumn),
            SourceAddressBase = SourceAddressBase
        };

        var info = new DeviceInfoMetadata
        {
            Name = string.IsNullOrWhiteSpace(DeviceName) ? Path.GetFileNameWithoutExtension(FilePath) : DeviceName.Trim(),
            VendorName = VendorName.Trim(),
            ProductCode = ProductCode.Trim(),
            AutoMatchFc43 = !string.IsNullOrWhiteSpace(ProductCode)
        };

        ResultingProfile = _importer.ConvertToProfile(_preview, mapping, info);
        StatusMessage = $"{ResultingProfile.Registers.Count} register başarıyla dönüştürüldü.";
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) || value == "(Yok)" ? null : value;

    private void AutoGuessMappings(IReadOnlyList<string> cols)
    {
        AddressColumn = FindFirst(cols, "adres", "address", "reg") ?? cols.FirstOrDefault();
        NameColumn = FindFirst(cols, "ad", "name", "tag", "etiket", "parameter") ?? cols.Skip(1).FirstOrDefault();
        AreaColumn = FindFirst(cols, "alan", "area", "fc", "function") ?? "(Yok)";
        DataTypeColumn = FindFirst(cols, "tip", "type", "datatype") ?? "(Yok)";
        ByteOrderColumn = FindFirst(cols, "bayt", "byte", "endian") ?? "(Yok)";
        ScaleColumn = FindFirst(cols, "ölçek", "olcek", "scale", "katsayı") ?? "(Yok)";
        OffsetColumn = FindFirst(cols, "ofset", "offset") ?? "(Yok)";
        UnitColumn = FindFirst(cols, "birim", "unit") ?? "(Yok)";
        AccessColumn = FindFirst(cols, "erişim", "erisim", "access") ?? "(Yok)";
        AlarmLowColumn = FindFirst(cols, "low", "alt") ?? "(Yok)";
        AlarmHighColumn = FindFirst(cols, "high", "üst", "ust") ?? "(Yok)";
        DescriptionColumn = FindFirst(cols, "açıklama", "aciklama", "desc") ?? "(Yok)";
    }

    private static string? FindFirst(IReadOnlyList<string> cols, params string[] keywords)
        => cols.FirstOrDefault(c => keywords.Any(k => c.Contains(k, StringComparison.OrdinalIgnoreCase)));

    private void BuildPreviewDataView(TabularImportPreview preview)
    {
        var dt = new DataTable();
        foreach (string col in preview.Columns)
            dt.Columns.Add(col);

        foreach (var row in preview.Rows.Take(50))
        {
            var dr = dt.NewRow();
            foreach (string col in preview.Columns)
                dr[col] = row.GetValueOrDefault(col, string.Empty);
            dt.Rows.Add(dr);
        }

        PreviewTableView = dt.DefaultView;
    }
}
