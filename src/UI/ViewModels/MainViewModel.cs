using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using System.Windows;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ModbusStudio.Core.Decoding;
using ModbusStudio.Core.Interfaces;
using ModbusStudio.Core.Models;
using ModbusStudio.Core.Optimization;
using ModbusStudio.Discovery;
using ModbusStudio.Persistence;
using ModbusStudio.Simulator;
using ModbusStudio.Transport;

namespace ModbusStudio.UI.ViewModels;

public sealed class PersistentUserSettings
{
    // Active Tab
    public int SelectedTabIndex { get; set; }

    // Connection & Simulator
    public ModbusTransportKind SelectedTransport { get; set; } = ModbusTransportKind.Tcp;
    public string Host { get; set; } = "127.0.0.1";
    public int Port { get; set; } = 5502;
    public string SelectedComPort { get; set; } = "COM1";
    public int BaudRate { get; set; } = 9600;
    public int DataBits { get; set; } = 8;
    public ModbusParity SelectedParity { get; set; } = ModbusParity.None;
    public ModbusStopBits SelectedStopBits { get; set; } = ModbusStopBits.One;
    public byte UnitId { get; set; } = 1;
    public int TimeoutMs { get; set; } = 1000;
    public int RetryCount { get; set; } = 2;
    public bool AutoReconnect { get; set; } = true;
    public int SimulatorPort { get; set; } = 5502;

    // Profile & Live Monitor
    public string? ActiveProfileId { get; set; }
    public string? ActiveProfileFilePath { get; set; }
    public bool IsOneBasedAddressing { get; set; }
    public int PollIntervalMs { get; set; } = 1000;
    public bool PollOnlyFilteredRegisters { get; set; } = true;
    public bool MoveChangedToTop { get; set; }
    public string RegisterSearchText { get; set; } = string.Empty;
    public int RegisterAccessFilterIndex { get; set; }
    public ModbusFunctionCode SelectedManualFunction { get; set; } = ModbusFunctionCode.ReadHoldingRegisters;
    public int ManualAddress { get; set; }
    public ushort ManualCount { get; set; } = 2;
    public string ManualWriteValue { get; set; } = "100";
    public ModbusArea InspectorArea { get; set; } = ModbusArea.HoldingRegister;
    public int InspectorAddress { get; set; }

    // Auto Device Discovery
    public bool DiscoveryModeIsNetwork { get; set; }
    public string SelectedDiscoveryComPort { get; set; } = "Tüm COM Portları";
    public ModbusTransportKind DiscoverySerialTransport { get; set; } = ModbusTransportKind.Rtu;
    public ModbusTransportKind DiscoveryTcpTransport { get; set; } = ModbusTransportKind.Tcp;
    public bool ScanBaud1200 { get; set; }
    public bool ScanBaud2400 { get; set; }
    public bool ScanBaud4800 { get; set; }
    public bool ScanBaud9600 { get; set; } = true;
    public bool ScanBaud19200 { get; set; } = true;
    public bool ScanBaud38400 { get; set; } = true;
    public bool ScanBaud57600 { get; set; }
    public bool ScanBaud115200 { get; set; } = true;
    public bool ScanDataBits8 { get; set; } = true;
    public bool ScanDataBits7 { get; set; }
    public bool ScanParityNone { get; set; } = true;
    public bool ScanParityEven { get; set; } = true;
    public bool ScanParityOdd { get; set; }
    public bool ScanStopBits1 { get; set; } = true;
    public bool ScanStopBits2 { get; set; }
    public string DiscoveryStartIp { get; set; } = "192.168.1.1";
    public string DiscoveryEndIp { get; set; } = "192.168.1.254";
    public string DiscoveryPortsText { get; set; } = "502, 5502, 5020";
    public byte DiscoveryStartUnitId { get; set; } = 1;
    public byte DiscoveryEndUnitId { get; set; } = 10;
    public ushort DiscoveryProbeAddress { get; set; }
    public int DiscoveryTimeoutMs { get; set; } = 250;
    public bool DiscoveryStopOnFirst { get; set; }

    // Discovery & Address Scan
    public string SunSpecBaseAddressText { get; set; } = "40000";
    public ModbusArea ScanArea { get; set; } = ModbusArea.HoldingRegister;
    public int ScanStartAddress { get; set; }
    public int ScanEndAddress { get; set; } = 50;

    // Sniffer, Trend & Logging
    public int SnifferDirectionFilterIndex { get; set; }
    public string SnifferSearchText { get; set; } = string.Empty;
    public bool EnableCsvLog { get; set; } = true;
    public bool EnableSqliteLog { get; set; } = true;
    public string CsvLogPath { get; set; } = string.Empty;
    public string SqliteLogPath { get; set; } = string.Empty;

    // Workspace Mode & RS-232 Settings
    public bool IsRs232Workspace { get; set; }
    public int SelectedRs232TabIndex { get; set; }
    public string Rs232ComPort { get; set; } = "COM1";
    public int Rs232BaudRate { get; set; } = 9600;
    public int Rs232DataBits { get; set; } = 8;
    public ModbusParity Rs232Parity { get; set; } = ModbusParity.None;
    public ModbusStopBits Rs232StopBits { get; set; } = ModbusStopBits.One;
    public Rs232HandshakeKind Rs232Handshake { get; set; } = Rs232HandshakeKind.None;
    public bool Rs232DtrEnable { get; set; } = true;
    public bool Rs232RtsEnable { get; set; } = true;
    public Rs232LineEndingKind Rs232LineEnding { get; set; } = Rs232LineEndingKind.CrLf;
    public Rs232ChecksumKind Rs232Checksum { get; set; } = Rs232ChecksumKind.None;
    public string Rs232SendText { get; set; } = "READ?";
    public bool Rs232SendAsHex { get; set; }
    public int Rs232AutoSendIntervalMs { get; set; } = 1000;
    public bool Rs232PlotToTrend { get; set; } = true;
    public int Rs232AutoBaudModeIndex { get; set; }
    public bool Rs232AutoBaudIsActiveProbe { get; set; }
    public string Rs232ProbeCommandText { get; set; } = "READ?";
    public bool Rs232ProbeIsHex { get; set; }
    public int Rs232ListenWindowMs { get; set; } = 350;
    public bool Rs232StopOnFirstMatch { get; set; }
    public bool Rs232ScanBaud1200 { get; set; }
    public bool Rs232ScanBaud2400 { get; set; }
    public bool Rs232ScanBaud4800 { get; set; }
    public bool Rs232ScanBaud9600 { get; set; } = true;
    public bool Rs232ScanBaud19200 { get; set; } = true;
    public bool Rs232ScanBaud38400 { get; set; } = true;
    public bool Rs232ScanBaud57600 { get; set; }
    public bool Rs232ScanBaud115200 { get; set; } = true;
    public bool Rs232ScanDataBits8 { get; set; } = true;
    public bool Rs232ScanDataBits7 { get; set; }
    public bool Rs232ScanParityNone { get; set; } = true;
    public bool Rs232ScanParityEven { get; set; } = true;
    public bool Rs232ScanParityOdd { get; set; }
    public bool Rs232ScanStopBits1 { get; set; } = true;
    public bool Rs232ScanStopBits2 { get; set; }
}

public sealed record ProfileCatalogEntry(
    string FilePath,
    string ProfileId,
    string DisplayName,
    string VendorName,
    string ProductCode,
    int RegisterCount,
    string Description)
{
    public override string ToString() => DisplayName;
}

public sealed record BackupCatalogEntry(
    string FilePath,
    string BackupName,
    string DisplayName,
    DateTimeOffset CreatedAt,
    int EntryCount,
    string Source)
{
    public override string ToString() => DisplayName;
}

public sealed partial class ProfileBuilderRegisterItem : ObservableObject
{
    [ObservableProperty] private string _id = string.Empty;
    [ObservableProperty] private string _name = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(OneBasedAddress))]
    [NotifyPropertyChangedFor(nameof(ModiconAddress))]
    [NotifyPropertyChangedFor(nameof(HmiMonitouchAddress))]
    [NotifyPropertyChangedFor(nameof(FunctionCodeSummary))]
    [NotifyPropertyChangedFor(nameof(PlcAddressSummary))]
    private ModbusArea _area = ModbusArea.HoldingRegister;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FunctionCodeSummary))]
    [NotifyPropertyChangedFor(nameof(PlcAddressSummary))]
    private byte _functionCode = 3;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FunctionCodeSummary))]
    [NotifyPropertyChangedFor(nameof(PlcAddressSummary))]
    private byte? _writeFunctionCode;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HexAddress))]
    [NotifyPropertyChangedFor(nameof(OneBasedAddress))]
    [NotifyPropertyChangedFor(nameof(ModiconAddress))]
    [NotifyPropertyChangedFor(nameof(HmiMonitouchAddress))]
    [NotifyPropertyChangedFor(nameof(PlcAddressSummary))]
    private ushort _address;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FunctionCodeSummary))]
    [NotifyPropertyChangedFor(nameof(PlcAddressSummary))]
    private ushort _length = 1;

    [ObservableProperty] private ModbusDataType _dataType = ModbusDataType.UInt16;
    [ObservableProperty] private ByteOrder _byteOrder = ByteOrder.ABCD;
    [ObservableProperty] private double _scale = 1.0;
    [ObservableProperty] private double _offset;
    [ObservableProperty] private string _unit = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(FunctionCodeSummary))]
    [NotifyPropertyChangedFor(nameof(PlcAddressSummary))]
    private RegisterAccess _access = RegisterAccess.ReadOnly;

    [ObservableProperty] private double? _alarmLow;
    [ObservableProperty] private double? _alarmHigh;
    [ObservableProperty] private string _bitLabelsText = string.Empty;
    [ObservableProperty] private string _description = string.Empty;

    public string HexAddress => $"0x{Address:X4}";
    public int OneBasedAddress => AddressConverter.ToDisplayAddress(Address, 1, Area);
    public string ModiconAddress => RegisterDefinition.FormatModiconAddress(Area, Address);
    public string HmiMonitouchAddress => RegisterDefinition.FormatHmiMonitouchAddress(Area, Address);
    public string FunctionCodeSummary => RegisterDefinition.FormatFunctionCodeSummary(Area, FunctionCode, WriteFunctionCode, Access, Length);
    public string PlcAddressSummary => RegisterDefinition.FormatPlcAddressSummary(Area, Address, FunctionCode, WriteFunctionCode, Access, Length);

    public RegisterDefinition ToRegisterDefinition()
    {
        byte fc = Area switch
        {
            ModbusArea.Coil => (byte)1,
            ModbusArea.DiscreteInput => (byte)2,
            ModbusArea.InputRegister => (byte)4,
            _ => (byte)3
        };

        byte? wfc = WriteFunctionCode;
        if (Access != RegisterAccess.ReadOnly && !wfc.HasValue)
        {
            wfc = Area == ModbusArea.Coil
                ? (byte)5
                : (Length > 1 ? (byte)16 : (byte)6);
        }

        return new RegisterDefinition
        {
            Id = string.IsNullOrWhiteSpace(Id) ? $"reg_{Address}" : Id.Trim(),
            Name = string.IsNullOrWhiteSpace(Name) ? $"Register {Address}" : Name.Trim(),
            Area = Area,
            FunctionCode = fc,
            WriteFunctionCode = wfc,
            Address = Address,
            Length = Math.Max((ushort)1, Length),
            DataType = DataType,
            ByteOrder = ByteOrder,
            Scale = Scale == 0 ? 1.0 : Scale,
            Offset = Offset,
            Unit = Unit?.Trim() ?? string.Empty,
            Access = Access,
            AlarmLow = AlarmLow,
            AlarmHigh = AlarmHigh,
            Description = Description?.Trim() ?? string.Empty,
            BitLabels = ParseBitLabels(BitLabelsText)
        };
    }

    public static ProfileBuilderRegisterItem FromDefinition(RegisterDefinition d)
    {
        string bits = d.BitLabels is { Count: > 0 }
            ? string.Join(", ", d.BitLabels.Select(kv => $"{kv.Key}={kv.Value}"))
            : string.Empty;

        return new ProfileBuilderRegisterItem
        {
            Id = d.Id,
            Name = d.Name,
            Area = d.Area,
            FunctionCode = d.FunctionCode,
            WriteFunctionCode = d.WriteFunctionCode,
            Address = d.Address,
            Length = d.Length,
            DataType = d.DataType,
            ByteOrder = d.ByteOrder,
            Scale = d.Scale,
            Offset = d.Offset,
            Unit = d.Unit,
            Access = d.Access,
            AlarmLow = d.AlarmLow,
            AlarmHigh = d.AlarmHigh,
            BitLabelsText = bits,
            Description = d.Description
        };
    }

    public static Dictionary<string, string>? ParseBitLabels(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return null;

        var dict = new Dictionary<string, string>();
        foreach (string part in text.Split([',', ';', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            int eq = part.IndexOf('=');
            if (eq < 0) eq = part.IndexOf(':');
            if (eq > 0 && eq < part.Length - 1)
            {
                string key = part[..eq].Trim();
                string val = part[(eq + 1)..].Trim();
                if (!string.IsNullOrEmpty(key) && !string.IsNullOrEmpty(val))
                    dict[key] = val;
            }
        }
        return dict.Count > 0 ? dict : null;
    }
}

/// <summary>
/// Main MVVM coordinator for connection, simulator, polling, inspector, sniffer, discovery, logging, and alarms.
/// </summary>
public sealed partial class MainViewModel : ObservableObject, IAsyncDisposable, IDisposable
{
    private int _disposed;
    private volatile bool _isDisposing;
    private bool _suppressCatalogSelectionLoad;
    private bool _isLoadingSettings;
    private string? _activeProfileFilePath;
    public static string AppRootDirectory { get; } = ResolveAppRootDirectory();
    private static readonly string UserSettingsFilePath = Path.Combine(AppRootDirectory, "user_settings.json");
    private static readonly JsonSerializerOptions SettingsJsonOptions = new() { WriteIndented = true };
    private readonly IDeviceProfileRepository _profileRepository;

    private static string ResolveAppRootDirectory()
    {
        try
        {
            string? processPath = Environment.ProcessPath;
            if (!string.IsNullOrWhiteSpace(processPath))
            {
                string exeName = Path.GetFileNameWithoutExtension(processPath);
                if (!exeName.Equals("dotnet", StringComparison.OrdinalIgnoreCase) &&
                    !exeName.Equals("testhost", StringComparison.OrdinalIgnoreCase))
                {
                    string? dir = Path.GetDirectoryName(processPath);
                    if (!string.IsNullOrWhiteSpace(dir))
                        return dir;
                }
            }
        }
        catch
        {
        }
        return AppContext.BaseDirectory;
    }

    private static void EnsureEmbeddedProfilesExtracted()
    {
        try
        {
            string profilesDir = Path.Combine(AppRootDirectory, "profiles");
            Directory.CreateDirectory(profilesDir);

            Assembly asm = typeof(MainViewModel).Assembly;
            const string prefix = "EmbeddedProfile.";
            foreach (string resName in asm.GetManifestResourceNames())
            {
                if (!resName.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                    continue;

                string fileName = resName[prefix.Length..];
                if (fileName.Equals("schema.json", StringComparison.OrdinalIgnoreCase))
                    continue;

                string targetPath = Path.Combine(profilesDir, fileName);
                using Stream? stream = asm.GetManifestResourceStream(resName);
                if (stream is null)
                    continue;

                if (File.Exists(targetPath))
                {
                    try
                    {
                        string existingText = File.ReadAllText(targetPath, Encoding.UTF8);
                        if (existingText.Contains("\"hmiMonitouchAddress\"", StringComparison.Ordinal))
                            continue;
                    }
                    catch
                    {
                    }
                }

                using FileStream fs = File.Create(targetPath);
                stream.CopyTo(fs);
            }
        }
        catch
        {
        }
    }
    private readonly TabularProfileImporter _importer;
    private readonly DataLoggerService _dataLogger;
    private readonly AlarmManager _alarmManager;
    private readonly DeviceIdReader _deviceIdReader;
    private readonly SunSpecScanner _sunSpecScanner;
    private readonly AddressScanner _addressScanner;
    private readonly ConnectionAutoDiscoverer _connectionDiscoverer;
    private readonly BuiltInModbusSlave _simulator;
    private readonly Rs232TerminalService _rs232Service = new();

    private IModbusTransport? _transport;
    private CancellationTokenSource? _pollCts;
    private CancellationTokenSource? _scanCts;
    private CancellationTokenSource? _discoveryCts;
    private CancellationTokenSource? _backupCts;
    private CancellationTokenSource? _rs232AutoBaudCts;
    private CancellationTokenSource? _rs232AutoSendCts;
    private double? _rs232MinNumeric;
    private double? _rs232MaxNumeric;
    private long _liveValueChangeSequence;
    private bool _suppressBackupSelectionLoad;
    private DeviceProfile? _activeProfile;
    private string? _matchedProfilePath;
    private readonly List<RawFrameRecord> _allSnifferFrames = new();

    private static readonly JsonSerializerOptions BackupJsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter() }
    };

    public MainViewModel(
        IDeviceProfileRepository profileRepository,
        TabularProfileImporter importer,
        DataLoggerService dataLogger,
        AlarmManager alarmManager,
        DeviceIdReader deviceIdReader,
        SunSpecScanner sunSpecScanner,
        AddressScanner addressScanner,
        ConnectionAutoDiscoverer connectionDiscoverer,
        BuiltInModbusSlave simulator)
    {
        _profileRepository = profileRepository;
        _importer = importer;
        _dataLogger = dataLogger;
        _alarmManager = alarmManager;
        _deviceIdReader = deviceIdReader;
        _sunSpecScanner = sunSpecScanner;
        _addressScanner = addressScanner;
        _connectionDiscoverer = connectionDiscoverer;
        _simulator = simulator;

        _simulator.StatusChanged += (_, msg) => AddSystemLog(msg);
        _rs232Service.StatusMessageRaised += (_, msg) => AddSystemLog(msg);
        _rs232Service.FrameCaptured += OnRs232FrameCaptured;
        _rs232Service.PinStatesUpdated += (_, pins) =>
        {
            RunOnUi(() =>
            {
                Rs232CtsHolding = pins.Cts;
                Rs232DsrHolding = pins.Dsr;
                Rs232CdHolding = pins.Cd;
            });
        };
        _rs232Service.ConnectionStateChanged += (_, open) =>
        {
            RunOnUi(() =>
            {
                IsRs232Open = open;
                Rs232StatusText = open
                    ? (IsEnglish ? $"RS-232 Open ({Rs232ComPort})" : $"RS-232 Açık ({Rs232ComPort})")
                    : (IsEnglish ? "RS-232 Closed" : "RS-232 Kapalı");
            });
        };

        (string startIp, string endIp) = ConnectionAutoDiscoverer.SuggestLocalSubnetRange();
        _discoveryStartIp = startIp;
        _discoveryEndIp = endIp;

        EnsureEmbeddedProfilesExtracted();
        RefreshComPorts();
        RefreshProfileCatalog();
        RefreshSavedBackups();
        LoadSampleProfileSilently();
        NewBuilderProfile();
        LoadUserSettings();
        PropertyChanged += OnSelfPropertyChangedForPersistence;
    }

    public event Action<string, string, DateTime, double>? TrendPointAdded;
    public event Action? TrendCleared;

    // --- Connection & Simulator Properties ---
    public IReadOnlyList<ModbusTransportKind> TransportKinds { get; } = Enum.GetValues<ModbusTransportKind>();
    public IReadOnlyList<int> BaudRates { get; } = [1200, 2400, 4800, 9600, 19200, 38400, 57600, 115200];
    public IReadOnlyList<int> DataBitsOptions { get; } = [7, 8];
    public IReadOnlyList<ModbusParity> ParityOptions { get; } = Enum.GetValues<ModbusParity>();
    public IReadOnlyList<ModbusStopBits> StopBitsOptions { get; } = Enum.GetValues<ModbusStopBits>();

    public ObservableCollection<string> AvailableComPorts { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedConnectionSummaryText))]
    private ModbusTransportKind _selectedTransport = ModbusTransportKind.Tcp;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedConnectionSummaryText))]
    private string _host = "127.0.0.1";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedConnectionSummaryText))]
    private int _port = 5502;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedConnectionSummaryText))]
    private string _selectedComPort = "COM1";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedConnectionSummaryText))]
    private int _baudRate = 9600;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedConnectionSummaryText))]
    private int _dataBits = 8;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedConnectionSummaryText))]
    private ModbusParity _selectedParity = ModbusParity.None;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedConnectionSummaryText))]
    private ModbusStopBits _selectedStopBits = ModbusStopBits.One;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedConnectionSummaryText))]
    private byte _unitId = 1;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedConnectionSummaryText))]
    private int _timeoutMs = 1000;

    [ObservableProperty] private int _retryCount = 2;
    [ObservableProperty] private bool _autoReconnect = true;
    [ObservableProperty] private bool _isConnected;
    [ObservableProperty] private string _connectionStatusText = "Bağlı Değil";

    public string SelectedConnectionSummaryText
    {
        get
        {
            if (SelectedTransport is ModbusTransportKind.Rtu or ModbusTransportKind.Ascii)
            {
                string stopStr = SelectedStopBits switch
                {
                    ModbusStopBits.Two => "2",
                    ModbusStopBits.OnePointFive => "1.5",
                    _ => "1"
                };
                string parityChar = SelectedParity switch
                {
                    ModbusParity.Even => "E",
                    ModbusParity.Odd => "O",
                    ModbusParity.Mark => "M",
                    ModbusParity.Space => "S",
                    _ => "N"
                };
                return $"{SelectedComPort}, {SelectedTransport}, {BaudRate}, {DataBits}, {stopStr}, {parityChar}";
            }

            return $"{Host}:{Port}, {SelectedTransport}";
        }
    }

    [ObservableProperty] private int _simulatorPort = 5502;
    [ObservableProperty] private bool _isSimulatorRunning;
    [ObservableProperty] private bool _simulateAlarmSpike;

    // --- FC 43/14 Auto-Match Banner ---
    [ObservableProperty] private bool _isProfileMatchBannerVisible;
    [ObservableProperty] private string _profileMatchBannerText = string.Empty;

    // --- Addressing & Profile Polling ---
    [ObservableProperty] private bool _isOneBasedAddressing;
    [ObservableProperty] private string _activeProfileName = "Profil Yüklenmedi";
    [ObservableProperty] private string _activeProfileVendor = string.Empty;
    [ObservableProperty] private string _activeProfileDescription = "Yukarıdaki listeden hazır bir cihaz profili seçin veya dosyadan açın.";
    [ObservableProperty] private ProfileCatalogEntry? _selectedCatalogProfile;
    [ObservableProperty] private int _pollIntervalMs = 1000;
    [ObservableProperty] private ushort _maxRegisterGap = 10;
    [ObservableProperty] private bool _isPolling;
    [ObservableProperty] private bool _pollOnlyFilteredRegisters = true;
    [ObservableProperty] private bool _moveChangedToTop;
    [ObservableProperty] private string _registerSearchText = string.Empty;
    [ObservableProperty] private string _selectedRegisterAccessFilter = "Tümü";
    [ObservableProperty] private int _totalRegisterCount;
    [ObservableProperty] private int _filteredRegisterCount;
    [ObservableProperty] private RegisterRowViewModel? _selectedRegisterRow;

    [ObservableProperty] private string _currentLanguage = "tr";
    public bool IsEnglish => string.Equals(CurrentLanguage, "en", StringComparison.OrdinalIgnoreCase);

    public ObservableCollection<string> RegisterAccessFilterOptions { get; } = new() { "Tümü", "Yazılabilir (R/W)", "Salt Okunur (RO)" };
    public ObservableCollection<ProfileCatalogEntry> AvailableProfiles { get; } = new();
    public ObservableCollection<RegisterRowViewModel> RegisterRows { get; } = new();
    public ObservableCollection<RegisterRowViewModel> FilteredRegisterRows { get; } = new();

    // --- Manual Single Read / Write ---
    public IReadOnlyList<ModbusFunctionCode> ManualFunctionCodes { get; } =
    [
        ModbusFunctionCode.ReadCoils,
        ModbusFunctionCode.ReadDiscreteInputs,
        ModbusFunctionCode.ReadHoldingRegisters,
        ModbusFunctionCode.ReadInputRegisters,
        ModbusFunctionCode.WriteSingleCoil,
        ModbusFunctionCode.WriteSingleRegister,
        ModbusFunctionCode.WriteMultipleCoils,
        ModbusFunctionCode.WriteMultipleRegisters
    ];

    [ObservableProperty] private ModbusFunctionCode _selectedManualFunction = ModbusFunctionCode.ReadHoldingRegisters;
    [ObservableProperty] private int _manualAddress;
    [ObservableProperty] private ushort _manualCount = 2;
    [ObservableProperty] private string _manualWriteValue = "100";
    [ObservableProperty] private string _manualResultText = "Hazır.";

    // --- Live Multi-Type Inspector ---
    public IReadOnlyList<ModbusArea> InspectorAreas { get; } = [ModbusArea.HoldingRegister, ModbusArea.InputRegister];
    [ObservableProperty] private ModbusArea _inspectorArea = ModbusArea.HoldingRegister;
    [ObservableProperty] private int _inspectorAddress;
    [ObservableProperty] private InspectorSnapshot _inspector = new();

    // --- Hex Sniffer ---
    public ObservableCollection<string> SnifferFilterOptions { get; } = new() { "Tümü", "TX", "RX" };
    [ObservableProperty] private string _snifferDirectionFilter = "Tümü";
    [ObservableProperty] private string _snifferSearchText = string.Empty;
    [ObservableProperty] private bool _isSnifferPaused;
    public ObservableCollection<RawFrameRecord> FilteredSnifferFrames { get; } = new();

    // --- Discovery (FC 43/14, SunSpec, Auto-Scan) ---
    public ObservableCollection<KeyValuePair<string, string>> DeviceIdRows { get; } = new();
    [ObservableProperty] private string _deviceIdStatusText = "FC 43/14 kimliğini veya cihaz imza kaydını okumak için butona tıklayın.";
    [ObservableProperty] private string _sunSpecBaseAddressText = "40000";
    [ObservableProperty] private string _sunSpecSummaryText = "Henüz taranmadı.";
    public ObservableCollection<SunSpecModelBlock> SunSpecModels { get; } = new();
    [ObservableProperty] private SunSpecModelBlock? _selectedSunSpecModel;

    public IReadOnlyList<ModbusArea> ScanAreas { get; } = Enum.GetValues<ModbusArea>();
    public ObservableCollection<string> AutoScanAreaScopeOptions { get; } = new()
    {
        "Tüm Bölgeler (Holding + Input + Coil + Discrete)",
        "HoldingRegister (FC 03 — 4xxxx)",
        "InputRegister (FC 04 — 3xxxx)",
        "Coil (FC 01 — 0xxxx)",
        "DiscreteInput (FC 02 — 1xxxx)"
    };

    [ObservableProperty] private int _selectedAutoScanScopeIndex;
    [ObservableProperty] private ModbusArea _scanArea = ModbusArea.HoldingRegister;
    [ObservableProperty] private int _scanStartAddress;
    [ObservableProperty] private int _scanEndAddress = 100;
    [ObservableProperty] private bool _scanOnlyActiveAddresses = true;
    [ObservableProperty] private string _autoScanProfileName = "Keşfedilen Cihaz Profili";
    [ObservableProperty] private bool _isScanning;
    [ObservableProperty] private double _scanProgressPercent;
    [ObservableProperty] private string _scanProgressText = "Tarama bekleniyor.";
    private readonly List<AddressScanEntry> _allAutoScanEntries = new();
    public ObservableCollection<AddressScanEntry> AutoScanEntries { get; } = new();

    partial void OnScanOnlyActiveAddressesChanged(bool value) => RebuildAutoScanDisplayList();

    private void RebuildAutoScanDisplayList()
    {
        AutoScanEntries.Clear();
        foreach (AddressScanEntry entry in _allAutoScanEntries)
        {
            if (ScanOnlyActiveAddresses && entry.Status != AddressScanStatus.Active)
                continue;
            AutoScanEntries.Add(entry);
        }
    }

    [ObservableProperty] private int _selectedTabIndex;

    // --- Auto Device Discovery (Unknown Communication Parameters) ---
    public ObservableCollection<string> DiscoveryModes { get; } = new() { "Seri Port (RTU / ASCII)", "Ağ / TCP (IP Aralığı & Port)" };
    public IReadOnlyList<ModbusTransportKind> SerialDiscoveryTransports { get; } = [ModbusTransportKind.Rtu, ModbusTransportKind.Ascii];
    public IReadOnlyList<ModbusTransportKind> TcpDiscoveryTransports { get; } = [ModbusTransportKind.Tcp, ModbusTransportKind.RtuOverTcp];
    public ObservableCollection<string> DiscoveryBaudPresets { get; } = new() { "Hızlı (9600, 19200, 38400, 115200)", "Tümü (1200..115200)" };
    public ObservableCollection<string> DiscoveryFramingPresets { get; } = new() { "Standart (8N1, 8E1, 8O1)", "Geniş (8N1, 8E1, 8O1, 8N2)" };
    public ObservableCollection<string> DiscoveryComPortOptions { get; } = new() { "Tüm COM Portları" };
    public ObservableCollection<DiscoveredDeviceEntry> DiscoveredDevices { get; } = new();

    [ObservableProperty] private string _selectedDiscoveryMode = "Seri Port (RTU / ASCII)";
    [ObservableProperty] private string _selectedDiscoveryComPort = "Tüm COM Portları";
    [ObservableProperty] private string _selectedDiscoveryBaudPreset = "Hızlı (9600, 19200, 38400, 115200)";
    [ObservableProperty] private string _selectedDiscoveryFramingPreset = "Standart (8N1, 8E1, 8O1)";
    [ObservableProperty] private ModbusTransportKind _discoverySerialTransport = ModbusTransportKind.Rtu;
    [ObservableProperty] private ModbusTransportKind _discoveryTcpTransport = ModbusTransportKind.Tcp;

    // Individual Serial Discovery Checkboxes
    [ObservableProperty] private bool _scanBaud1200;
    [ObservableProperty] private bool _scanBaud2400;
    [ObservableProperty] private bool _scanBaud4800;
    [ObservableProperty] private bool _scanBaud9600 = true;
    [ObservableProperty] private bool _scanBaud19200 = true;
    [ObservableProperty] private bool _scanBaud38400 = true;
    [ObservableProperty] private bool _scanBaud57600;
    [ObservableProperty] private bool _scanBaud115200 = true;

    [ObservableProperty] private bool _scanDataBits8 = true;
    [ObservableProperty] private bool _scanDataBits7;

    [ObservableProperty] private bool _scanParityNone = true;
    [ObservableProperty] private bool _scanParityEven = true;
    [ObservableProperty] private bool _scanParityOdd;

    [ObservableProperty] private bool _scanStopBits1 = true;
    [ObservableProperty] private bool _scanStopBits2;

    [ObservableProperty] private string _discoveryStartIp = "192.168.1.1";
    [ObservableProperty] private string _discoveryEndIp = "192.168.1.254";
    [ObservableProperty] private string _discoveryPortsText = "502, 5502, 5020";
    [ObservableProperty] private byte _discoveryStartUnitId = 1;
    [ObservableProperty] private byte _discoveryEndUnitId = 10;
    [ObservableProperty] private ushort _discoveryProbeAddress;
    [ObservableProperty] private int _discoveryTimeoutMs = 250;
    [ObservableProperty] private bool _discoveryStopOnFirst;
    [ObservableProperty] private bool _isDiscoveringDevices;
    [ObservableProperty] private double _discoveryProgressPercent;
    [ObservableProperty] private string _discoveryProgressText = "Bilinmeyen cihazı bulmak için taramayı başlatın.";

    // --- Logging & Alarms ---
    [ObservableProperty] private string _csvLogPath = Path.Combine(AppRootDirectory, "logs", "modbus_log.csv");
    [ObservableProperty] private string _sqliteLogPath = Path.Combine(AppRootDirectory, "logs", "modbus_log.db");
    [ObservableProperty] private bool _enableCsvLog = true;
    [ObservableProperty] private bool _enableSqliteLog = true;
    [ObservableProperty] private bool _isLogging;
    [ObservableProperty] private int _activeAlarmCount;

    public ObservableCollection<AlarmEvent> AlarmHistory { get; } = new();
    public ObservableCollection<string> SystemLogs { get; } = new();

    // ==================== WORKSPACE MODE (RS-485 / MODBUS vs RS-232 / SERIAL TEST) ====================
    [ObservableProperty] private bool _isRs232Workspace;
    [ObservableProperty] private int _selectedRs232TabIndex;

    [RelayCommand]
    private void SelectModbusWorkspace() => IsRs232Workspace = false;

    [RelayCommand]
    private void SelectRs232Workspace() => IsRs232Workspace = true;

    // ==================== RS-232 CONNECTION, PIN CONTROL, TERMINAL & AUTO-BAUD ====================
    public IReadOnlyList<Rs232HandshakeKind> Rs232HandshakeOptions { get; } = Enum.GetValues<Rs232HandshakeKind>();
    public IReadOnlyList<Rs232LineEndingKind> Rs232LineEndingOptions { get; } = Enum.GetValues<Rs232LineEndingKind>();
    public IReadOnlyList<Rs232ChecksumKind> Rs232ChecksumOptions { get; } = Enum.GetValues<Rs232ChecksumKind>();
    public ObservableCollection<string> Rs232AutoBaudModes { get; } = new()
    {
        "Hepsi (Önce Pasif Dinleme, Yanıt Yoksa Aktif Sorgu)",
        "Pasif Dinleme (Sürekli Veri Basan Terazi / Barkod / Sensör)",
        "Aktif Komut Göndererek Arama (Sorgu-Yanıt Cihazları)"
    };
    public ObservableCollection<Rs232TerminalFrame> Rs232Frames { get; } = new();
    public ObservableCollection<Rs232AutoBaudCandidate> Rs232DiscoveredCandidates { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedRs232SummaryText))]
    private string _rs232ComPort = "COM1";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedRs232SummaryText))]
    private int _rs232BaudRate = 9600;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedRs232SummaryText))]
    private int _rs232DataBits = 8;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedRs232SummaryText))]
    private ModbusParity _rs232Parity = ModbusParity.None;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedRs232SummaryText))]
    private ModbusStopBits _rs232StopBits = ModbusStopBits.One;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedRs232SummaryText))]
    private Rs232HandshakeKind _rs232Handshake = Rs232HandshakeKind.None;

    [ObservableProperty] private bool _rs232DtrEnable = true;
    [ObservableProperty] private bool _rs232RtsEnable = true;
    [ObservableProperty] private Rs232LineEndingKind _rs232LineEnding = Rs232LineEndingKind.CrLf;
    [ObservableProperty] private Rs232ChecksumKind _rs232Checksum = Rs232ChecksumKind.None;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsRs232MonitoringActive))]
    private bool _isRs232Open;

    [ObservableProperty] private string _rs232StatusText = "RS-232 Kapalı";

    // Live Hardware Input Pin States
    [ObservableProperty] private bool _rs232CtsHolding;
    [ObservableProperty] private bool _rs232DsrHolding;
    [ObservableProperty] private bool _rs232CdHolding;

    // Loopback Test
    [ObservableProperty] private string _rs232LoopbackResultText = "DB9 Pin 2 (RXD) ile Pin 3 (TXD) uçlarını kısa devre edip testi başlatın.";

    // Terminal & Telemetry Extraction
    [ObservableProperty] private string _rs232SendText = "READ?";
    [ObservableProperty] private bool _rs232SendAsHex;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsRs232MonitoringActive))]
    private bool _rs232TerminalPaused;

    public bool IsRs232MonitoringActive => IsRs232Open && !Rs232TerminalPaused;

    [ObservableProperty] private bool _rs232AutoSendEnabled;
    [ObservableProperty] private int _rs232AutoSendIntervalMs = 1000;
    [ObservableProperty] private bool _rs232PlotToTrend = true;
    [ObservableProperty] private string _rs232LastAsciiLine = "-";
    [ObservableProperty] private string _rs232LastNumericDisplay = "-";
    [ObservableProperty] private int _rs232RxCount;
    [ObservableProperty] private int _rs232TxCount;
    [ObservableProperty] private string _rs232MinMaxDisplay = "Min: -   |   Max: -";

    // RS-232 Auto-Baud Discovery
    [ObservableProperty] private string _selectedRs232AutoBaudMode = "Hepsi (Önce Pasif Dinleme, Yanıt Yoksa Aktif Sorgu)";
    [ObservableProperty] private string _rs232ProbeCommandText = "READ?";
    [ObservableProperty] private bool _rs232ProbeIsHex;
    [ObservableProperty] private int _rs232ListenWindowMs = 350;
    [ObservableProperty] private bool _rs232StopOnFirstMatch;
    [ObservableProperty] private bool _isDiscoveringRs232Baud;
    [ObservableProperty] private double _rs232AutoBaudProgressPercent;
    [ObservableProperty] private string _rs232AutoBaudProgressText = "RS-232 cihazın Baud hızını ve çerçeve yapısını bulmak için taramayı başlatın.";

    [ObservableProperty] private bool _rs232ScanBaud1200;
    [ObservableProperty] private bool _rs232ScanBaud2400;
    [ObservableProperty] private bool _rs232ScanBaud4800;
    [ObservableProperty] private bool _rs232ScanBaud9600 = true;
    [ObservableProperty] private bool _rs232ScanBaud19200 = true;
    [ObservableProperty] private bool _rs232ScanBaud38400 = true;
    [ObservableProperty] private bool _rs232ScanBaud57600;
    [ObservableProperty] private bool _rs232ScanBaud115200 = true;
    [ObservableProperty] private bool _rs232ScanDataBits8 = true;
    [ObservableProperty] private bool _rs232ScanDataBits7;
    [ObservableProperty] private bool _rs232ScanParityNone = true;
    [ObservableProperty] private bool _rs232ScanParityEven = true;
    [ObservableProperty] private bool _rs232ScanParityOdd;
    [ObservableProperty] private bool _rs232ScanStopBits1 = true;
    [ObservableProperty] private bool _rs232ScanStopBits2;

    // ==================== MANUAL PROFILE BUILDER / EDITOR PROPERTIES ====================
    public IReadOnlyList<ModbusDataType> BuilderDataTypes { get; } = Enum.GetValues<ModbusDataType>();
    public IReadOnlyList<ByteOrder> BuilderByteOrders { get; } = Enum.GetValues<ByteOrder>();
    public IReadOnlyList<RegisterAccess> BuilderAccessOptions { get; } = Enum.GetValues<RegisterAccess>();
    public ObservableCollection<ProfileBuilderRegisterItem> BuilderRegisters { get; } = new();

    [ObservableProperty] private string _builderProfileId = "custom-device-v1";
    [ObservableProperty] private string _builderDeviceName = "Yeni Modbus Cihazı";
    [ObservableProperty] private string _builderVendorName = "Üretici";
    [ObservableProperty] private string _builderProductCode = "MODEL-01";
    [ObservableProperty] private string _builderRevision = "1.0";
    [ObservableProperty] private ByteOrder _builderDefaultByteOrder = ByteOrder.ABCD;
    [ObservableProperty] private int _builderPollIntervalMs = 1000;
    [ObservableProperty] private int _builderTimeoutMs = 1000;
    [ObservableProperty] private int _builderRetryCount = 2;
    [ObservableProperty] private string _builderDescription = "RS-485 Bağlantı: A(+) ve B(-) klemensleri | Varsayılan Haberleşme: 9600, 8-N-1, Slave ID=1.";

    // Single Register Form in Profile Builder
    public ObservableCollection<string> BuilderQuickFormatOptions { get; } = new()
    {
        "Tam Sayı (±Int16, Scale = 1)",
        "1 Ondalık — 0.1 (Örn: 245 → 24.5 °C)",
        "2 Ondalık — 0.01 (Örn: 5000 → 50.00 Hz)",
        "3 Ondalık — 0.001 (Örn: 1250 → 1.250)",
        "Pozitif Tam Sayı (UInt16, 0..65535, Scale = 1)",
        "32-Bit Virgüllü Sayı (Float32 / REAL, 2 Reg)",
        "32-Bit Büyük Tam Sayı (Int32, 2 Reg)",
        "Dijital Bit — 0/1 (Coil / Discrete Bool)",
        "Özel (Gelişmiş Ayarlardan)"
    };

    private bool _suppressQuickFormatSync;

    [ObservableProperty] private string _builderPdfPasteText = string.Empty;
    [ObservableProperty] private int _builderQuickFormatIndex = 1;
    [ObservableProperty] private string _builderRegId = string.Empty;
    [ObservableProperty] private string _builderRegName = string.Empty;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BuilderAddressPreviewText))]
    private ModbusArea _builderRegArea = ModbusArea.HoldingRegister;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BuilderAddressPreviewText))]
    private string _builderRegAddressText = "0";
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BuilderAddressPreviewText))]
    private bool _builderRegInputIsOneBased;
    [ObservableProperty] private ModbusDataType _builderRegDataType = ModbusDataType.Int16;
    [ObservableProperty] private ushort _builderRegLength = 1;
    [ObservableProperty] private ByteOrder _builderRegByteOrder = ByteOrder.ABCD;
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(BuilderAddressPreviewText))]
    private RegisterAccess _builderRegAccess = RegisterAccess.ReadWrite;
    [ObservableProperty] private string _builderRegScaleText = "0.1";
    [ObservableProperty] private string _builderRegOffsetText = "0";
    [ObservableProperty] private string _builderRegUnit = "°C";
    [ObservableProperty] private string _builderRegAlarmLowText = string.Empty;
    [ObservableProperty] private string _builderRegAlarmHighText = string.Empty;
    [ObservableProperty] private string _builderRegBitLabelsText = string.Empty;
    [ObservableProperty] private string _builderRegDescription = string.Empty;
    [ObservableProperty] private ProfileBuilderRegisterItem? _selectedBuilderRegister;
    [ObservableProperty] private string _builderStatusText = "PDF'den satır yapıştırıp '🪄 Parse Et' diyebilir veya Hızlı Giriş kutularından ekleyebilirsiniz.";

    public string BuilderAddressPreviewText
    {
        get
        {
            if (!TryParseBuilderAddress(BuilderRegAddressText, BuilderRegInputIsOneBased, BuilderRegArea, out ushort zeroAddr))
                return IsEnglish ? "Invalid address" : "Geçersiz adres";

            string areaShort = BuilderRegArea switch
            {
                ModbusArea.HoldingRegister => "Holding (FC03)",
                ModbusArea.InputRegister => "Input (FC04)",
                ModbusArea.Coil => "Coil (FC01/05)",
                ModbusArea.DiscreteInput => "Discrete (FC02)",
                _ => "Holding (FC03)"
            };
            string accessShort = BuilderRegAccess switch
            {
                RegisterAccess.ReadWrite => "R/W",
                RegisterAccess.WriteOnly => "WO",
                _ => "RO"
            };
            return $"{areaShort} • {accessShort} • 0-Adr: {zeroAddr} (0x{zeroAddr:X4})";
        }
    }

    partial void OnBuilderQuickFormatIndexChanged(int value)
    {
        if (_suppressQuickFormatSync)
            return;

        _suppressQuickFormatSync = true;
        try
        {
            switch (value)
            {
                case 0: // Tam Sayı (±Int16, Scale = 1)
                    BuilderRegDataType = ModbusDataType.Int16;
                    BuilderRegLength = 1;
                    BuilderRegScaleText = "1";
                    break;
                case 1: // 1 Ondalık — 0.1
                    BuilderRegDataType = ModbusDataType.Int16;
                    BuilderRegLength = 1;
                    BuilderRegScaleText = "0.1";
                    break;
                case 2: // 2 Ondalık — 0.01
                    BuilderRegDataType = ModbusDataType.UInt16;
                    BuilderRegLength = 1;
                    BuilderRegScaleText = "0.01";
                    break;
                case 3: // 3 Ondalık — 0.001
                    BuilderRegDataType = ModbusDataType.Int16;
                    BuilderRegLength = 1;
                    BuilderRegScaleText = "0.001";
                    break;
                case 4: // Pozitif Tam Sayı (UInt16, Scale = 1)
                    BuilderRegDataType = ModbusDataType.UInt16;
                    BuilderRegLength = 1;
                    BuilderRegScaleText = "1";
                    break;
                case 5: // 32-Bit Virgüllü Sayı (Float32, 2 Reg)
                    BuilderRegDataType = ModbusDataType.Float32;
                    BuilderRegLength = 2;
                    BuilderRegScaleText = "1";
                    break;
                case 6: // 32-Bit Büyük Tam Sayı (Int32, 2 Reg)
                    BuilderRegDataType = ModbusDataType.Int32;
                    BuilderRegLength = 2;
                    BuilderRegScaleText = "1";
                    break;
                case 7: // Dijital Bit — 0/1 (Bool)
                    BuilderRegDataType = ModbusDataType.Bool;
                    BuilderRegLength = 1;
                    BuilderRegScaleText = "1";
                    BuilderRegUnit = string.Empty;
                    break;
            }
        }
        finally
        {
            _suppressQuickFormatSync = false;
        }
    }

    partial void OnBuilderRegAddressTextChanged(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;

        string t = value.Trim();

        // Auto-detect Area & Access when user types 40001, 40001(0000), 31001, 10001, 00001
        Match parenMatch = Regex.Match(t, @"^(?<mod>[0134]\d{4,5})\s*\(\s*(?:0x)?(?<hex>[0-9A-Fa-f]{1,4})h?\s*\)$");
        string modCandidate = parenMatch.Success ? parenMatch.Groups["mod"].Value : t;

        if (modCandidate.Length == 5 && modCandidate.All(char.IsDigit))
        {
            char prefix = modCandidate[0];
            if (prefix == '4')
            {
                BuilderRegArea = ModbusArea.HoldingRegister;
                BuilderRegAccess = RegisterAccess.ReadWrite;
            }
            else if (prefix == '3')
            {
                BuilderRegArea = ModbusArea.InputRegister;
                BuilderRegAccess = RegisterAccess.ReadOnly;
            }
            else if (prefix == '1')
            {
                BuilderRegArea = ModbusArea.DiscreteInput;
                BuilderRegAccess = RegisterAccess.ReadOnly;
                BuilderQuickFormatIndex = 7; // Bool
            }
            else if (prefix == '0' && modCandidate != "00000")
            {
                BuilderRegArea = ModbusArea.Coil;
                BuilderRegAccess = RegisterAccess.ReadWrite;
                BuilderQuickFormatIndex = 7; // Bool
            }
        }

        OnPropertyChanged(nameof(BuilderAddressPreviewText));
    }

    partial void OnBuilderRegDataTypeChanged(ModbusDataType value)
    {
        BuilderRegLength = value switch
        {
            ModbusDataType.Int32 or ModbusDataType.UInt32 or ModbusDataType.Float32 => 2,
            ModbusDataType.Float64 => 4,
            _ => 1
        };
        SyncQuickFormatFromAdvanced();
    }

    partial void OnBuilderRegScaleTextChanged(string value) => SyncQuickFormatFromAdvanced();

    private void SyncQuickFormatFromAdvanced()
    {
        if (_suppressQuickFormatSync)
            return;

        _suppressQuickFormatSync = true;
        try
        {
            string s = BuilderRegScaleText?.Trim().Replace(',', '.') ?? "1";
            if (BuilderRegDataType == ModbusDataType.Bool)
                BuilderQuickFormatIndex = 7;
            else if (BuilderRegDataType == ModbusDataType.Float32)
                BuilderQuickFormatIndex = 5;
            else if (BuilderRegDataType is ModbusDataType.Int32 or ModbusDataType.UInt32)
                BuilderQuickFormatIndex = 6;
            else if (BuilderRegDataType == ModbusDataType.Int16 && s == "1")
                BuilderQuickFormatIndex = 0;
            else if (s is "0.1" or ".1")
                BuilderQuickFormatIndex = 1;
            else if (s is "0.01" or ".01")
                BuilderQuickFormatIndex = 2;
            else if (s is "0.001" or ".001")
                BuilderQuickFormatIndex = 3;
            else if (BuilderRegDataType == ModbusDataType.UInt16 && s == "1")
                BuilderQuickFormatIndex = 4;
            else
                BuilderQuickFormatIndex = 8; // Özel
        }
        finally
        {
            _suppressQuickFormatSync = false;
        }
    }

    partial void OnSelectedBuilderRegisterChanged(ProfileBuilderRegisterItem? value)
    {
        if (value is null)
            return;

        BuilderRegId = value.Id;
        BuilderRegName = value.Name;
        BuilderRegArea = value.Area;
        BuilderRegInputIsOneBased = false;
        BuilderRegAddressText = value.Address.ToString(CultureInfo.InvariantCulture);
        BuilderRegDataType = value.DataType;
        BuilderRegLength = value.Length;
        BuilderRegByteOrder = value.ByteOrder;
        BuilderRegAccess = value.Access;
        BuilderRegScaleText = value.Scale.ToString(CultureInfo.InvariantCulture);
        BuilderRegOffsetText = value.Offset.ToString(CultureInfo.InvariantCulture);
        BuilderRegUnit = value.Unit;
        BuilderRegAlarmLowText = value.AlarmLow?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        BuilderRegAlarmHighText = value.AlarmHigh?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        BuilderRegBitLabelsText = value.BitLabelsText;
        BuilderRegDescription = value.Description;
        SyncQuickFormatFromAdvanced();
    }

    public string SelectedRs232SummaryText
    {
        get
        {
            string stopStr = Rs232StopBits switch
            {
                ModbusStopBits.Two => "2",
                ModbusStopBits.OnePointFive => "1.5",
                _ => "1"
            };
            string parityChar = Rs232Parity switch
            {
                ModbusParity.Even => "E",
                ModbusParity.Odd => "O",
                ModbusParity.Mark => "M",
                ModbusParity.Space => "S",
                _ => "N"
            };
            return $"{Rs232ComPort}, RS-232, {Rs232BaudRate}, {Rs232DataBits}, {stopStr}, {parityChar}";
        }
    }

    partial void OnRs232DtrEnableChanged(bool value) => _rs232Service.SetDtr(value);
    partial void OnRs232RtsEnableChanged(bool value) => _rs232Service.SetRts(value, Rs232Handshake);
    partial void OnRs232AutoSendEnabledChanged(bool value)
    {
        if (value)
            StartRs232AutoSendLoop();
        else
            StopRs232AutoSendLoop();
    }

    partial void OnIsOneBasedAddressingChanged(bool value)
    {
        foreach (var row in RegisterRows)
            row.IsOneBased = value;
    }

    partial void OnSelectedCatalogProfileChanged(ProfileCatalogEntry? value)
    {
        if (_suppressCatalogSelectionLoad || value is null)
            return;

        _ = LoadProfileFromPathAsync(value.FilePath);
    }

    partial void OnRegisterSearchTextChanged(string value) => RebuildRegisterFilter();
    partial void OnSelectedRegisterAccessFilterChanged(string value) => RebuildRegisterFilter();
    partial void OnMoveChangedToTopChanged(bool value) => SortFilteredRegisterRows();

    // ==================== BACKUP / RESTORE PROPERTIES ====================
    public ObservableCollection<BackupRowViewModel> BackupRows { get; } = new();
    public ObservableCollection<BackupCatalogEntry> SavedBackups { get; } = new();

    [ObservableProperty] private BackupCatalogEntry? _selectedSavedBackup;
    [ObservableProperty] private string _backupName = $"Cihaz_Yedek_{DateTime.Now:yyyyMMdd_HHmm}";
    [ObservableProperty] private string _backupNotes = string.Empty;
    [ObservableProperty] private string _backupSourceSummary = "Henüz veri yüklenmedi.";
    [ObservableProperty] private string _backupStatusText = "Cihaz Keşfi veya Canlı İzleme'den veri yükleyip yedek alabilir, ya da kayıtlı bir yedek dosyasını seçip cihaza geri yükleyebilirsiniz.";
    [ObservableProperty] private bool _isBackupRestoreBusy;
    [ObservableProperty] private double _backupProgressPercent;
    [ObservableProperty] private int _backupSelectedCount;
    [ObservableProperty] private int _backupWritableCount;
    private string _backupCurrentSourceKind = "LiveMonitor";
    private string _backupCurrentDeviceName = string.Empty;
    private string _backupCurrentProfileId = string.Empty;

    partial void OnSelectedSavedBackupChanged(BackupCatalogEntry? value)
    {
        if (_suppressBackupSelectionLoad || value is null)
            return;

        _ = LoadBackupFromPathAsync(value.FilePath);
    }

    [RelayCommand]
    private void ClearRegisterFilter()
    {
        RegisterSearchText = string.Empty;
        SelectedRegisterAccessFilter = RegisterAccessFilterOptions.FirstOrDefault() ?? (IsEnglish ? "All" : "Tümü");
    }

    public void SetLanguage(string lang)
    {
        CurrentLanguage = string.Equals(lang, "en", StringComparison.OrdinalIgnoreCase) ? "en" : "tr";
        bool isEn = IsEnglish;

        // Access Filter Options
        int accessIdx = Math.Max(0, RegisterAccessFilterOptions.IndexOf(SelectedRegisterAccessFilter));
        RegisterAccessFilterOptions.Clear();
        RegisterAccessFilterOptions.Add(isEn ? "All" : "Tümü");
        RegisterAccessFilterOptions.Add(isEn ? "Writable (R/W)" : "Yazılabilir (R/W)");
        RegisterAccessFilterOptions.Add(isEn ? "Read-Only (RO)" : "Salt Okunur (RO)");
        SelectedRegisterAccessFilter = RegisterAccessFilterOptions[Math.Min(accessIdx, RegisterAccessFilterOptions.Count - 1)];

        // Sniffer Filter Options
        int snifferIdx = Math.Max(0, SnifferFilterOptions.IndexOf(SnifferDirectionFilter));
        SnifferFilterOptions.Clear();
        SnifferFilterOptions.Add(isEn ? "All" : "Tümü");
        SnifferFilterOptions.Add("TX");
        SnifferFilterOptions.Add("RX");
        SnifferDirectionFilter = SnifferFilterOptions[Math.Min(snifferIdx, SnifferFilterOptions.Count - 1)];

        // Discovery Modes
        int modeIdx = SelectedDiscoveryMode.StartsWith("Ağ", StringComparison.OrdinalIgnoreCase) ||
                      SelectedDiscoveryMode.StartsWith("Network", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        DiscoveryModes.Clear();
        DiscoveryModes.Add(isEn ? "Serial Port (RTU / ASCII)" : "Seri Port (RTU / ASCII)");
        DiscoveryModes.Add(isEn ? "Network / TCP (IP Range & Port)" : "Ağ / TCP (IP Aralığı & Port)");
        SelectedDiscoveryMode = DiscoveryModes[modeIdx];

        // Discovery Baud Presets
        int baudIdx = SelectedDiscoveryBaudPreset.StartsWith("Tümü", StringComparison.OrdinalIgnoreCase) ||
                      SelectedDiscoveryBaudPreset.StartsWith("All", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        DiscoveryBaudPresets.Clear();
        DiscoveryBaudPresets.Add(isEn ? "Fast (9600, 19200, 38400, 115200)" : "Hızlı (9600, 19200, 38400, 115200)");
        DiscoveryBaudPresets.Add(isEn ? "All (1200..115200)" : "Tümü (1200..115200)");
        SelectedDiscoveryBaudPreset = DiscoveryBaudPresets[baudIdx];

        // Discovery Framing Presets
        int frameIdx = SelectedDiscoveryFramingPreset.StartsWith("Geniş", StringComparison.OrdinalIgnoreCase) ||
                       SelectedDiscoveryFramingPreset.StartsWith("Extended", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        DiscoveryFramingPresets.Clear();
        DiscoveryFramingPresets.Add(isEn ? "Standard (8N1, 8E1, 8O1)" : "Standart (8N1, 8E1, 8O1)");
        DiscoveryFramingPresets.Add(isEn ? "Extended (8N1, 8E1, 8O1, 8N2)" : "Geniş (8N1, 8E1, 8O1, 8N2)");
        SelectedDiscoveryFramingPreset = DiscoveryFramingPresets[frameIdx];

        // COM Port Options
        RefreshComPorts();

        // Status texts
        if (!IsConnected)
            ConnectionStatusText = isEn ? "Disconnected" : "Bağlı Değil";
        else
            ConnectionStatusText = isEn
                ? $"Connected ({SelectedTransport} - Unit {UnitId})"
                : $"Bağlı ({SelectedTransport} - Unit {UnitId})";

        if (ManualResultText is "Hazır." or "Ready.")
            ManualResultText = isEn ? "Ready." : "Hazır.";

        if (SunSpecSummaryText is "Henüz taranmadı." or "Not scanned yet.")
            SunSpecSummaryText = isEn ? "Not scanned yet." : "Henüz taranmadı.";

        if (ScanProgressText is "Tarama bekleniyor." or "Waiting for scan.")
            ScanProgressText = isEn ? "Waiting for scan." : "Tarama bekleniyor.";

        if (DiscoveryProgressText is "Bilinmeyen cihazı bulmak için taramayı başlatın." or "Start scanning to find unknown devices.")
            DiscoveryProgressText = isEn ? "Start scanning to find unknown devices." : "Bilinmeyen cihazı bulmak için taramayı başlatın.";

        // RS-232 Auto-Baud Modes
        int rs232ModeIdx = GetRs232AutoBaudModeIndex(SelectedRs232AutoBaudMode);
        Rs232AutoBaudModes.Clear();
        Rs232AutoBaudModes.Add(isEn
            ? "All (Try Passive Listening First, Then Active Query)"
            : "Hepsi (Önce Pasif Dinleme, Yanıt Yoksa Aktif Sorgu)");
        Rs232AutoBaudModes.Add(isEn
            ? "Passive Listening (Streaming Scale / Barcode / Sensor)"
            : "Pasif Dinleme (Sürekli Veri Basan Terazi / Barkod / Sensör)");
        Rs232AutoBaudModes.Add(isEn
            ? "Active Query Probe (Command-Response Devices)"
            : "Aktif Komut Göndererek Arama (Sorgu-Yanıt Cihazları)");
        SelectedRs232AutoBaudMode = Rs232AutoBaudModes[Math.Clamp(rs232ModeIdx, 0, Rs232AutoBaudModes.Count - 1)];

        // Profile Builder Quick Format Options
        int qfIdx = Math.Clamp(BuilderQuickFormatIndex, 0, 8);
        _suppressQuickFormatSync = true;
        try
        {
            BuilderQuickFormatOptions.Clear();
            if (isEn)
            {
                BuilderQuickFormatOptions.Add("Integer (±Int16, Scale = 1)");
                BuilderQuickFormatOptions.Add("1 Decimal — 0.1 (e.g. 245 -> 24.5 °C)");
                BuilderQuickFormatOptions.Add("2 Decimals — 0.01 (e.g. 5000 -> 50.00 Hz)");
                BuilderQuickFormatOptions.Add("3 Decimals — 0.001 (e.g. 1250 -> 1.250)");
                BuilderQuickFormatOptions.Add("Unsigned Integer (UInt16, 0..65535, Scale = 1)");
                BuilderQuickFormatOptions.Add("32-Bit Float (Float32 / REAL, 2 Regs)");
                BuilderQuickFormatOptions.Add("32-Bit Large Integer (Int32, 2 Regs)");
                BuilderQuickFormatOptions.Add("Digital Bit — 0/1 (Coil / Discrete Bool)");
                BuilderQuickFormatOptions.Add("Custom (From Advanced Settings)");
            }
            else
            {
                BuilderQuickFormatOptions.Add("Tam Sayı (±Int16, Scale = 1)");
                BuilderQuickFormatOptions.Add("1 Ondalık — 0.1 (Örn: 245 → 24.5 °C)");
                BuilderQuickFormatOptions.Add("2 Ondalık — 0.01 (Örn: 5000 → 50.00 Hz)");
                BuilderQuickFormatOptions.Add("3 Ondalık — 0.001 (Örn: 1250 → 1.250)");
                BuilderQuickFormatOptions.Add("Pozitif Tam Sayı (UInt16, 0..65535, Scale = 1)");
                BuilderQuickFormatOptions.Add("32-Bit Virgüllü Sayı (Float32 / REAL, 2 Reg)");
                BuilderQuickFormatOptions.Add("32-Bit Büyük Tam Sayı (Int32, 2 Reg)");
                BuilderQuickFormatOptions.Add("Dijital Bit — 0/1 (Coil / Discrete Bool)");
                BuilderQuickFormatOptions.Add("Özel (Gelişmiş Ayarlardan)");
            }
            BuilderQuickFormatIndex = qfIdx;
        }
        finally
        {
            _suppressQuickFormatSync = false;
        }
        OnPropertyChanged(nameof(BuilderAddressPreviewText));

        Rs232StatusText = IsRs232Open
            ? (isEn ? $"RS-232 Open ({Rs232ComPort})" : $"RS-232 Açık ({Rs232ComPort})")
            : (isEn ? "RS-232 Closed" : "RS-232 Kapalı");

        if (Rs232LoopbackResultText.StartsWith("DB9 Pin 2", StringComparison.OrdinalIgnoreCase) ||
            Rs232LoopbackResultText.StartsWith("Short DB9 Pin 2", StringComparison.OrdinalIgnoreCase))
        {
            Rs232LoopbackResultText = isEn
                ? "Short DB9 Pin 2 (RXD) and Pin 3 (TXD) together, then click Run Loopback Test."
                : "DB9 Pin 2 (RXD) ile Pin 3 (TXD) uçlarını kısa devre edip testi başlatın.";
        }

        if (Rs232AutoBaudProgressText.StartsWith("RS-232 cihazın", StringComparison.OrdinalIgnoreCase) ||
            Rs232AutoBaudProgressText.StartsWith("Start scan to find", StringComparison.OrdinalIgnoreCase))
        {
            Rs232AutoBaudProgressText = isEn
                ? "Start scan to find the RS-232 device's Baud rate and framing."
                : "RS-232 cihazın Baud hızını ve çerçeve yapısını bulmak için taramayı başlatın.";
        }
    }

    [RelayCommand]
    private void RefreshProfileCatalog()
    {
        var candidateDirs = new List<string>
        {
            Path.Combine(AppRootDirectory, "profiles"),
            Path.Combine(AppContext.BaseDirectory, "profiles"),
            Path.GetFullPath(Path.Combine(AppRootDirectory, "..", "..", "..", "..", "profiles"))
        };

        var entriesByProfileId = new Dictionary<string, ProfileCatalogEntry>(StringComparer.OrdinalIgnoreCase);

        foreach (string dir in candidateDirs.Where(Directory.Exists).Distinct(StringComparer.OrdinalIgnoreCase))
        {
            foreach (string file in Directory.EnumerateFiles(dir, "*.json"))
            {
                if (Path.GetFileName(file).Equals("schema.json", StringComparison.OrdinalIgnoreCase))
                    continue;

                try
                {
                    DeviceProfile p = _profileRepository.LoadAsync(file).GetAwaiter().GetResult();
                    if (string.IsNullOrWhiteSpace(p.ProfileId) || entriesByProfileId.ContainsKey(p.ProfileId))
                        continue;

                    try
                    {
                        string rawText = File.ReadAllText(file, Encoding.UTF8);
                        if (!rawText.Contains("\"hmiMonitouchAddress\"", StringComparison.Ordinal))
                            _profileRepository.SaveAsync(p, file).GetAwaiter().GetResult();
                    }
                    catch
                    {
                    }

                    string vendorPrefix = !string.IsNullOrWhiteSpace(p.DeviceInfo.VendorName)
                        ? $"{p.DeviceInfo.VendorName} — "
                        : string.Empty;
                    string display = $"{vendorPrefix}{p.DeviceInfo.Name} ({p.Registers.Count} Reg)";

                    string desc = !string.IsNullOrWhiteSpace(p.DeviceInfo.Description)
                        ? p.DeviceInfo.Description
                        : p.Notes;

                    entriesByProfileId[p.ProfileId] = new ProfileCatalogEntry(
                        file,
                        p.ProfileId,
                        display,
                        p.DeviceInfo.VendorName,
                        p.DeviceInfo.ProductCode,
                        p.Registers.Count,
                        desc);
                }
                catch
                {
                    // Skip invalid JSON files in profiles folder
                }
            }
        }

        _suppressCatalogSelectionLoad = true;
        try
        {
            AvailableProfiles.Clear();
            foreach (var entry in entriesByProfileId.Values.OrderBy(e => e.DisplayName, StringComparer.CurrentCultureIgnoreCase))
                AvailableProfiles.Add(entry);

            if (_activeProfile is not null)
                SelectedCatalogProfile = AvailableProfiles.FirstOrDefault(e => e.ProfileId.Equals(_activeProfile.ProfileId, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _suppressCatalogSelectionLoad = false;
        }
    }

    private void RebuildRegisterFilter()
    {
        string q = RegisterSearchText.Trim();
        bool onlyRw = SelectedRegisterAccessFilter.Contains("R/W", StringComparison.OrdinalIgnoreCase)
                      || SelectedRegisterAccessFilter.StartsWith("Yazılabilir", StringComparison.OrdinalIgnoreCase);
        bool onlyRo = SelectedRegisterAccessFilter.Contains("(RO)", StringComparison.OrdinalIgnoreCase)
                      || SelectedRegisterAccessFilter.StartsWith("Salt", StringComparison.OrdinalIgnoreCase);

        var matched = new List<RegisterRowViewModel>(RegisterRows.Count);
        foreach (RegisterRowViewModel row in RegisterRows)
        {
            if (onlyRw && !row.CanWrite)
                continue;
            if (onlyRo && row.CanWrite)
                continue;

            if (!string.IsNullOrEmpty(q))
            {
                bool match =
                    row.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    row.Id.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    row.ZeroBasedAddress.ToString(CultureInfo.InvariantCulture).Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    row.DisplayAddress.ToString(CultureInfo.InvariantCulture).Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    row.HexAddress.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    row.HmiMonitouchAddress.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    row.HmiSixDigitAddress.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    row.ModiconAddress.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    row.FunctionCodeSummary.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    row.Description.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    row.Unit.Contains(q, StringComparison.OrdinalIgnoreCase);

                if (!match)
                    continue;
            }

            matched.Add(row);
        }

        RegisterRowViewModel? prevSelected = SelectedRegisterRow;
        FilteredRegisterRows.Clear();
        foreach (RegisterRowViewModel row in OrderRegisterRows(matched))
            FilteredRegisterRows.Add(row);

        if (prevSelected is not null && FilteredRegisterRows.Contains(prevSelected))
            SelectedRegisterRow = prevSelected;

        TotalRegisterCount = RegisterRows.Count;
        FilteredRegisterCount = FilteredRegisterRows.Count;
    }

    public IReadOnlyList<RegisterRowViewModel> OrderRegisterRows(IEnumerable<RegisterRowViewModel> rows)
    {
        if (MoveChangedToTop)
        {
            // 1) Pinned ("Üst Sırada") always first (original order)
            // 2) Non-pinned rows whose value has changed, right below pinned rows (most recently changed first)
            // 3) Remaining rows in original profile order
            return rows
                .OrderBy(r => r.IsPinnedTop ? 0 : (r.LastChangeOrder > 0 ? 1 : 2))
                .ThenByDescending(r => r.IsPinnedTop ? 0L : r.LastChangeOrder)
                .ThenBy(r => r.OriginalOrder)
                .ToList();
        }

        // Pinned ("Üst Sırada") always first, followed by remaining rows in original order
        return rows
            .OrderBy(r => r.IsPinnedTop ? 0 : 1)
            .ThenBy(r => r.OriginalOrder)
            .ToList();
    }

    private void SortFilteredRegisterRows()
    {
        if (FilteredRegisterRows.Count <= 1)
            return;

        IReadOnlyList<RegisterRowViewModel> desired = OrderRegisterRows(FilteredRegisterRows);
        for (int targetIdx = 0; targetIdx < desired.Count; targetIdx++)
        {
            RegisterRowViewModel item = desired[targetIdx];
            int currentIdx = FilteredRegisterRows.IndexOf(item);
            if (currentIdx >= 0 && currentIdx != targetIdx)
                FilteredRegisterRows.Move(currentIdx, targetIdx);
        }
    }

    private void OnRegisterRowPinnedStateChanged(RegisterRowViewModel row)
    {
        SortFilteredRegisterRows();
    }

    partial void OnSimulateAlarmSpikeChanged(bool value)
    {
        _simulator.SimulateAlarmSpike = value;
        AddSystemLog(value
            ? "Simülatörde yüksek sıcaklık alarm senaryosu (>85 °C) etkinleştirildi."
            : "Simülatör normal sıcaklık aralığına döndü.");
    }

    partial void OnSelectedRegisterRowChanged(RegisterRowViewModel? value)
    {
        if (value is null)
            return;

        if (value.Area is ModbusArea.HoldingRegister or ModbusArea.InputRegister)
        {
            InspectorArea = value.Area;
            InspectorAddress = value.DisplayAddress;
            if (value.LastRawRegisters.Length > 0)
                Inspector = DataDecoder.BuildInspectorSnapshot(value.LastRawRegisters);
            else if (IsConnected)
                _ = RefreshInspectorAsync();
        }
    }

    partial void OnSnifferDirectionFilterChanged(string value) => RebuildSnifferFilter();
    partial void OnSnifferSearchTextChanged(string value) => RebuildSnifferFilter();

    [RelayCommand]
    private void RefreshComPorts()
    {
        string allLabel = IsEnglish ? "All COM Ports" : "Tüm COM Portları";
        string[] ports = ModbusRtuTransport.GetAvailablePorts();
        AvailableComPorts.Clear();
        DiscoveryComPortOptions.Clear();
        DiscoveryComPortOptions.Add(allLabel);

        foreach (string p in ports)
        {
            AvailableComPorts.Add(p);
            DiscoveryComPortOptions.Add(p);
        }

        if (AvailableComPorts.Count > 0 && !AvailableComPorts.Contains(SelectedComPort))
            SelectedComPort = AvailableComPorts[0];

        if (!DiscoveryComPortOptions.Contains(SelectedDiscoveryComPort))
            SelectedDiscoveryComPort = allLabel;
    }

    [RelayCommand]
    private async Task ToggleSimulatorAsync()
    {
        try
        {
            if (IsSimulatorRunning)
            {
                await _simulator.StopAsync();
                IsSimulatorRunning = false;
            }
            else
            {
                await _simulator.StartAsync(SimulatorPort);
                SimulatorPort = _simulator.ActualPort;
                IsSimulatorRunning = true;
            }
        }
        catch (Exception ex)
        {
            AddSystemLog($"Simülatör hatası: {ex.Message}");
            MessageBox.Show(ex.Message, "Simülatör Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private async Task ConnectToSimulatorAsync()
    {
        if (!IsSimulatorRunning)
            await ToggleSimulatorAsync();

        if (!IsSimulatorRunning)
            return;

        SelectedTransport = ModbusTransportKind.Tcp;
        Host = "127.0.0.1";
        Port = SimulatorPort;
        UnitId = _simulator.UnitId;
        await ConnectAsync();
    }

    [RelayCommand]
    private async Task ConnectAsync()
    {
        try
        {
            await DisconnectAsync();

            var options = new ModbusConnectionOptions
            {
                TransportKind = SelectedTransport,
                Host = Host.Trim(),
                Port = Port,
                PortName = SelectedComPort,
                BaudRate = BaudRate,
                DataBits = DataBits,
                Parity = SelectedParity,
                StopBits = SelectedStopBits,
                UnitId = UnitId,
                TimeoutMs = Math.Max(50, TimeoutMs),
                RetryCount = Math.Max(0, RetryCount),
                AutoReconnect = AutoReconnect
            };

            _transport = ModbusTransportFactory.Create(options);
            _transport.RawFrameCaptured += OnRawFrameCaptured;
            _transport.StatusMessageRaised += (_, msg) => AddSystemLog(msg);

            ConnectionStatusText = IsEnglish ? "Connecting..." : "Bağlanılıyor...";
            await _transport.ConnectAsync();

            // On Serial (RTU / ASCII), SerialPort.Open() only opens the local UART port (e.g. COM1).
            // Verify that a Modbus device at UnitId actually responds on the line before declaring 'Connected'.
            if (options.TransportKind is ModbusTransportKind.Rtu or ModbusTransportKind.Ascii)
            {
                ConnectionStatusText = IsEnglish
                    ? $"Checking device ({options.PortName}, ID={options.UnitId})..."
                    : $"Cihaz kontrol ediliyor ({options.PortName}, ID={options.UnitId})...";

                bool alive = await VerifySerialDeviceRespondsAsync(options);
                if (!alive)
                {
                    if (_transport is not null)
                    {
                        await _transport.DisposeAsync();
                        _transport = null;
                    }

                    IsConnected = false;
                    ConnectionStatusText = IsEnglish ? "No Device (Disconnected)" : "Cihaz Yok (Bağlı Değil)";
                    string msg = IsEnglish
                        ? $"No Modbus device responded on {options.PortName} (Slave ID: {options.UnitId}, {options.BaudRate} {options.DataBits}-{options.Parity}-{options.StopBits}).\n\nPlease check the COM port, Slave ID, Baud/Parity settings, or RS-485 A(+)/B(-) wiring."
                        : $"{options.PortName} portunda (Slave ID: {options.UnitId}, {options.BaudRate} {options.DataBits}-{options.Parity}-{options.StopBits}) yanıt veren bir Modbus cihazı bulunamadı.\n\nLütfen doğru COM portunu (örn. USB-RS485 dönüştürücü portunu), cihaz enerjisini, Slave ID'yi ve haberleşme ayarlarını kontrol edin.";
                    AddSystemLog(msg.Replace("\n\n", " "));
                    MessageBox.Show(msg, IsEnglish ? "No Device Found on Port" : "Cihaz Yanıt Vermedi", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
            }

            _transport.ConnectionStateChanged += (_, connected) =>
            {
                RunOnUi(() =>
                {
                    IsConnected = connected;
                    ConnectionStatusText = connected
                        ? (IsEnglish
                            ? $"Connected ({options.TransportKind} - Unit {options.UnitId})"
                            : $"Bağlı ({options.TransportKind} - Unit {options.UnitId})")
                        : (IsEnglish ? "Disconnected" : "Bağlantı Kesildi");
                });
            };

            IsConnected = true;
            ConnectionStatusText = IsEnglish
                ? $"Connected ({options.TransportKind} - Unit {options.UnitId})"
                : $"Bağlı ({options.TransportKind} - Unit {options.UnitId})";

            if (options.TransportKind is ModbusTransportKind.Tcp or ModbusTransportKind.RtuOverTcp)
            {
                _ = TryAutoIdentifyDeviceAsync();
            }
        }
        catch (Exception ex)
        {
            if (_transport is not null)
            {
                try { await _transport.DisposeAsync(); } catch { }
                _transport = null;
            }
            IsConnected = false;
            ConnectionStatusText = IsEnglish ? "Connection Error" : "Bağlantı Hatası";
            AddSystemLog($"Bağlantı başarısız: {ex.Message}");
            MessageBox.Show($"Bağlantı kurulamadı:\n{ex.Message}", "Bağlantı Hatası", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async Task<bool> VerifySerialDeviceRespondsAsync(ModbusConnectionOptions options)
    {
        // Use a dedicated single-attempt fast probe options (RetryCount = 0) on the open transport
        if (_transport is null)
            return false;

        int probeTimeout = Math.Clamp(options.TimeoutMs, 200, 600);
        var probes = new List<(ModbusArea Area, ushort Address)>();

        // 1. First try the currently selected profile's first register (instant match in 1 packet!)
        if (_activeProfile?.Registers.Count > 0)
        {
            RegisterDefinition firstReg = _activeProfile.Registers[0];
            probes.Add((firstReg.Area, firstReg.Address));
        }

        // 2. Standard fallback probe addresses (0, Omron 0x2000, Autonics 1000)
        probes.Add((ModbusArea.HoldingRegister, 0));
        probes.Add((ModbusArea.HoldingRegister, 0x2000));
        probes.Add((ModbusArea.InputRegister, 0));
        probes.Add((ModbusArea.InputRegister, 1000));

        foreach (var (area, addr) in probes.Distinct())
        {
            using var cts = new CancellationTokenSource(probeTimeout);
            try
            {
                switch (area)
                {
                    case ModbusArea.Coil:
                        _ = await _transport.ReadCoilsAsync(options.UnitId, addr, 1, cts.Token);
                        return true;
                    case ModbusArea.DiscreteInput:
                        _ = await _transport.ReadDiscreteInputsAsync(options.UnitId, addr, 1, cts.Token);
                        return true;
                    case ModbusArea.InputRegister:
                        _ = await _transport.ReadInputRegistersAsync(options.UnitId, addr, 1, cts.Token);
                        return true;
                    default:
                        _ = await _transport.ReadHoldingRegistersAsync(options.UnitId, addr, 1, cts.Token);
                        return true;
                }
            }
            catch (ModbusProtocolException ex) when (ex.ExceptionCode.HasValue)
            {
                // A Modbus Exception response (01, 02, 03, 04) proves the Slave device is alive and responding!
                return true;
            }
            catch
            {
                // Timeout or no response on this probe; try next candidate
            }
        }

        return false;
    }

    [RelayCommand]
    private async Task DisconnectAsync()
    {
        StopPolling();

        IModbusTransport? transport = _transport;
        _transport = null;
        IsConnected = false;
        ConnectionStatusText = IsEnglish ? "Disconnected" : "Bağlı Değil";

        if (transport is not null)
        {
            try
            {
                await transport.DisposeAsync();
            }
            catch
            {
            }
        }
    }

    [RelayCommand]
    private async Task ExecuteManualOperationAsync()
    {
        if (_transport is null || !IsConnected)
        {
            ManualResultText = "Önce bir cihaza veya simülatöre bağlanın.";
            return;
        }

        try
        {
            ModbusArea area = SelectedManualFunction switch
            {
                ModbusFunctionCode.ReadCoils or ModbusFunctionCode.WriteSingleCoil or ModbusFunctionCode.WriteMultipleCoils => ModbusArea.Coil,
                ModbusFunctionCode.ReadDiscreteInputs => ModbusArea.DiscreteInput,
                ModbusFunctionCode.ReadInputRegisters => ModbusArea.InputRegister,
                _ => ModbusArea.HoldingRegister
            };

            ushort zeroAddr = AddressConverter.ToZeroBased(ManualAddress, IsOneBasedAddressing ? 1 : 0, area);

            switch (SelectedManualFunction)
            {
                case ModbusFunctionCode.ReadCoils:
                    bool[] coils = await _transport.ReadCoilsAsync(UnitId, zeroAddr, ManualCount);
                    ManualResultText = "Coils: " + string.Join(", ", coils.Select((b, idx) => $"[{ManualAddress + idx}]={(b ? 1 : 0)}"));
                    break;

                case ModbusFunctionCode.ReadDiscreteInputs:
                    bool[] inputs = await _transport.ReadDiscreteInputsAsync(UnitId, zeroAddr, ManualCount);
                    ManualResultText = "Discrete Inputs: " + string.Join(", ", inputs.Select((b, idx) => $"[{ManualAddress + idx}]={(b ? 1 : 0)}"));
                    break;

                case ModbusFunctionCode.ReadHoldingRegisters:
                    ushort[] hRegs = await _transport.ReadHoldingRegistersAsync(UnitId, zeroAddr, ManualCount);
                    ManualResultText = "Holding: " + string.Join(" | ", hRegs.Select((v, idx) => $"[{ManualAddress + idx}]=0x{v:X4} ({v})"));
                    Inspector = DataDecoder.BuildInspectorSnapshot(hRegs);
                    break;

                case ModbusFunctionCode.ReadInputRegisters:
                    ushort[] iRegs = await _transport.ReadInputRegistersAsync(UnitId, zeroAddr, ManualCount);
                    ManualResultText = "Input: " + string.Join(" | ", iRegs.Select((v, idx) => $"[{ManualAddress + idx}]=0x{v:X4} ({v})"));
                    Inspector = DataDecoder.BuildInspectorSnapshot(iRegs);
                    break;

                case ModbusFunctionCode.WriteSingleCoil:
                    bool coilVal = ParseBoolInput(ManualWriteValue);
                    await _transport.WriteSingleCoilAsync(UnitId, zeroAddr, coilVal);
                    ManualResultText = $"FC05 yazıldı: Adres {ManualAddress} = {(coilVal ? "1" : "0")}";
                    break;

                case ModbusFunctionCode.WriteSingleRegister:
                    ushort regVal = ParseUShortInput(ManualWriteValue);
                    await _transport.WriteSingleRegisterAsync(UnitId, zeroAddr, regVal);
                    ManualResultText = $"FC06 yazıldı: Adres {ManualAddress} = {regVal} (0x{regVal:X4})";
                    break;

                case ModbusFunctionCode.WriteMultipleCoils:
                    bool[] coilVals = ManualWriteValue.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(ParseBoolInput).ToArray();
                    await _transport.WriteMultipleCoilsAsync(UnitId, zeroAddr, coilVals);
                    ManualResultText = $"FC15 yazıldı: {coilVals.Length} adet coil güncellendi.";
                    break;

                case ModbusFunctionCode.WriteMultipleRegisters:
                    ushort[] regVals = ManualWriteValue.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .Select(ParseUShortInput).ToArray();
                    await _transport.WriteMultipleRegistersAsync(UnitId, zeroAddr, regVals);
                    ManualResultText = $"FC16 yazıldı: {regVals.Length} adet register güncellendi.";
                    break;
            }
        }
        catch (Exception ex)
        {
            ManualResultText = $"Hata: {ex.Message}";
            AddSystemLog($"Tekil işlem hatası: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task RefreshInspectorAsync()
    {
        if (_transport is null || !IsConnected)
            return;

        try
        {
            ushort zeroAddr = AddressConverter.ToZeroBased(InspectorAddress, IsOneBasedAddressing ? 1 : 0, InspectorArea);
            ushort[] regs = InspectorArea == ModbusArea.InputRegister
                ? await _transport.ReadInputRegistersAsync(UnitId, zeroAddr, 4)
                : await _transport.ReadHoldingRegistersAsync(UnitId, zeroAddr, 4);

            Inspector = DataDecoder.BuildInspectorSnapshot(regs);
        }
        catch (ModbusProtocolException ex) when (ex.ExceptionCode == 0x02)
        {
            try
            {
                ushort zeroAddr = AddressConverter.ToZeroBased(InspectorAddress, IsOneBasedAddressing ? 1 : 0, InspectorArea);
                ushort[] regs = InspectorArea == ModbusArea.InputRegister
                    ? await _transport.ReadInputRegistersAsync(UnitId, zeroAddr, 2)
                    : await _transport.ReadHoldingRegistersAsync(UnitId, zeroAddr, 2);
                Inspector = DataDecoder.BuildInspectorSnapshot(regs);
            }
            catch (Exception inner)
            {
                AddSystemLog($"Inspector okuma hatası: {inner.Message}");
            }
        }
        catch (Exception ex)
        {
            AddSystemLog($"Inspector okuma hatası: {ex.Message}");
        }
    }

    [RelayCommand]
    private void TogglePolling()
    {
        if (IsPolling)
            StopPolling();
        else
            StartPolling();
    }

    [RelayCommand]
    private async Task PollOnceAsync()
    {
        if (_transport is null || !IsConnected || RegisterRows.Count == 0)
        {
            AddSystemLog("Tek seferlik okuma için önce bir cihaza veya simülatöre bağlanın.");
            return;
        }

        await ExecuteSinglePollCycleAsync(CancellationToken.None);
    }

    private void StartPolling()
    {
        if (_transport is null || !IsConnected || RegisterRows.Count == 0)
        {
            AddSystemLog("Döngüsel okuma için önce bağlanın ve bir cihaz profili yükleyin.");
            return;
        }

        StopPolling();
        _pollCts = new CancellationTokenSource();
        IsPolling = true;
        CancellationToken ct = _pollCts.Token;

        _ = Task.Run(() => PollLoopAsync(ct), ct);
    }

    private void StopPolling()
    {
        _pollCts?.Cancel();
        _pollCts?.Dispose();
        _pollCts = null;
        IsPolling = false;
    }

    private async Task PollLoopAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(Math.Clamp(PollIntervalMs, 100, 60000)));
        try
        {
            do
            {
                await ExecuteSinglePollCycleAsync(ct).ConfigureAwait(false);
            }
            while (await timer.WaitForNextTickAsync(ct).ConfigureAwait(false));
        }
        catch (OperationCanceledException)
        {
            // Normal stop
        }
    }

    private async Task ExecuteSinglePollCycleAsync(CancellationToken ct)
    {
        if (_transport is null || !IsConnected)
            return;

        List<RegisterRowViewModel> rows = (PollOnlyFilteredRegisters && FilteredRegisterRows.Count > 0)
            ? FilteredRegisterRows.ToList()
            : RegisterRows.ToList();
        if (rows.Count == 0)
            return;

        IReadOnlyList<ReadBlock> blocks = BlockReadOptimizer.BuildReadBlocks(rows.Select(r => r.Definition), MaxRegisterGap);
        var rowMap = rows.ToDictionary(r => r.Id);

        foreach (ReadBlock block in blocks)
        {
            ct.ThrowIfCancellationRequested();
            try
            {
                if (block.FunctionCode is 1 or 2)
                {
                    bool[] bits = block.FunctionCode == 1
                        ? await _transport.ReadCoilsAsync(UnitId, block.StartAddress, block.Count, ct).ConfigureAwait(false)
                        : await _transport.ReadDiscreteInputsAsync(UnitId, block.StartAddress, block.Count, ct).ConfigureAwait(false);

                    foreach (RegisterDefinition reg in block.Registers)
                    {
                        int idx = reg.Address - block.StartAddress;
                        PollResult res = idx >= 0 && idx < bits.Length
                            ? DataDecoder.DecodeCoil(reg, bits[idx])
                            : new PollResult { RegisterId = reg.Id, IsSuccess = false, ErrorMessage = "Blok aralığı dışında" };

                        await HandlePollResultAsync(rowMap[reg.Id], res, ct).ConfigureAwait(false);
                    }
                }
                else
                {
                    ushort[] regs = block.FunctionCode == 4
                        ? await _transport.ReadInputRegistersAsync(UnitId, block.StartAddress, block.Count, ct).ConfigureAwait(false)
                        : await _transport.ReadHoldingRegistersAsync(UnitId, block.StartAddress, block.Count, ct).ConfigureAwait(false);

                    foreach (RegisterDefinition reg in block.Registers)
                    {
                        int idx = reg.Address - block.StartAddress;
                        int len = Math.Max(1, (int)reg.Length);
                        PollResult res = idx >= 0 && idx + len <= regs.Length
                            ? DataDecoder.DecodeRegister(reg, regs.AsSpan(idx, len))
                            : new PollResult { RegisterId = reg.Id, IsSuccess = false, ErrorMessage = "Blok aralığı dışında" };

                        await HandlePollResultAsync(rowMap[reg.Id], res, ct).ConfigureAwait(false);
                    }
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                AddSystemLog($"Blok okuma hatası (FC{block.FunctionCode:00} @{block.StartAddress}): {ex.Message}");
                foreach (RegisterDefinition reg in block.Registers)
                {
                    var fail = new PollResult
                    {
                        RegisterId = reg.Id,
                        IsSuccess = false,
                        ErrorMessage = ex.Message
                    };
                    RunOnUi(() => rowMap[reg.Id].ApplyPollResult(fail));
                }
            }
        }
    }

    private async Task HandlePollResultAsync(RegisterRowViewModel row, PollResult res, CancellationToken ct)
    {
        AlarmEvent? alarmEvent = _alarmManager.Evaluate(row.Definition, res);

        if (IsLogging)
            await _dataLogger.LogSampleAsync(_activeProfile?.ProfileId ?? "manual", row.Definition, res, ct).ConfigureAwait(false);

        RunOnUi(() =>
        {
            bool valueChanged = row.ApplyPollResult(res);
            if (valueChanged)
            {
                row.LastChangeOrder = ++_liveValueChangeSequence;
                if (MoveChangedToTop)
                    SortFilteredRegisterRows();
            }

            if (SelectedRegisterRow == row && res.IsSuccess && res.RawRegisters.Length > 0)
                Inspector = DataDecoder.BuildInspectorSnapshot(res.RawRegisters);

            if (res.IsSuccess && res.NumericValue.HasValue && row.IsSelectedForTrend)
                TrendPointAdded?.Invoke(row.Id, $"{row.Name} ({row.Unit})", res.Timestamp.ToLocalTime().DateTime, res.NumericValue.Value);

            if (alarmEvent is not null)
            {
                AlarmHistory.Insert(0, alarmEvent);
                AddSystemLog(alarmEvent.Message);
            }

            ActiveAlarmCount = RegisterRows.Count(r => r.AlarmState != AlarmState.Normal);
        });
    }

    [RelayCommand]
    private async Task WriteRegisterRowAsync(RegisterRowViewModel? row)
    {
        if (row is null || _transport is null || !IsConnected)
            return;

        try
        {
            if (row.Area == ModbusArea.Coil)
            {
                bool bit = ParseBoolInput(row.WriteValueText);
                await _transport.WriteSingleCoilAsync(UnitId, row.ZeroBasedAddress, bit);
            }
            else
            {
                ushort[] regs = DataDecoder.EncodeRegisterWrite(row.Definition, row.WriteValueText);
                if (regs.Length == 1 && row.Definition.WriteFunctionCode != 16)
                    await _transport.WriteSingleRegisterAsync(UnitId, row.ZeroBasedAddress, regs[0]);
                else
                    await _transport.WriteMultipleRegistersAsync(UnitId, row.ZeroBasedAddress, regs);
            }

            AddSystemLog($"Yazma başarılı: {row.Name} (@{row.DisplayAddress}) = {row.WriteValueText}");
            await ExecuteSinglePollCycleAsync(CancellationToken.None);
        }
        catch (Exception ex)
        {
            AddSystemLog($"Yazma hatası ({row.Name}): {ex.Message}");
            MessageBox.Show(ex.Message, "Yazma Hatası", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    [RelayCommand]
    private void LoadSampleProfile() => LoadSampleProfileSilently();

    private void LoadSampleProfileSilently()
    {
        string path = Path.Combine(AppRootDirectory, "profiles", "sample_meter.json");
        if (!File.Exists(path))
            path = Path.Combine(AppContext.BaseDirectory, "profiles", "sample_meter.json");
        if (!File.Exists(path))
            return;

        try
        {
            DeviceProfile profile = _profileRepository.LoadAsync(path).GetAwaiter().GetResult();
            ApplyProfile(profile);
        }
        catch
        {
        }
    }

    public async Task LoadProfileFromPathAsync(string path)
    {
        try
        {
            DeviceProfile profile = await _profileRepository.LoadAsync(path);
            _activeProfileFilePath = path;
            RunOnUi(() =>
            {
                ApplyProfile(profile);
                SaveUserSettings();
            });
            AddSystemLog($"Profil yüklendi: {profile.DeviceInfo.Name} ({profile.Registers.Count} register)");
        }
        catch (Exception ex)
        {
            AddSystemLog($"Profil yükleme hatası: {ex.Message}");
            RunOnUi(() => MessageBox.Show(ex.Message, "Profil Hatası", MessageBoxButton.OK, MessageBoxImage.Error));
        }
    }

    public void ApplyProfile(DeviceProfile profile)
    {
        _activeProfile = profile;
        _alarmManager.Reset();
        ActiveProfileName = profile.DeviceInfo.Name;
        ActiveProfileVendor = string.IsNullOrWhiteSpace(profile.DeviceInfo.VendorName)
            ? profile.DeviceInfo.ProductCode
            : $"{profile.DeviceInfo.VendorName} • {profile.DeviceInfo.ProductCode}";
        string profileGuide = !string.IsNullOrWhiteSpace(profile.DeviceInfo.Description)
            ? profile.DeviceInfo.Description
            : profile.Notes;
        ActiveProfileDescription = string.IsNullOrWhiteSpace(profileGuide)
            ? $"{profile.DeviceInfo.Name} ({profile.Registers.Count} register)"
            : profileGuide;
        PollIntervalMs = Math.Max(100, profile.Defaults.PollIntervalMs);
        TimeoutMs = Math.Max(100, profile.Defaults.TimeoutMs);
        RetryCount = Math.Max(0, profile.Defaults.RetryCount);

        _liveValueChangeSequence = 0;
        RegisterRows.Clear();
        for (int i = 0; i < profile.Registers.Count; i++)
        {
            var row = new RegisterRowViewModel(profile.Registers[i], IsOneBasedAddressing)
            {
                OriginalOrder = i,
                IsSelectedForTrend = i < 2
            };
            row.PinnedStateChanged += OnRegisterRowPinnedStateChanged;
            RegisterRows.Add(row);
        }

        _suppressCatalogSelectionLoad = true;
        try
        {
            SelectedCatalogProfile = AvailableProfiles.FirstOrDefault(e => e.ProfileId.Equals(profile.ProfileId, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _suppressCatalogSelectionLoad = false;
        }

        RebuildRegisterFilter();
        SelectedRegisterRow = FilteredRegisterRows.FirstOrDefault();

        TrendCleared?.Invoke();
        IsProfileMatchBannerVisible = false;
    }

    public async Task SaveActiveProfileAsync(string filePath)
    {
        DeviceProfile profile = _activeProfile ?? new DeviceProfile
        {
            ProfileId = "custom-profile",
            DeviceInfo = new DeviceInfoMetadata { Name = ActiveProfileName },
            Registers = RegisterRows.Select(r => r.Definition).ToList()
        };

        await _profileRepository.SaveAsync(profile, filePath);
        AddSystemLog($"Profil kaydedildi: {filePath}");
    }

    public ImportWizardViewModel CreateImportWizardViewModel() => new(_importer);

    [RelayCommand]
    private async Task AcceptMatchedProfileAsync()
    {
        if (!string.IsNullOrWhiteSpace(_matchedProfilePath))
            await LoadProfileFromPathAsync(_matchedProfilePath);
        IsProfileMatchBannerVisible = false;
    }

    [RelayCommand]
    private void DismissMatchedProfile() => IsProfileMatchBannerVisible = false;

    [RelayCommand]
    private async Task ReadDeviceIdAsync()
    {
        if (_transport is null || !IsConnected)
        {
            DeviceIdStatusText = IsEnglish
                ? "Please connect to a device first on the '🔌 Connection' tab."
                : "Lütfen önce '🔌 Bağlantı' sekmesinden cihaza bağlanın.";
            return;
        }

        DeviceIdStatusText = IsEnglish ? "Reading device identity (FC 43/14)..." : "Cihaz kimliği (FC 43/14) okunuyor...";
        DeviceIdRows.Clear();

        try
        {
            DeviceIdentity id = await _deviceIdReader.ReadAsync(_transport, UnitId);
            DeviceIdRows.Add(new(IsEnglish ? "Vendor (VendorName)" : "Üretici (VendorName)", id.VendorName));
            DeviceIdRows.Add(new(IsEnglish ? "Product Code" : "Ürün Kodu (ProductCode)", id.ProductCode));
            DeviceIdRows.Add(new(IsEnglish ? "Revision" : "Sürüm (Revision)", id.MajorMinorRevision));
            DeviceIdRows.Add(new(IsEnglish ? "Product Name" : "Ürün Adı (ProductName)", id.ProductName));
            DeviceIdRows.Add(new(IsEnglish ? "Model Name" : "Model Adı (ModelName)", id.ModelName));
            DeviceIdRows.Add(new(IsEnglish ? "Application" : "Uygulama (UserApp)", id.UserApplicationName));
            DeviceIdRows.Add(new(IsEnglish ? "Vendor URL" : "Üretici URL", id.VendorUrl));

            DeviceIdStatusText = IsEnglish
                ? "✓ FC 43/14 Device Identity read successfully."
                : "✓ FC 43/14 Cihaz Kimliği başarıyla okundu.";
            await CheckProfileMatchAsync(id);
        }
        catch (Exception ex)
        {
            AddSystemLog($"FC 43/14 okuma bilgisi: {ex.Message}");
            await ProbeFallbackDeviceSignatureAsync(ex.Message);
        }
    }

    private async Task ProbeFallbackDeviceSignatureAsync(string fc43Reason)
    {
        if (_transport is null || !IsConnected)
            return;

        DeviceIdRows.Add(new(IsEnglish ? "FC 43/14 Support" : "FC 43/14 Desteği",
            IsEnglish ? "Not supported by this device" : "Bu cihazda FC 43/14 desteği yok"));
        DeviceIdRows.Add(new(IsEnglish ? "Connection / ID" : "Bağlantı / Slave ID",
            $"{SelectedTransport} • ID={UnitId}"));

        bool anyProbeSucceeded = false;

        // 1. Check Holding Register 0..1 (STAUFF LPM-II-plus magic 54237, Puls HGX-1050, Fuji PUM, Carel, Simulator)
        try
        {
            ushort[] hr0 = await _transport.ReadHoldingRegistersAsync(UnitId, 0, 2);
            if (hr0.Length >= 2)
            {
                anyProbeSucceeded = true;
                DeviceIdRows.Add(new("FC 03 Reg[0..1]", $"0x{hr0[0]:X4} ({hr0[0]}), 0x{hr0[1]:X4} ({hr0[1]})"));
                if (hr0[0] == 54237)
                {
                    DeviceIdRows.Add(new(IsEnglish ? "Detected Signature" : "Algılanan İmza",
                        $"STAUFF LPM-II-plus (Magic=54237, FW={hr0[1]})"));
                }
            }
        }
        catch
        {
        }

        // 2. Check Omron E5DC / E5□C 2-Byte Mode PV @ 0x2000 (8192)
        try
        {
            ushort[] omronRegs = await _transport.ReadHoldingRegistersAsync(UnitId, 0x2000, 2);
            if (omronRegs.Length >= 2)
            {
                anyProbeSucceeded = true;
                DeviceIdRows.Add(new("FC 03 @ 0x2000", $"0x{omronRegs[0]:X4} ({omronRegs[0]}), 0x{omronRegs[1]:X4}"));
                DeviceIdRows.Add(new(IsEnglish ? "Detected Signature" : "Algılanan İmza",
                    "Omron E5DC / E5□C (0x2000 PV Yanıtı Alındı)"));
            }
        }
        catch
        {
        }

        // 3. Check Autonics TM4 Input Register PV @ 1000 (0x03E8)
        try
        {
            ushort[] tm4Regs = await _transport.ReadInputRegistersAsync(UnitId, 1000, 1);
            if (tm4Regs.Length >= 1)
            {
                anyProbeSucceeded = true;
                DeviceIdRows.Add(new("FC 04 @ 1000 (0x03E8)", $"0x{tm4Regs[0]:X4} ({tm4Regs[0]})"));
                DeviceIdRows.Add(new(IsEnglish ? "Detected Signature" : "Algılanan İmza",
                    "Autonics TM4 / Input Reg @ 0x03E8 Yanıtı Alındı"));
            }
        }
        catch
        {
        }

        DeviceIdStatusText = anyProbeSucceeded
            ? (IsEnglish
                ? "ℹ️ Device does not support optional FC 43/14, but responded to standard FC 03/04 register probes."
                : "ℹ️ Cihaz opsiyonel FC 43/14 komutunu desteklemiyor (çoğu sensör/kontrolörde yoktur); ancak standart FC 03/04 kayıtlarına yanıt verdi.")
            : (IsEnglish
                ? $"⚠️ FC 43/14 failed ({fc43Reason}). Most temperature controllers/sensors only support FC 03/04. Use the Register Address Scanner on the right."
                : $"⚠️ Cihaz FC 43/14 komutuna yanıt vermedi ({fc43Reason}). Çoğu sıcaklık kontrolörü ve sensör yalnızca FC 03/04 destekler; sağdaki 'Register Adres Tarayıcı'yı kullanın.");
    }

    private async Task TryAutoIdentifyDeviceAsync()
    {
        if (_transport is null || !IsConnected)
            return;

        try
        {
            DeviceIdentity id = await _deviceIdReader.ReadAsync(_transport, UnitId);
            RunOnUi(() =>
            {
                DeviceIdRows.Clear();
                DeviceIdRows.Add(new("Üretici (VendorName)", id.VendorName));
                DeviceIdRows.Add(new("Ürün Kodu (ProductCode)", id.ProductCode));
                DeviceIdRows.Add(new("Sürüm (Revision)", id.MajorMinorRevision));
                DeviceIdRows.Add(new("Ürün Adı (ProductName)", id.ProductName));
            });
            await CheckProfileMatchAsync(id);
        }
        catch
        {
            // Device may not support FC 43/14; silently ignore on auto-connect.
        }
    }

    private async Task CheckProfileMatchAsync(DeviceIdentity identity)
    {
        string profilesDir = Path.Combine(AppContext.BaseDirectory, "profiles");
        var match = await _profileRepository.FindMatchingProfileAsync(identity, profilesDir);
        if (match.HasValue)
        {
            _matchedProfilePath = match.Value.FilePath;
            RunOnUi(() =>
            {
                ProfileMatchBannerText = $"Cihaz tanındı: {match.Value.Profile.DeviceInfo.Name} ({identity.VendorName} / {identity.ProductCode}). Profil yüklensin mi?";
                IsProfileMatchBannerVisible = true;
            });
        }
    }

    [RelayCommand]
    private async Task ScanSunSpecAsync()
    {
        if (_transport is null || !IsConnected)
        {
            SunSpecSummaryText = IsEnglish
                ? "Please connect to a device first on the '🔌 Connection' tab."
                : "Lütfen önce '🔌 Bağlantı' sekmesinden cihaza bağlanın.";
            return;
        }

        try
        {
            ushort? customBase = ushort.TryParse(SunSpecBaseAddressText.Trim(), out ushort b) ? b : null;
            SunSpecSummaryText = IsEnglish ? "Scanning SunSpec ('SunS')..." : "SunSpec ('SunS') taranıyor...";
            SunSpecModels.Clear();

            SunSpecScanResult result = await _sunSpecScanner.ScanAsync(_transport, UnitId, customBase);
            SunSpecSummaryText = result.Message ?? string.Empty;

            foreach (SunSpecModelBlock m in result.Models)
                SunSpecModels.Add(m);

            SelectedSunSpecModel = SunSpecModels.FirstOrDefault();
        }
        catch (Exception ex)
        {
            SunSpecSummaryText = $"SunSpec tarama hatası: {ex.Message}";
            AddSystemLog(SunSpecSummaryText);
        }
    }

    [RelayCommand]
    private Task StartAutoScanAsync() => RunAutoScanCoreAsync(includeIndustrialClusters: false);

    [RelayCommand]
    private Task StartSmartFullAutoScanAsync() => RunAutoScanCoreAsync(includeIndustrialClusters: true);

    private async Task RunAutoScanCoreAsync(bool includeIndustrialClusters)
    {
        if (_transport is null || !IsConnected)
        {
            MessageBox.Show(
                IsEnglish ? "Please connect to a device first." : "Lütfen önce cihaza bağlanın.",
                IsEnglish ? "Address Scanner" : "Adres Tarayıcı",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        if (IsScanning)
            return;

        _scanCts = new CancellationTokenSource();
        CancellationToken ct = _scanCts.Token;
        IsScanning = true;
        _allAutoScanEntries.Clear();
        AutoScanEntries.Clear();
        ScanProgressPercent = 0;

        // Determine which areas to scan
        IReadOnlyList<ModbusArea> areasToScan = SelectedAutoScanScopeIndex switch
        {
            1 => [ModbusArea.HoldingRegister],
            2 => [ModbusArea.InputRegister],
            3 => [ModbusArea.Coil],
            4 => [ModbusArea.DiscreteInput],
            _ => [ModbusArea.HoldingRegister, ModbusArea.InputRegister, ModbusArea.Coil, ModbusArea.DiscreteInput]
        };

        // Build address ranges per area
        ushort userStart = AddressConverter.ToZeroBased(ScanStartAddress, IsOneBasedAddressing ? 1 : 0, ScanArea);
        ushort userEnd = AddressConverter.ToZeroBased(ScanEndAddress, IsOneBasedAddressing ? 1 : 0, ScanArea);
        if (userEnd < userStart)
            (userStart, userEnd) = (userEnd, userStart);

        var ranges = new List<(ushort Start, ushort End)> { (userStart, userEnd) };
        if (includeIndustrialClusters)
        {
            // Standard industrial register clusters (Autonics 1000, Delta Y 1280/M 2048/D 4096, Schneider 3200 & 8500, Omron/Delta VFD 0x2000 & 0x2100)
            (ushort S, ushort E)[] clusters =
            [
                (0, 120),
                (1000, 1025),
                (1280, 1295),
                (2000, 2060),
                (3200, 3215),
                (4096, 4140),
                (8192, 8200),
                (8448, 8472),
                (8500, 8506)
            ];
            foreach (var c in clusters)
                ranges.Add(c);
        }

        // Deduplicate addresses while preserving order
        var uniqueAddresses = ranges
            .SelectMany(r => Enumerable.Range(r.Start, r.End - r.Start + 1).Select(a => (ushort)a))
            .Distinct()
            .OrderBy(a => a)
            .ToArray();

        int totalSteps = areasToScan.Count * uniqueAddresses.Length;
        int completedSteps = 0;
        int activeFound = 0;

        try
        {
            foreach (ModbusArea area in areasToScan)
            {
                foreach (ushort addr in uniqueAddresses)
                {
                    ct.ThrowIfCancellationRequested();
                    IReadOnlyList<AddressScanEntry> single = await _addressScanner.ScanRangeAsync(_transport, UnitId, area, addr, addr, null, ct);
                    completedSteps++;

                    if (single.Count > 0)
                    {
                        AddressScanEntry entry = single[0];
                        _allAutoScanEntries.Add(entry);
                        if (entry.Status == AddressScanStatus.Active)
                            activeFound++;

                        if (!ScanOnlyActiveAddresses || entry.Status == AddressScanStatus.Active)
                            AutoScanEntries.Add(entry);
                    }

                    ScanProgressPercent = totalSteps > 0 ? (double)completedSteps / totalSteps * 100.0 : 100.0;
                    ScanProgressText = IsEnglish
                        ? $"Scanning {area} @{addr} ({completedSteps}/{totalSteps}) — Active found: {activeFound}"
                        : $"Taranıyor: {area} @{addr} ({completedSteps}/{totalSteps}) — Cevap alınan aktif: {activeFound}";
                }
            }

            ScanProgressText = IsEnglish
                ? $"✓ Completed: {activeFound} responding (active) registers found out of {totalSteps} scanned."
                : $"✓ Tamamlandı: Taranan {totalSteps} adresten {activeFound} adet cevap alınan (aktif) register bulundu.";
        }
        catch (OperationCanceledException)
        {
            ScanProgressText = IsEnglish
                ? $"Scan stopped. Active registers found so far: {activeFound}"
                : $"Tarama durduruldu. Şimdiye kadar bulunan aktif kayıt: {activeFound}";
        }
        finally
        {
            IsScanning = false;
            _scanCts?.Dispose();
            _scanCts = null;
        }
    }

    [RelayCommand]
    private async Task CreateProfileFromAutoScanAsync()
    {
        List<AddressScanEntry> activeEntries = _allAutoScanEntries
            .Where(e => e.Status == AddressScanStatus.Active)
            .ToList();

        if (activeEntries.Count == 0)
        {
            MessageBox.Show(
                IsEnglish
                    ? "No active (responding) registers found yet. Please run a scan first."
                    : "Henüz cevap alınan (aktif) bir register bulunamadı. Lütfen önce taramayı başlatın.",
                IsEnglish ? "Auto Profile Generator" : "Otomatik Ön Profil Oluşturucu",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        string profileTitle = string.IsNullOrWhiteSpace(AutoScanProfileName)
            ? (IsEnglish ? $"Discovered Device (ID {UnitId})" : $"Keşfedilen Cihaz (ID {UnitId})")
            : AutoScanProfileName.Trim();

        string profileId = SanitizeFileName(profileTitle.ToLowerInvariant());
        if (string.IsNullOrWhiteSpace(profileId) || profileId == "custom_profile")
            profileId = $"discovered_device_id{UnitId}";

        var regs = new List<RegisterDefinition>(activeEntries.Count);
        foreach (AddressScanEntry entry in activeEntries)
        {
            bool isBitArea = entry.Area is ModbusArea.Coil or ModbusArea.DiscreteInput;
            bool isWritable = entry.Area is ModbusArea.HoldingRegister or ModbusArea.Coil;
            byte rFc = RegisterDefinition.GetEffectiveReadFunctionCode(entry.Area);
            byte? wFc = RegisterDefinition.GetEffectiveWriteFunctionCode(
                entry.Area,
                null,
                isWritable ? RegisterAccess.ReadWrite : RegisterAccess.ReadOnly,
                1);

            string areaTag = entry.Area switch
            {
                ModbusArea.HoldingRegister => "hr",
                ModbusArea.InputRegister => "ir",
                ModbusArea.Coil => "coil",
                ModbusArea.DiscreteInput => "di",
                _ => "reg"
            };

            string areaLabel = entry.Area switch
            {
                ModbusArea.HoldingRegister => "Holding Reg",
                ModbusArea.InputRegister => "Input Reg",
                ModbusArea.Coil => "Coil",
                ModbusArea.DiscreteInput => "Discrete In",
                _ => "Reg"
            };

            string modicon = RegisterDefinition.FormatModiconAddress(entry.Area, entry.Address);
            string hmi = RegisterDefinition.FormatHmiMonitouchAddress(entry.Area, entry.Address);

            regs.Add(new RegisterDefinition
            {
                Id = $"{areaTag}_{entry.Address}",
                Name = $"{areaLabel} {entry.Address} ({modicon} / 0x{entry.Address:X4})",
                Area = entry.Area,
                FunctionCode = rFc,
                WriteFunctionCode = wFc,
                Address = entry.Address,
                Length = 1,
                DataType = isBitArea ? ModbusDataType.Bool : ModbusDataType.Int16,
                ByteOrder = ByteOrder.ABCD,
                Scale = 1.0,
                Offset = 0.0,
                Unit = string.Empty,
                Access = isWritable ? RegisterAccess.ReadWrite : RegisterAccess.ReadOnly,
                Description = IsEnglish
                    ? $"Discovered active register ({hmi} / {modicon}) | Initial value: {entry.Detail}"
                    : $"Keşif taramasında cevap alınan aktif kayıt ({hmi} / {modicon}) | İlk okunan değer: {entry.Detail}"
            });
        }

        var profile = new DeviceProfile
        {
            SchemaVersion = "1.0",
            ProfileId = profileId,
            DeviceInfo = new DeviceInfoMetadata
            {
                Name = profileTitle,
                VendorName = IsEnglish ? "Auto-Discovered" : "Otomatik Keşif",
                ProductCode = $"ID-{UnitId}",
                Revision = "1.0",
                Description = IsEnglish
                    ? $"Auto-generated preliminary profile from {regs.Count} responding registers on {SelectedConnectionSummaryText} (Slave ID={UnitId})."
                    : $"{SelectedConnectionSummaryText} (Slave ID={UnitId}) üzerinden cevap alınan {regs.Count} adet aktif register taranarak otomatik oluşturulan ön profil.",
                AutoMatchFc43 = false
            },
            Defaults = new ProfileDefaults
            {
                AddressBase = 0,
                ByteOrder = ByteOrder.ABCD,
                PollIntervalMs = 1000,
                TimeoutMs = TimeoutMs,
                RetryCount = RetryCount
            },
            Notes = IsEnglish
                ? $"Preliminary profile created on {DateTime.Now:yyyy-MM-dd HH:mm}. You can edit names, units, and scaling in the '🛠️ Profile Builder' tab."
                : $"{DateTime.Now:yyyy-MM-dd HH:mm} tarihinde otomatik adres taramasıyla oluşturuldu. '🛠️ Profil Oluşturucu' sekmesinden parametre adlarını, birimlerini ve ölçeklerini (Scale) düzenleyebilirsiniz.",
            Registers = regs
        };

        try
        {
            string profilesDir = Path.Combine(AppRootDirectory, "profiles");
            Directory.CreateDirectory(profilesDir);
            string fileName = profileId.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ? profileId : $"{profileId}.json";
            string fullPath = Path.Combine(profilesDir, fileName);

            await _profileRepository.SaveAsync(profile, fullPath);

            string workspaceProfilesDir = Path.GetFullPath(Path.Combine(AppRootDirectory, "..", "..", "..", "..", "profiles"));
            if (Directory.Exists(workspaceProfilesDir) && !workspaceProfilesDir.Equals(profilesDir, StringComparison.OrdinalIgnoreCase))
            {
                try { await _profileRepository.SaveAsync(profile, Path.Combine(workspaceProfilesDir, fileName)); } catch { }
            }

            _activeProfileFilePath = fullPath;
            ApplyProfile(profile);
            RefreshProfileCatalog();
            LoadActiveProfileToBuilder();
            SaveUserSettings();

            ScanProgressText = IsEnglish
                ? $"✓ Preliminary profile '{profileTitle}' ({regs.Count} registers) saved to '{fullPath}' and loaded into Live Monitor & Profile Builder!"
                : $"✓ '{profileTitle}' ön profili ({regs.Count} aktif kayıt) '{fullPath}' olarak kaydedildi; Canlı İzleme ve Profil Oluşturucu'ya yüklendi!";
            AddSystemLog(ScanProgressText);
        }
        catch (Exception ex)
        {
            ScanProgressText = $"Ön profil kaydetme hatası: {ex.Message}";
            MessageBox.Show(ex.Message, IsEnglish ? "Profile Save Error" : "Profil Kaydetme Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private void CancelAutoScan() => _scanCts?.Cancel();

    // ==================== DEVICE BACKUP / RESTORE COMMANDS ====================
    private string BackupsDirectory => Path.Combine(AppRootDirectory, "backups");

    [RelayCommand]
    private void OpenBackupFromAutoScan()
    {
        LoadAutoScanToBackup();
        IsRs232Workspace = false;
        SelectedTabIndex = 8; // TabBackupRestore
    }

    [RelayCommand]
    private void OpenBackupFromLiveMonitor()
    {
        LoadLiveMonitorToBackup();
        IsRs232Workspace = false;
        SelectedTabIndex = 8; // TabBackupRestore
    }

    [RelayCommand]
    private void LoadAutoScanToBackup()
    {
        List<AddressScanEntry> activeEntries = _allAutoScanEntries
            .Where(e => e.Status == AddressScanStatus.Active)
            .ToList();

        if (activeEntries.Count == 0)
        {
            BackupStatusText = IsEnglish
                ? "No active registers found in Discovery Auto-Scan yet. Run a scan on the Discovery tab first."
                : "Cihaz Keşfi taramasında henüz cevap alınan (aktif) bir kayıt yok. Önce Cihaz Keşfi sekmesinde tarama yapın.";
            return;
        }

        string baseName = string.IsNullOrWhiteSpace(AutoScanProfileName)
            ? $"Kesif_ID{UnitId}"
            : AutoScanProfileName.Trim();

        BackupName = $"{baseName}_{DateTime.Now:yyyyMMdd_HHmm}";
        BackupNotes = IsEnglish
            ? $"Captured from Discovery Auto-Scan ({SelectedConnectionSummaryText}, Slave ID={UnitId})"
            : $"Cihaz Keşfi adres taramasından alındı ({SelectedConnectionSummaryText}, Slave ID={UnitId})";
        _backupCurrentSourceKind = "AutoScan";
        _backupCurrentDeviceName = baseName;
        _backupCurrentProfileId = SanitizeFileName(baseName.ToLowerInvariant());

        ClearAndPopulateBackupRows(activeEntries.Select(entry =>
        {
            bool isBit = entry.Area is ModbusArea.Coil or ModbusArea.DiscreteInput;
            bool isWritable = entry.Area is ModbusArea.HoldingRegister or ModbusArea.Coil;
            byte rFc = RegisterDefinition.GetEffectiveReadFunctionCode(entry.Area);
            byte? wFc = RegisterDefinition.GetEffectiveWriteFunctionCode(
                entry.Area,
                null,
                isWritable ? RegisterAccess.ReadWrite : RegisterAccess.ReadOnly,
                1);

            string areaLabel = entry.Area switch
            {
                ModbusArea.HoldingRegister => "Holding Reg",
                ModbusArea.InputRegister => "Input Reg",
                ModbusArea.Coil => "Coil",
                ModbusArea.DiscreteInput => "Discrete In",
                _ => "Reg"
            };
            string areaTag = entry.Area switch
            {
                ModbusArea.HoldingRegister => "hr",
                ModbusArea.InputRegister => "ir",
                ModbusArea.Coil => "coil",
                ModbusArea.DiscreteInput => "di",
                _ => "reg"
            };

            ushort[] rawRegs = !isBit && entry.RawRegister.HasValue ? [entry.RawRegister.Value] : Array.Empty<ushort>();
            bool? rawCoil = isBit ? entry.RawCoil : null;
            string dispVal = isBit
                ? (entry.RawCoil == true ? "1 (ON)" : "0 (OFF)")
                : (entry.RawRegister.HasValue ? entry.RawRegister.Value.ToString(CultureInfo.InvariantCulture) : "-");
            string hexVal = isBit
                ? (entry.RawCoil == true ? "0x01" : "0x00")
                : (entry.RawRegister.HasValue ? $"0x{entry.RawRegister.Value:X4}" : "-");

            return new BackupRowViewModel
            {
                Id = $"{areaTag}_{entry.Address}",
                Name = $"{areaLabel} {entry.Address} ({RegisterDefinition.FormatModiconAddress(entry.Area, entry.Address)})",
                Area = entry.Area,
                FunctionCode = rFc,
                WriteFunctionCode = wFc,
                Address = entry.Address,
                Length = 1,
                DataType = isBit ? ModbusDataType.Bool : ModbusDataType.UInt16,
                ByteOrder = ByteOrder.ABCD,
                Scale = 1.0,
                Offset = 0.0,
                Unit = string.Empty,
                Access = isWritable ? RegisterAccess.ReadWrite : RegisterAccess.ReadOnly,
                RawRegisters = rawRegs,
                RawCoil = rawCoil,
                DisplayValue = dispVal,
                RawHexDisplay = hexVal,
                IsSelected = true,
                RestoreStatus = IsEnglish ? "Ready for Backup" : "Yedeklemeye Hazır"
            };
        }));

        BackupSourceSummary = IsEnglish
            ? $"Source: Discovery Auto-Scan ({BackupRows.Count} active registers, {BackupWritableCount} writable)"
            : $"Kaynak: Cihaz Keşfi Taraması ({BackupRows.Count} aktif kayıt, {BackupWritableCount} yazılabilir)";
        BackupStatusText = IsEnglish
            ? $"✓ Loaded {BackupRows.Count} scanned registers. Enter a backup name and click '💾 Backup Selected' or '💾 Backup All'."
            : $"✓ Taramada bulunan {BackupRows.Count} aktif kayıt yüklendi. Yedek adı verip '💾 Seçilenleri Yedekle' veya '💾 Tümünü Yedekle' butonuna tıklayın.";
    }

    [RelayCommand]
    private void LoadLiveMonitorToBackup()
    {
        if (RegisterRows.Count == 0)
        {
            BackupStatusText = IsEnglish
                ? "No registers loaded in Live Monitor."
                : "Canlı İzleme ekranında yüklü parametre bulunamadı.";
            return;
        }

        string baseName = string.IsNullOrWhiteSpace(ActiveProfileName)
            ? $"Canli_ID{UnitId}"
            : ActiveProfileName.Trim();

        BackupName = $"{SanitizeFileName(baseName)}_{DateTime.Now:yyyyMMdd_HHmm}";
        BackupNotes = IsEnglish
            ? $"Captured from Live Monitor ({ActiveProfileName}, {SelectedConnectionSummaryText}, Slave ID={UnitId})"
            : $"Canlı İzleme ekranından alındı ({ActiveProfileName}, {SelectedConnectionSummaryText}, Slave ID={UnitId})";
        _backupCurrentSourceKind = "LiveMonitor";
        _backupCurrentDeviceName = ActiveProfileName;
        _backupCurrentProfileId = _activeProfile?.ProfileId ?? SanitizeFileName(baseName.ToLowerInvariant());

        ClearAndPopulateBackupRows(RegisterRows.Select(r => new BackupRowViewModel
        {
            Id = r.Id,
            Name = r.Name,
            Area = r.Area,
            FunctionCode = RegisterDefinition.GetEffectiveReadFunctionCode(r.Area, r.Definition.FunctionCode),
            WriteFunctionCode = RegisterDefinition.GetEffectiveWriteFunctionCode(r.Area, r.Definition.WriteFunctionCode, r.Definition.Access, r.Definition.Length),
            Address = r.ZeroBasedAddress,
            Length = Math.Max((ushort)1, r.Definition.Length),
            DataType = r.DataType,
            ByteOrder = r.ByteOrder,
            Scale = r.Scale,
            Offset = r.Offset,
            Unit = r.Unit,
            Access = r.Definition.Access,
            RawRegisters = r.LastRawRegisters.ToArray(),
            RawCoil = r.LastRawCoil,
            DisplayValue = r.DisplayValue,
            RawHexDisplay = r.RawDisplay,
            IsSelected = r.CanWrite,
            RestoreStatus = r.LastRawRegisters.Length > 0 || r.LastRawCoil.HasValue
                ? (IsEnglish ? "Value Captured" : "Değer Alındı")
                : (IsEnglish ? "Not Read Yet (Click 'Read Live')" : "Henüz Okunmadı ('Cihazdan Oku' tıklayın)")
        }));

        int capturedCount = BackupRows.Count(r => r.HasCapturedValue);
        BackupSourceSummary = IsEnglish
            ? $"Source: Live Monitor — {ActiveProfileName} ({BackupRows.Count} rows, {capturedCount} with values, {BackupWritableCount} writable)"
            : $"Kaynak: Canlı İzleme — {ActiveProfileName} ({BackupRows.Count} kayıt, {capturedCount} değer okunmuş, {BackupWritableCount} yazılabilir)";
        BackupStatusText = capturedCount == 0
            ? (IsEnglish
                ? "Loaded Live Monitor map. Click '🔄 Read Live Values from Device' before saving backup so current device values are captured."
                : "Canlı İzleme listesi yüklendi. Güncel değerleri yakalamak için yedeklemeden önce '🔄 Bağlı Cihazdan Güncel Değerleri Oku' butonuna basın.")
            : (IsEnglish
                ? $"✓ Loaded {BackupRows.Count} Live Monitor registers ({capturedCount} values ready). Select rows and click Backup."
                : $"✓ Canlı İzleme'den {BackupRows.Count} kayıt yüklendi ({capturedCount} değer hazır). İstediğiniz satırları seçip yedekleyebilirsiniz.");
    }

    [RelayCommand]
    private async Task ReadLiveValuesForBackupAsync()
    {
        if (_transport is null || !IsConnected)
        {
            MessageBox.Show(
                IsEnglish ? "Please connect to the device first on the Connection tab." : "Lütfen önce '🔌 Bağlantı' sekmesinden cihaza bağlanın.",
                IsEnglish ? "Backup / Restore" : "Yedekle / Geri Yükle",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        if (BackupRows.Count == 0)
            LoadLiveMonitorToBackup();

        if (BackupRows.Count == 0 || IsBackupRestoreBusy)
            return;

        _backupCts = new CancellationTokenSource();
        CancellationToken ct = _backupCts.Token;
        IsBackupRestoreBusy = true;
        BackupProgressPercent = 0;

        int total = BackupRows.Count;
        int ok = 0;
        int fail = 0;

        try
        {
            for (int i = 0; i < total; i++)
            {
                ct.ThrowIfCancellationRequested();
                BackupRowViewModel row = BackupRows[i];
                try
                {
                    if (row.Area is ModbusArea.Coil or ModbusArea.DiscreteInput)
                    {
                        bool[] bits = row.Area == ModbusArea.Coil
                            ? await _transport.ReadCoilsAsync(UnitId, row.Address, 1, ct).ConfigureAwait(false)
                            : await _transport.ReadDiscreteInputsAsync(UnitId, row.Address, 1, ct).ConfigureAwait(false);
                        bool val = bits.Length > 0 && bits[0];
                        RunOnUi(() =>
                        {
                            row.RawCoil = val;
                            row.RawRegisters = Array.Empty<ushort>();
                            row.DisplayValue = val ? "1 (ON)" : "0 (OFF)";
                            row.RawHexDisplay = val ? "0x01" : "0x00";
                            row.RestoreStatus = IsEnglish ? "✓ Read OK" : "✓ Okundu";
                        });
                    }
                    else
                    {
                        ushort len = Math.Max((ushort)1, row.Length);
                        ushort[] regs = row.Area == ModbusArea.InputRegister
                            ? await _transport.ReadInputRegistersAsync(UnitId, row.Address, len, ct).ConfigureAwait(false)
                            : await _transport.ReadHoldingRegistersAsync(UnitId, row.Address, len, ct).ConfigureAwait(false);

                        var tempDef = new RegisterDefinition
                        {
                            Id = row.Id,
                            Name = row.Name,
                            Area = row.Area,
                            FunctionCode = row.FunctionCode,
                            Address = row.Address,
                            Length = len,
                            DataType = row.DataType,
                            ByteOrder = row.ByteOrder,
                            Scale = row.Scale,
                            Offset = row.Offset,
                            Unit = row.Unit,
                            Access = row.Access
                        };
                        PollResult decoded = DataDecoder.DecodeRegister(tempDef, regs);

                        RunOnUi(() =>
                        {
                            row.RawRegisters = regs.ToArray();
                            row.RawCoil = null;
                            row.DisplayValue = decoded.IsSuccess ? decoded.DisplayValue : string.Join(" ", regs);
                            row.RawHexDisplay = string.Join(" ", regs.Select(r => $"0x{r:X4}"));
                            row.RestoreStatus = IsEnglish ? "✓ Read OK" : "✓ Okundu";
                        });
                    }
                    ok++;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    fail++;
                    RunOnUi(() => row.RestoreStatus = $"✕ {ex.Message}");
                }

                int done = i + 1;
                RunOnUi(() =>
                {
                    BackupProgressPercent = total > 0 ? (double)done / total * 100.0 : 100.0;
                    BackupStatusText = IsEnglish
                        ? $"Reading live values ({done}/{total}) — OK: {ok}, Failed: {fail}"
                        : $"Cihazdan güncel değerler okunuyor ({done}/{total}) — Başarılı: {ok}, Hata: {fail}";
                });
            }

            RunOnUi(() =>
            {
                BackupStatusText = IsEnglish
                    ? $"✓ Live read complete: {ok} registers read successfully, {fail} errors. Ready to save backup!"
                    : $"✓ Güncel değerler okundu: {ok} başarılı, {fail} hata. Şimdi yedek alabilirsiniz!";
            });
        }
        catch (OperationCanceledException)
        {
            RunOnUi(() => BackupStatusText = IsEnglish ? "Live read cancelled." : "Okuma işlemi iptal edildi.");
        }
        finally
        {
            RunOnUi(() => IsBackupRestoreBusy = false);
            _backupCts?.Dispose();
            _backupCts = null;
        }
    }

    [RelayCommand]
    private void SelectAllBackupRows()
    {
        foreach (BackupRowViewModel r in BackupRows)
            r.IsSelected = true;
        UpdateBackupSelectionCounts();
    }

    [RelayCommand]
    private void UnselectAllBackupRows()
    {
        foreach (BackupRowViewModel r in BackupRows)
            r.IsSelected = false;
        UpdateBackupSelectionCounts();
    }

    [RelayCommand]
    private void SelectWritableBackupRows()
    {
        foreach (BackupRowViewModel r in BackupRows)
            r.IsSelected = r.CanWrite;
        UpdateBackupSelectionCounts();
    }

    [RelayCommand]
    private Task SaveSelectedBackupAsync() => SaveBackupToLibraryAsync(selectedOnly: true);

    [RelayCommand]
    private Task SaveAllBackupAsync() => SaveBackupToLibraryAsync(selectedOnly: false);

    private async Task SaveBackupToLibraryAsync(bool selectedOnly)
    {
        if (!TryBuildBackupFile(selectedOnly, out DeviceBackupFile? backup, out string error))
        {
            BackupStatusText = error;
            MessageBox.Show(error, IsEnglish ? "Backup Validation" : "Yedekleme Uyarısı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            Directory.CreateDirectory(BackupsDirectory);
            string safeName = SanitizeFileName(backup!.BackupName);
            string fileName = safeName.EndsWith(".backup.json", StringComparison.OrdinalIgnoreCase)
                ? safeName
                : $"{safeName}.backup.json";
            string fullPath = Path.Combine(BackupsDirectory, fileName);

            string json = JsonSerializer.Serialize(backup, BackupJsonOptions);
            await File.WriteAllTextAsync(fullPath, json, Encoding.UTF8);

            RefreshSavedBackups();
            _suppressBackupSelectionLoad = true;
            try
            {
                SelectedSavedBackup = SavedBackups.FirstOrDefault(b => b.FilePath.Equals(fullPath, StringComparison.OrdinalIgnoreCase));
            }
            finally
            {
                _suppressBackupSelectionLoad = false;
            }

            BackupStatusText = IsEnglish
                ? $"✓ Backup '{backup.BackupName}' saved ({backup.Entries.Count} items) -> {fullPath}"
                : $"✓ '{backup.BackupName}' yedeği kaydedildi ({backup.Entries.Count} kayıt) -> {fullPath}";
            AddSystemLog(BackupStatusText);
        }
        catch (Exception ex)
        {
            BackupStatusText = $"Yedek kaydetme hatası: {ex.Message}";
            MessageBox.Show(ex.Message, IsEnglish ? "Backup Error" : "Yedekleme Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public async Task SaveBackupToCustomPathAsync(string filePath, bool selectedOnly)
    {
        if (!TryBuildBackupFile(selectedOnly, out DeviceBackupFile? backup, out string error))
        {
            BackupStatusText = error;
            MessageBox.Show(error, IsEnglish ? "Backup Validation" : "Yedekleme Uyarısı", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        string? dir = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);

        string json = JsonSerializer.Serialize(backup!, BackupJsonOptions);
        await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
        RefreshSavedBackups();

        BackupStatusText = IsEnglish
            ? $"✓ Backup '{backup!.BackupName}' exported ({backup.Entries.Count} items) -> {filePath}"
            : $"✓ '{backup!.BackupName}' yedeği dışa aktarıldı ({backup.Entries.Count} kayıt) -> {filePath}";
        AddSystemLog(BackupStatusText);
    }

    private bool TryBuildBackupFile(bool selectedOnly, out DeviceBackupFile? backup, out string error)
    {
        backup = null;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(BackupName))
        {
            error = IsEnglish ? "Please enter a Backup Name." : "Lütfen bir Yedek Adı (Backup Name) girin.";
            return false;
        }

        List<BackupRowViewModel> targetRows = selectedOnly
            ? BackupRows.Where(r => r.IsSelected).ToList()
            : BackupRows.ToList();

        if (targetRows.Count == 0)
        {
            error = selectedOnly
                ? (IsEnglish ? "No rows selected for backup. Check at least one row or click 'Backup All'." : "Yedeklemek için seçili satır yok. En az bir satır işaretleyin veya 'Tümünü Yedekle' butonunu kullanın.")
                : (IsEnglish ? "Backup list is empty. Load registers from Discovery Auto-Scan or Live Monitor first." : "Yedek listesi boş. Önce Cihaz Keşfi veya Canlı İzleme'den verileri yükleyin.");
            return false;
        }

        backup = new DeviceBackupFile
        {
            SchemaVersion = "1.0",
            BackupName = BackupName.Trim(),
            CreatedAt = DateTimeOffset.Now,
            DeviceName = string.IsNullOrWhiteSpace(_backupCurrentDeviceName) ? ActiveProfileName : _backupCurrentDeviceName,
            ProfileId = _backupCurrentProfileId,
            Source = _backupCurrentSourceKind,
            UnitId = UnitId,
            ConnectionSummary = SelectedConnectionSummaryText,
            Notes = BackupNotes?.Trim() ?? string.Empty,
            Entries = targetRows.Select(r => r.ToRecord()).ToList()
        };

        return true;
    }

    [RelayCommand]
    private void RefreshSavedBackups()
    {
        _suppressBackupSelectionLoad = true;
        try
        {
            string? prevPath = SelectedSavedBackup?.FilePath;
            SavedBackups.Clear();

            if (!Directory.Exists(BackupsDirectory))
                return;

            var entries = new List<BackupCatalogEntry>();
            foreach (string file in Directory.EnumerateFiles(BackupsDirectory, "*.json"))
            {
                try
                {
                    string json = File.ReadAllText(file, Encoding.UTF8);
                    DeviceBackupFile? b = JsonSerializer.Deserialize<DeviceBackupFile>(json, BackupJsonOptions);
                    if (b is null || b.Entries is null)
                        continue;

                    string name = string.IsNullOrWhiteSpace(b.BackupName) ? Path.GetFileNameWithoutExtension(file) : b.BackupName;
                    string display = $"{name} ({b.Entries.Count} Reg • {b.CreatedAt.ToLocalTime():dd.MM.yyyy HH:mm})";
                    entries.Add(new BackupCatalogEntry(file, name, display, b.CreatedAt, b.Entries.Count, b.Source));
                }
                catch
                {
                }
            }

            foreach (BackupCatalogEntry entry in entries.OrderByDescending(e => e.CreatedAt))
                SavedBackups.Add(entry);

            if (!string.IsNullOrWhiteSpace(prevPath))
                SelectedSavedBackup = SavedBackups.FirstOrDefault(e => e.FilePath.Equals(prevPath, StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _suppressBackupSelectionLoad = false;
        }
    }

    public async Task LoadBackupFromPathAsync(string filePath)
    {
        try
        {
            string json = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
            DeviceBackupFile? backup = JsonSerializer.Deserialize<DeviceBackupFile>(json, BackupJsonOptions);
            if (backup is null || backup.Entries.Count == 0)
            {
                BackupStatusText = IsEnglish ? "Invalid or empty backup file." : "Geçersiz veya boş yedek dosyası.";
                return;
            }

            RunOnUi(() =>
            {
                BackupName = backup.BackupName;
                BackupNotes = backup.Notes;
                _backupCurrentSourceKind = backup.Source;
                _backupCurrentDeviceName = backup.DeviceName;
                _backupCurrentProfileId = backup.ProfileId;

                ClearAndPopulateBackupRows(backup.Entries.Select(BackupRowViewModel.FromRecord));

                BackupSourceSummary = IsEnglish
                    ? $"Loaded Backup File: {backup.BackupName} ({backup.CreatedAt.ToLocalTime():yyyy-MM-dd HH:mm} • {backup.Entries.Count} items, {BackupWritableCount} writable)"
                    : $"Yüklü Yedek Dosyası: {backup.BackupName} ({backup.CreatedAt.ToLocalTime():dd.MM.yyyy HH:mm} • {backup.Entries.Count} kayıt, {BackupWritableCount} yazılabilir)";
                BackupStatusText = IsEnglish
                    ? $"✓ Loaded '{backup.BackupName}'. Check/uncheck registers to choose what to restore, then click '⚡ Restore Selected to Device'."
                    : $"✓ '{backup.BackupName}' yedeği yüklendi. Cihaza yüklemek istediğiniz satırları seçip '⚡ Seçilenleri Cihaza Yükle (Restore)' butonuna tıklayın.";
            });
            AddSystemLog($"Yedek dosyası yüklendi: {filePath} ({backup.Entries.Count} kayıt)");
        }
        catch (Exception ex)
        {
            BackupStatusText = $"Yedek yükleme hatası: {ex.Message}";
            MessageBox.Show(ex.Message, IsEnglish ? "Backup Load Error" : "Yedek Açma Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    [RelayCommand]
    private Task RestoreSelectedToDeviceAsync() => RestoreBackupCoreAsync(selectedOnly: true);

    [RelayCommand]
    private Task RestoreAllWritableToDeviceAsync() => RestoreBackupCoreAsync(selectedOnly: false);

    private async Task RestoreBackupCoreAsync(bool selectedOnly)
    {
        if (_transport is null || !IsConnected)
        {
            MessageBox.Show(
                IsEnglish ? "Please connect to the target device first on the Connection tab." : "Lütfen önce '🔌 Bağlantı' sekmesinden hedef cihaza bağlanın.",
                IsEnglish ? "Restore to Device" : "Cihaza Geri Yükle (Restore)",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
            return;
        }

        if (IsBackupRestoreBusy)
            return;

        List<BackupRowViewModel> candidates = selectedOnly
            ? BackupRows.Where(r => r.IsSelected).ToList()
            : BackupRows.ToList();

        List<BackupRowViewModel> writableTargets = candidates
            .Where(r => r.CanWrite && r.HasCapturedValue)
            .ToList();

        if (writableTargets.Count == 0)
        {
            MessageBox.Show(
                IsEnglish
                    ? "No writable registers with valid backup values were selected to restore."
                    : "Cihaza yazılacak geçerli değere sahip yazılabilir (R/W) kayıt bulunamadı. Lütfen yazılabilir satırları işaretleyin ve değerlerin dolu olduğundan emin olun.",
                IsEnglish ? "Restore Warning" : "Restore Uyarısı",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        string confirmMsg = IsEnglish
            ? $"You are about to write {writableTargets.Count} register(s) from '{BackupName}' to the connected device (Unit ID = {UnitId}, {SelectedConnectionSummaryText}).\n\nDo you want to proceed?"
            : $"'{BackupName}' yedeğinden toplam {writableTargets.Count} adet yazılabilir (Holding/Coil) parametre bağlı cihaza (Slave ID = {UnitId}, {SelectedConnectionSummaryText}) YAZILACAKTIR.\n\nDevam etmek istiyor musunuz?";

        if (MessageBox.Show(confirmMsg, IsEnglish ? "Confirm Device Restore" : "Cihaza Geri Yükleme Onayı", MessageBoxButton.YesNo, MessageBoxImage.Question) != MessageBoxResult.Yes)
            return;

        _backupCts = new CancellationTokenSource();
        CancellationToken ct = _backupCts.Token;
        IsBackupRestoreBusy = true;
        BackupProgressPercent = 0;

        int total = candidates.Count;
        int written = 0;
        int skipped = 0;
        int failed = 0;

        try
        {
            for (int i = 0; i < total; i++)
            {
                ct.ThrowIfCancellationRequested();
                BackupRowViewModel row = candidates[i];

                if (!row.CanWrite)
                {
                    skipped++;
                    RunOnUi(() => row.RestoreStatus = IsEnglish ? "⏭ Skipped (Read-Only)" : "⏭ Atlandı (Salt Okunur)");
                }
                else if (!row.HasCapturedValue)
                {
                    skipped++;
                    RunOnUi(() => row.RestoreStatus = IsEnglish ? "⏭ Skipped (No Value)" : "⏭ Atlandı (Değer Yok)");
                }
                else
                {
                    try
                    {
                        await WriteBackupRowAsync(_transport, UnitId, row, ct).ConfigureAwait(false);
                        written++;
                        RunOnUi(() => row.RestoreStatus = IsEnglish ? "✓ Restored" : "✓ Cihaza Yüklendi");
                    }
                    catch (Exception ex) when (ex is not OperationCanceledException)
                    {
                        failed++;
                        RunOnUi(() => row.RestoreStatus = $"✕ {ex.Message}");
                    }
                }

                int done = i + 1;
                RunOnUi(() =>
                {
                    BackupProgressPercent = total > 0 ? (double)done / total * 100.0 : 100.0;
                    BackupStatusText = IsEnglish
                        ? $"Restoring ({done}/{total}) — Written: {written}, Skipped: {skipped}, Failed: {failed}"
                        : $"Cihaza yükleniyor ({done}/{total}) — Yazılan: {written}, Atlanan: {skipped}, Hata: {failed}";
                });
            }

            string summary = IsEnglish
                ? $"✓ Restore finished: {written} written, {skipped} skipped (RO/empty), {failed} failed."
                : $"✓ Geri yükleme tamamlandı: {written} parametre cihaza yüklendi, {skipped} atlandı (RO/boş), {failed} hata.";
            RunOnUi(() => BackupStatusText = summary);
            AddSystemLog(summary);
        }
        catch (OperationCanceledException)
        {
            RunOnUi(() => BackupStatusText = IsEnglish
                ? $"Restore stopped. Written so far: {written}, Failed: {failed}"
                : $"Geri yükleme durduruldu. Şimdiye kadar yazılan: {written}, Hata: {failed}");
        }
        finally
        {
            RunOnUi(() => IsBackupRestoreBusy = false);
            _backupCts?.Dispose();
            _backupCts = null;
        }
    }

    public static async Task WriteBackupRowAsync(IModbusTransport transport, byte unitId, BackupRowViewModel row, CancellationToken ct)
    {
        if (row.Area == ModbusArea.Coil)
        {
            await transport.WriteSingleCoilAsync(unitId, row.Address, row.RawCoil == true, ct).ConfigureAwait(false);
            return;
        }

        if (row.RawRegisters.Length == 1 && row.WriteFunctionCode != 16)
            await transport.WriteSingleRegisterAsync(unitId, row.Address, row.RawRegisters[0], ct).ConfigureAwait(false);
        else
            await transport.WriteMultipleRegistersAsync(unitId, row.Address, row.RawRegisters, ct).ConfigureAwait(false);
    }

    [RelayCommand]
    private void CancelBackupRestore() => _backupCts?.Cancel();

    private void ClearAndPopulateBackupRows(IEnumerable<BackupRowViewModel> rows)
    {
        BackupRows.Clear();
        foreach (BackupRowViewModel row in rows)
        {
            row.SelectionChanged += _ => UpdateBackupSelectionCounts();
            BackupRows.Add(row);
        }
        UpdateBackupSelectionCounts();
    }

    private void UpdateBackupSelectionCounts()
    {
        BackupSelectedCount = BackupRows.Count(r => r.IsSelected);
        BackupWritableCount = BackupRows.Count(r => r.CanWrite);
    }

    [RelayCommand]
    private void OpenAutoDeviceDiscovery() => SelectedTabIndex = 1;

    [RelayCommand]
    private void SelectAllBauds()
    {
        ScanBaud1200 = true;
        ScanBaud2400 = true;
        ScanBaud4800 = true;
        ScanBaud9600 = true;
        ScanBaud19200 = true;
        ScanBaud38400 = true;
        ScanBaud57600 = true;
        ScanBaud115200 = true;
    }

    [RelayCommand]
    private void SelectCommonBauds()
    {
        ScanBaud1200 = false;
        ScanBaud2400 = false;
        ScanBaud4800 = false;
        ScanBaud9600 = true;
        ScanBaud19200 = true;
        ScanBaud38400 = true;
        ScanBaud57600 = false;
        ScanBaud115200 = true;
    }

    [RelayCommand]
    private void SelectAllFramings()
    {
        ScanDataBits8 = true;
        ScanDataBits7 = false;
        ScanParityNone = true;
        ScanParityEven = true;
        ScanParityOdd = true;
        ScanStopBits1 = true;
        ScanStopBits2 = true;
    }

    [RelayCommand]
    private void SelectStandardFramings()
    {
        ScanDataBits8 = true;
        ScanDataBits7 = false;
        ScanParityNone = true;
        ScanParityEven = true;
        ScanParityOdd = false;
        ScanStopBits1 = true;
        ScanStopBits2 = false;
    }

    [RelayCommand]
    private void UseLocalSubnetForDiscovery()
    {
        (string start, string end) = ConnectionAutoDiscoverer.SuggestLocalSubnetRange();
        DiscoveryStartIp = start;
        DiscoveryEndIp = end;
    }

    [RelayCommand]
    private void UseLocalhostForDiscovery()
    {
        DiscoveryStartIp = "127.0.0.1";
        DiscoveryEndIp = "127.0.0.1";
        DiscoveryPortsText = $"{SimulatorPort}, 502, 5502";
    }

    [RelayCommand]
    private async Task StartDeviceDiscoveryAsync()
    {
        if (IsDiscoveringDevices)
            return;

        _discoveryCts = new CancellationTokenSource();
        CancellationToken ct = _discoveryCts.Token;
        IsDiscoveringDevices = true;
        DiscoveredDevices.Clear();
        DiscoveryProgressPercent = 0;

        var progress = new Progress<ConnectionDiscoveryProgress>(p =>
        {
            if (!IsDiscoveringDevices || ct.IsCancellationRequested)
                return;

            DiscoveryProgressPercent = p.TotalSteps > 0 ? Math.Min(100.0, (double)p.CompletedSteps / p.TotalSteps * 100.0) : 100.0;
            DiscoveryProgressText = $"({p.CompletedSteps}/{p.TotalSteps}) {p.CurrentTarget}";
            if (p.FoundDevice is not null)
                DiscoveredDevices.Add(p.FoundDevice);
        });

        try
        {
            if (SelectedDiscoveryMode.StartsWith("Seri", StringComparison.OrdinalIgnoreCase) ||
                SelectedDiscoveryMode.StartsWith("Serial", StringComparison.OrdinalIgnoreCase))
            {
                bool isAllPorts = SelectedDiscoveryComPort is "Tüm COM Portları" or "All COM Ports";
                IReadOnlyList<string> ports = isAllPorts
                    ? AvailableComPorts.ToList()
                    : [SelectedDiscoveryComPort];

                if (ports.Count == 0)
                {
                    DiscoveryProgressText = IsEnglish
                        ? "No active COM ports found on the system."
                        : "Sistemde açık/tanımlı COM port bulunamadı.";
                    return;
                }

                var bauds = new List<int>();
                if (ScanBaud1200) bauds.Add(1200);
                if (ScanBaud2400) bauds.Add(2400);
                if (ScanBaud4800) bauds.Add(4800);
                if (ScanBaud9600) bauds.Add(9600);
                if (ScanBaud19200) bauds.Add(19200);
                if (ScanBaud38400) bauds.Add(38400);
                if (ScanBaud57600) bauds.Add(57600);
                if (ScanBaud115200) bauds.Add(115200);

                var dataBitsList = new List<int>();
                if (ScanDataBits8) dataBitsList.Add(8);
                if (ScanDataBits7) dataBitsList.Add(7);

                var parities = new List<ModbusParity>();
                if (ScanParityNone) parities.Add(ModbusParity.None);
                if (ScanParityEven) parities.Add(ModbusParity.Even);
                if (ScanParityOdd) parities.Add(ModbusParity.Odd);

                var stopBitsList = new List<ModbusStopBits>();
                if (ScanStopBits1) stopBitsList.Add(ModbusStopBits.One);
                if (ScanStopBits2) stopBitsList.Add(ModbusStopBits.Two);

                var framings = new List<(int, ModbusParity, ModbusStopBits)>();
                foreach (int db in dataBitsList)
                {
                    foreach (ModbusParity par in parities)
                    {
                        foreach (ModbusStopBits sb in stopBitsList)
                        {
                            framings.Add((db, par, sb));
                        }
                    }
                }

                if (bauds.Count == 0 || framings.Count == 0)
                {
                    DiscoveryProgressText = IsEnglish
                        ? "Please select at least one Baud rate, Data bit, Parity, and Stop bit option."
                        : "Lütfen en az bir Baud hızı, Data biti, Eşlik (Parity) ve Stop biti seçin.";
                    return;
                }

                var req = new SerialDiscoveryRequest
                {
                    TransportKind = DiscoverySerialTransport,
                    PortNames = ports,
                    BaudRates = bauds,
                    Framings = framings,
                    StartUnitId = DiscoveryStartUnitId,
                    EndUnitId = DiscoveryEndUnitId,
                    ProbeAddress = DiscoveryProbeAddress,
                    TimeoutMs = DiscoveryTimeoutMs,
                    StopOnFirstMatch = DiscoveryStopOnFirst
                };

                await Task.Run(() => _connectionDiscoverer.DiscoverSerialAsync(req, progress, ct), ct);
            }
            else
            {
                int[] ports = DiscoveryPortsText
                    .Split([',', ';', ' '], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .Select(s => int.TryParse(s, out int p) ? p : -1)
                    .Where(p => p is >= 1 and <= 65535)
                    .Distinct()
                    .ToArray();

                if (ports.Length == 0)
                    ports = [502];

                var req = new TcpDiscoveryRequest
                {
                    TransportKind = DiscoveryTcpTransport,
                    StartIp = DiscoveryStartIp,
                    EndIp = DiscoveryEndIp,
                    Ports = ports,
                    StartUnitId = DiscoveryStartUnitId,
                    EndUnitId = DiscoveryEndUnitId,
                    ProbeAddress = DiscoveryProbeAddress,
                    TimeoutMs = DiscoveryTimeoutMs,
                    StopOnFirstMatch = DiscoveryStopOnFirst
                };

                await Task.Run(() => _connectionDiscoverer.DiscoverTcpAsync(req, progress, ct), ct);
            }

            DiscoveryProgressPercent = 100;
            DiscoveryProgressText = IsEnglish
                ? $"Scan completed. Found devices: {DiscoveredDevices.Count}"
                : $"Tarama tamamlandı. Bulunan cihaz sayısı: {DiscoveredDevices.Count}";
            AddSystemLog(DiscoveryProgressText);
        }
        catch (OperationCanceledException)
        {
            DiscoveryProgressText = IsEnglish
                ? $"Scan stopped. Found devices: {DiscoveredDevices.Count}"
                : $"Tarama durduruldu. Bulunan cihaz sayısı: {DiscoveredDevices.Count}";
            AddSystemLog(DiscoveryProgressText);
        }
        catch (Exception ex)
        {
            DiscoveryProgressText = IsEnglish
                ? $"Scan error: {ex.Message}"
                : $"Tarama hatası: {ex.Message}";
            AddSystemLog(DiscoveryProgressText);
        }
        finally
        {
            IsDiscoveringDevices = false;
            _discoveryCts?.Dispose();
            _discoveryCts = null;
        }
    }

    [RelayCommand]
    private void CancelDeviceDiscovery()
    {
        if (_discoveryCts is not null && !_discoveryCts.IsCancellationRequested)
        {
            DiscoveryProgressText = IsEnglish
                ? $"Stopping scan... Found devices: {DiscoveredDevices.Count}"
                : $"Tarama durduruluyor... Bulunan cihaz sayısı: {DiscoveredDevices.Count}";
            _discoveryCts.Cancel();
        }
    }

    [RelayCommand]
    private async Task ConnectToDiscoveredDeviceAsync(DiscoveredDeviceEntry? entry)
    {
        if (entry is null)
            return;

        ModbusConnectionOptions o = entry.Options;
        SelectedTransport = o.TransportKind;
        Host = o.Host;
        Port = o.Port;
        SelectedComPort = o.PortName;
        BaudRate = o.BaudRate;
        DataBits = o.DataBits;
        SelectedParity = o.Parity;
        SelectedStopBits = o.StopBits;
        UnitId = o.UnitId;
        TimeoutMs = o.TimeoutMs;
        RetryCount = o.RetryCount;
        AutoReconnect = o.AutoReconnect;

        SelectedTabIndex = 2; // TabLiveMonitor
        await ConnectAsync();
    }

    [RelayCommand]
    private async Task ToggleLoggingAsync()
    {
        try
        {
            if (IsLogging)
            {
                await _dataLogger.StopAsync();
                IsLogging = false;
                AddSystemLog("Veri kaydı durduruldu.");
            }
            else
            {
                string? csv = EnableCsvLog ? CsvLogPath : null;
                string? db = EnableSqliteLog ? SqliteLogPath : null;
                if (csv is null && db is null)
                {
                    MessageBox.Show("CSV veya SQLite seçeneklerinden en az birini seçin.", "Veri Kaydı", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                await _dataLogger.StartAsync(csv, db);
                IsLogging = true;
                AddSystemLog($"Veri kaydı başlatıldı (CSV: {csv ?? "-"}, SQLite: {db ?? "-"}).");
            }
        }
        catch (Exception ex)
        {
            AddSystemLog($"Veri kaydı hatası: {ex.Message}");
        }
    }

    [RelayCommand]
    private void ClearSniffer()
    {
        _allSnifferFrames.Clear();
        FilteredSnifferFrames.Clear();
    }

    public async Task ExportSnifferAsync(string filePath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("ZamanDamgası;Yön;Protokol;UnitId;Başlık;PDU;Sağlama;HamHex;Özet");
        foreach (RawFrameRecord f in FilteredSnifferFrames)
        {
            sb.AppendLine($"{f.TimestampFormatted};{f.DirectionText};{f.TransportKind};{f.UnitId};{f.HeaderHex};{f.PduHex};{f.ChecksumHex};{f.HexString};{f.Summary}");
        }
        await File.WriteAllTextAsync(filePath, sb.ToString(), new UTF8Encoding(true));
        AddSystemLog($"Hex Sniffer çıktısı aktarıldı: {filePath}");
    }

    [RelayCommand]
    private void ClearAlarms()
    {
        AlarmHistory.Clear();
        _alarmManager.Reset();
        ActiveAlarmCount = 0;
    }

    [RelayCommand]
    private void ClearTrend() => TrendCleared?.Invoke();

    // ==================== RS-232 COMMANDS & HANDLERS ====================
    [RelayCommand]
    private void OpenRs232()
    {
        try
        {
            _rs232Service.Open(
                Rs232ComPort,
                Rs232BaudRate,
                Rs232DataBits,
                Rs232Parity,
                Rs232StopBits,
                Rs232Handshake,
                Rs232DtrEnable,
                Rs232RtsEnable);
            Rs232TerminalPaused = false;
        }
        catch (Exception ex)
        {
            IsRs232Open = false;
            Rs232StatusText = IsEnglish ? "RS-232 Error" : "RS-232 Hatası";
            AddSystemLog($"RS-232 port açma hatası ({Rs232ComPort}): {ex.Message}");
            MessageBox.Show(ex.Message, IsEnglish ? "RS-232 Port Error" : "RS-232 Port Hatası", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    [RelayCommand]
    private void StartRs232Monitoring()
    {
        if (!IsRs232Open)
            OpenRs232();

        if (IsRs232Open)
            Rs232TerminalPaused = false;
    }

    [RelayCommand]
    private void StopRs232Monitoring()
    {
        Rs232TerminalPaused = true;
        StopRs232AutoSendLoop();
        Rs232AutoSendEnabled = false;
    }

    [RelayCommand]
    private void CloseRs232()
    {
        StopRs232AutoSendLoop();
        Rs232AutoSendEnabled = false;
        _rs232Service.Close();
    }

    [RelayCommand]
    private void OpenRs232AutoBaudTab()
    {
        IsRs232Workspace = true;
        SelectedRs232TabIndex = 2;
    }

    [RelayCommand]
    private void SendRs232()
    {
        try
        {
            if (!IsRs232Open)
                OpenRs232();

            if (!IsRs232Open)
                return;

            _rs232Service.Send(Rs232SendText, Rs232SendAsHex, Rs232LineEnding, Rs232Checksum);
        }
        catch (Exception ex)
        {
            AddSystemLog($"RS-232 gönderim hatası: {ex.Message}");
            MessageBox.Show(ex.Message, IsEnglish ? "RS-232 Send Error" : "RS-232 Gönderim Hatası", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    [RelayCommand]
    private void SendRs232Preset(string? presetCommand)
    {
        if (string.IsNullOrWhiteSpace(presetCommand))
            return;

        Rs232SendAsHex = false;
        Rs232SendText = presetCommand;
        SendRs232();
    }

    [RelayCommand]
    private void ClearRs232Terminal()
    {
        Rs232Frames.Clear();
        Rs232RxCount = 0;
        Rs232TxCount = 0;
        _rs232MinNumeric = null;
        _rs232MaxNumeric = null;
        Rs232LastAsciiLine = "-";
        Rs232LastNumericDisplay = "-";
        Rs232MinMaxDisplay = "Min: -   |   Max: -";
    }

    private void StartRs232AutoSendLoop()
    {
        StopRs232AutoSendLoop();
        _rs232AutoSendCts = new CancellationTokenSource();
        CancellationToken ct = _rs232AutoSendCts.Token;

        _ = Task.Run(async () =>
        {
            while (!ct.IsCancellationRequested && Rs232AutoSendEnabled)
            {
                try
                {
                    if (_rs232Service.IsOpen && !string.IsNullOrEmpty(Rs232SendText))
                    {
                        _rs232Service.Send(Rs232SendText, Rs232SendAsHex, Rs232LineEnding, Rs232Checksum);
                    }
                }
                catch
                {
                }

                int delay = Math.Clamp(Rs232AutoSendIntervalMs, 50, 60000);
                try { await Task.Delay(delay, ct).ConfigureAwait(false); } catch { break; }
            }
        }, ct);
    }

    private void StopRs232AutoSendLoop()
    {
        try { _rs232AutoSendCts?.Cancel(); } catch { }
        try { _rs232AutoSendCts?.Dispose(); } catch { }
        _rs232AutoSendCts = null;
    }

    private void OnRs232FrameCaptured(object? sender, Rs232TerminalFrame frame)
    {
        if (Rs232TerminalPaused)
            return;

        RunOnUi(() =>
        {
            Rs232Frames.Insert(0, frame);
            if (Rs232Frames.Count > 1500)
                Rs232Frames.RemoveAt(Rs232Frames.Count - 1);

            if (frame.Direction == FrameDirection.Tx)
            {
                Rs232TxCount++;
                return;
            }

            Rs232RxCount++;
            Rs232LastAsciiLine = frame.AsciiText;

            if (frame.ExtractedNumber.HasValue)
            {
                double val = frame.ExtractedNumber.Value;
                Rs232LastNumericDisplay = frame.ExtractedNumberDisplay;

                if (!_rs232MinNumeric.HasValue || val < _rs232MinNumeric.Value)
                    _rs232MinNumeric = val;
                if (!_rs232MaxNumeric.HasValue || val > _rs232MaxNumeric.Value)
                    _rs232MaxNumeric = val;

                Rs232MinMaxDisplay = $"Min: {_rs232MinNumeric.Value:0.###}   |   Max: {_rs232MaxNumeric.Value:0.###}";

                if (Rs232PlotToTrend)
                {
                    TrendPointAdded?.Invoke("RS232_STREAM", $"RS-232 ({Rs232ComPort})", frame.Timestamp, val);
                }
            }
        });
    }

    public async Task ExportRs232FramesAsync(string filePath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Zaman;Yön;BaytSayısı;ASCII;HamHex;AyıklananDeğer");
        foreach (Rs232TerminalFrame f in Rs232Frames.Reverse())
        {
            sb.AppendLine($"{f.TimestampFormatted};{f.DirectionText};{f.ByteCount};\"{f.AsciiText.Replace("\"", "\"\"")}\";{f.HexText};{f.ExtractedNumberDisplay}");
        }
        await File.WriteAllTextAsync(filePath, sb.ToString(), new UTF8Encoding(true));
        AddSystemLog($"RS-232 terminal kayıtları dışa aktarıldı: {filePath}");
    }

    [RelayCommand]
    private async Task RunRs232LoopbackTestAsync()
    {
        Rs232LoopbackResultText = IsEnglish
            ? $"Testing Pin 2 (RXD) <-> Pin 3 (TXD) loopback on {Rs232ComPort}..."
            : $"{Rs232ComPort} üzerinde Pin 2 (RXD) <-> Pin 3 (TXD) Loopback testi yapılıyor...";

        var (passed, report) = await _rs232Service.RunLoopbackTestAsync(
            Rs232ComPort,
            Rs232BaudRate,
            Rs232DataBits,
            Rs232Parity,
            Rs232StopBits,
            IsEnglish);

        Rs232LoopbackResultText = report;
        AddSystemLog(report);
    }

    [RelayCommand]
    private void Rs232SelectAllBauds()
    {
        Rs232ScanBaud1200 = true;
        Rs232ScanBaud2400 = true;
        Rs232ScanBaud4800 = true;
        Rs232ScanBaud9600 = true;
        Rs232ScanBaud19200 = true;
        Rs232ScanBaud38400 = true;
        Rs232ScanBaud57600 = true;
        Rs232ScanBaud115200 = true;
    }

    [RelayCommand]
    private void Rs232SelectCommonBauds()
    {
        Rs232ScanBaud1200 = false;
        Rs232ScanBaud2400 = false;
        Rs232ScanBaud4800 = false;
        Rs232ScanBaud9600 = true;
        Rs232ScanBaud19200 = true;
        Rs232ScanBaud38400 = true;
        Rs232ScanBaud57600 = false;
        Rs232ScanBaud115200 = true;
    }

    [RelayCommand]
    private void Rs232SelectAllFramings()
    {
        Rs232ScanDataBits8 = true;
        Rs232ScanDataBits7 = true;
        Rs232ScanParityNone = true;
        Rs232ScanParityEven = true;
        Rs232ScanParityOdd = true;
        Rs232ScanStopBits1 = true;
        Rs232ScanStopBits2 = true;
    }

    [RelayCommand]
    private void Rs232SelectStandardFramings()
    {
        Rs232ScanDataBits8 = true;
        Rs232ScanDataBits7 = false;
        Rs232ScanParityNone = true;
        Rs232ScanParityEven = true;
        Rs232ScanParityOdd = false;
        Rs232ScanStopBits1 = true;
        Rs232ScanStopBits2 = false;
    }

    [RelayCommand]
    private async Task StartRs232AutoBaudAsync()
    {
        if (IsDiscoveringRs232Baud)
            return;

        var bauds = new List<int>();
        if (Rs232ScanBaud1200) bauds.Add(1200);
        if (Rs232ScanBaud2400) bauds.Add(2400);
        if (Rs232ScanBaud4800) bauds.Add(4800);
        if (Rs232ScanBaud9600) bauds.Add(9600);
        if (Rs232ScanBaud19200) bauds.Add(19200);
        if (Rs232ScanBaud38400) bauds.Add(38400);
        if (Rs232ScanBaud57600) bauds.Add(57600);
        if (Rs232ScanBaud115200) bauds.Add(115200);

        var dbList = new List<int>();
        if (Rs232ScanDataBits8) dbList.Add(8);
        if (Rs232ScanDataBits7) dbList.Add(7);

        var parList = new List<ModbusParity>();
        if (Rs232ScanParityNone) parList.Add(ModbusParity.None);
        if (Rs232ScanParityEven) parList.Add(ModbusParity.Even);
        if (Rs232ScanParityOdd) parList.Add(ModbusParity.Odd);

        var sbList = new List<ModbusStopBits>();
        if (Rs232ScanStopBits1) sbList.Add(ModbusStopBits.One);
        if (Rs232ScanStopBits2) sbList.Add(ModbusStopBits.Two);

        var framings = new List<(int, ModbusParity, ModbusStopBits)>();
        foreach (int db in dbList)
            foreach (ModbusParity p in parList)
                foreach (ModbusStopBits sb in sbList)
                    framings.Add((db, p, sb));

        if (bauds.Count == 0 || framings.Count == 0)
        {
            Rs232AutoBaudProgressText = IsEnglish
                ? "Please select at least one Baud rate, Data bit, Parity, and Stop bit."
                : "Lütfen en az bir Baud hızı, Data biti, Eşlik ve Stop biti seçin.";
            return;
        }

        bool isAllPorts = SelectedDiscoveryComPort is "Tüm COM Portları" or "All COM Ports";
        IReadOnlyList<string> ports = isAllPorts ? AvailableComPorts.ToList() : [SelectedDiscoveryComPort];
        if (ports.Count == 0)
            ports = [Rs232ComPort];

        _rs232AutoBaudCts = new CancellationTokenSource();
        CancellationToken ct = _rs232AutoBaudCts.Token;
        IsDiscoveringRs232Baud = true;
        Rs232DiscoveredCandidates.Clear();
        Rs232AutoBaudProgressPercent = 0;

        int modeIdx = GetRs232AutoBaudModeIndex(SelectedRs232AutoBaudMode);
        Rs232AutoBaudScanKind scanKind = modeIdx switch
        {
            1 => Rs232AutoBaudScanKind.PassiveOnly,
            2 => Rs232AutoBaudScanKind.ActiveOnly,
            _ => Rs232AutoBaudScanKind.Both
        };

        var progress = new Progress<Rs232AutoBaudProgress>(p =>
        {
            if (!IsDiscoveringRs232Baud || ct.IsCancellationRequested)
                return;

            Rs232AutoBaudProgressPercent = p.TotalSteps > 0 ? Math.Min(100.0, (double)p.CompletedSteps / p.TotalSteps * 100.0) : 100.0;
            Rs232AutoBaudProgressText = $"({p.CompletedSteps}/{p.TotalSteps}) {p.CurrentTarget}";
            if (p.Candidate is not null)
                Rs232DiscoveredCandidates.Add(p.Candidate);
        });

        try
        {
            await _rs232Service.DiscoverRs232BaudAsync(
                ports,
                bauds,
                framings,
                scanKind,
                Rs232ProbeCommandText,
                Rs232ProbeIsHex,
                Rs232LineEnding,
                Rs232ListenWindowMs,
                Rs232StopOnFirstMatch,
                progress,
                ct);

            Rs232AutoBaudProgressPercent = 100;
            Rs232AutoBaudProgressText = IsEnglish
                ? $"RS-232 scan completed. Matching configurations found: {Rs232DiscoveredCandidates.Count}"
                : $"RS-232 taraması tamamlandı. Bulunan uygun çerçeve sayısı: {Rs232DiscoveredCandidates.Count}";
        }
        catch (OperationCanceledException)
        {
            Rs232AutoBaudProgressText = IsEnglish
                ? $"RS-232 scan stopped. Found: {Rs232DiscoveredCandidates.Count}"
                : $"RS-232 taraması durduruldu. Bulunan: {Rs232DiscoveredCandidates.Count}";
        }
        catch (Exception ex)
        {
            Rs232AutoBaudProgressText = $"RS-232 tarama hatası: {ex.Message}";
        }
        finally
        {
            IsDiscoveringRs232Baud = false;
            _rs232AutoBaudCts?.Dispose();
            _rs232AutoBaudCts = null;
        }
    }

    [RelayCommand]
    private void CancelRs232AutoBaud()
    {
        if (_rs232AutoBaudCts is not null && !_rs232AutoBaudCts.IsCancellationRequested)
        {
            Rs232AutoBaudProgressText = IsEnglish ? "Stopping RS-232 scan..." : "RS-232 taraması durduruluyor...";
            _rs232AutoBaudCts.Cancel();
        }
    }

    private static int GetRs232AutoBaudModeIndex(string? modeText)
    {
        if (string.IsNullOrWhiteSpace(modeText))
            return 0;
        if (modeText.StartsWith("Pasif", StringComparison.OrdinalIgnoreCase) ||
            modeText.StartsWith("Passive", StringComparison.OrdinalIgnoreCase))
            return 1;
        if (modeText.StartsWith("Aktif", StringComparison.OrdinalIgnoreCase) ||
            modeText.StartsWith("Active", StringComparison.OrdinalIgnoreCase))
            return 2;
        return 0;
    }

    [RelayCommand]
    private void ConnectToRs232Candidate(Rs232AutoBaudCandidate? candidate)
    {
        if (candidate is null)
            return;

        Rs232ComPort = candidate.PortName;
        Rs232BaudRate = candidate.BaudRate;
        Rs232DataBits = candidate.DataBits;
        Rs232Parity = candidate.Parity;
        Rs232StopBits = candidate.StopBits;

        SelectedRs232TabIndex = 1;
        OpenRs232();
    }

    // ==================== MANUAL PROFILE BUILDER COMMANDS ====================
    [RelayCommand]
    private void OpenProfileBuilderTab()
    {
        IsRs232Workspace = false;
        SelectedTabIndex = 4;
    }

    [RelayCommand]
    private void NewBuilderProfile()
    {
        BuilderProfileId = "custom-device-v1";
        BuilderDeviceName = IsEnglish ? "New Modbus Device" : "Yeni Modbus Cihazı";
        BuilderVendorName = IsEnglish ? "Custom Vendor" : "Üretici";
        BuilderProductCode = "MODEL-01";
        BuilderRevision = "1.0";
        BuilderDefaultByteOrder = ByteOrder.ABCD;
        BuilderPollIntervalMs = 1000;
        BuilderTimeoutMs = 1000;
        BuilderRetryCount = 2;
        BuilderDescription = IsEnglish
            ? "RS-485 Wiring: Connect A(+) and B(-) terminals | Default Framing: 9600, 8-N-1, Slave ID=1."
            : "RS-485 Bağlantı: A(+) ve B(-) klemensleri | Varsayılan Haberleşme: 9600, 8-N-1, Slave ID=1.";

        BuilderRegisters.Clear();
        ClearBuilderRegisterForm(nextAddress: 0);
        BuilderStatusText = IsEnglish
            ? "New blank profile template initialized. Add registers using the form on the left."
            : "Yeni boş profil şablonu hazırlandı. Soldaki formdan parametre (register) ekleyebilirsiniz.";
    }

    [RelayCommand]
    private void LoadActiveProfileToBuilder()
    {
        if (_activeProfile is null)
        {
            BuilderStatusText = IsEnglish ? "No active profile loaded." : "Yüklü aktif bir profil bulunamadı.";
            return;
        }

        BuilderProfileId = _activeProfile.ProfileId;
        BuilderDeviceName = _activeProfile.DeviceInfo.Name;
        BuilderVendorName = _activeProfile.DeviceInfo.VendorName;
        BuilderProductCode = _activeProfile.DeviceInfo.ProductCode;
        BuilderRevision = _activeProfile.DeviceInfo.Revision;
        BuilderDefaultByteOrder = _activeProfile.Defaults.ByteOrder;
        BuilderPollIntervalMs = _activeProfile.Defaults.PollIntervalMs;
        BuilderTimeoutMs = _activeProfile.Defaults.TimeoutMs;
        BuilderRetryCount = _activeProfile.Defaults.RetryCount;
        BuilderDescription = !string.IsNullOrWhiteSpace(_activeProfile.DeviceInfo.Description)
            ? _activeProfile.DeviceInfo.Description
            : _activeProfile.Notes;

        BuilderRegisters.Clear();
        foreach (RegisterDefinition reg in _activeProfile.Registers)
        {
            BuilderRegisters.Add(ProfileBuilderRegisterItem.FromDefinition(reg));
        }

        SelectedBuilderRegister = BuilderRegisters.FirstOrDefault();
        BuilderStatusText = IsEnglish
            ? $"✓ Loaded active profile '{BuilderDeviceName}' ({BuilderRegisters.Count} registers) into editor."
            : $"✓ Aktif profil '{BuilderDeviceName}' ({BuilderRegisters.Count} kayıt) düzenleyiciye yüklendi.";
    }

    [RelayCommand]
    private void AddBuilderRegister()
    {
        if (!TryBuildRegisterItemFromForm(out ProfileBuilderRegisterItem? item, out string error))
        {
            BuilderStatusText = error;
            MessageBox.Show(error, IsEnglish ? "Invalid Register Input" : "Geçersiz Parametre Girişi", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        BuilderRegisters.Add(item!);
        SelectedBuilderRegister = item;

        ushort nextAddr = (ushort)Math.Min(ushort.MaxValue, item!.Address + Math.Max((ushort)1, item.Length));
        ClearBuilderRegisterForm(nextAddr);

        BuilderStatusText = IsEnglish
            ? $"✓ Added register '{item.Name}' (@{item.Address} / {item.HexAddress}). Total registers: {BuilderRegisters.Count}"
            : $"✓ Parametre eklendi: '{item.Name}' (@{item.Address} / {item.HexAddress}). Toplam kayıt: {BuilderRegisters.Count}";
    }

    [RelayCommand]
    private void UpdateSelectedBuilderRegister()
    {
        if (SelectedBuilderRegister is null)
        {
            BuilderStatusText = IsEnglish
                ? "Please select a register row from the table on the right to update."
                : "Güncellemek için lütfen sağdaki tablodan bir parametre satırı seçin.";
            return;
        }

        if (!TryBuildRegisterItemFromForm(out ProfileBuilderRegisterItem? updated, out string error))
        {
            BuilderStatusText = error;
            MessageBox.Show(error, IsEnglish ? "Invalid Register Input" : "Geçersiz Parametre Girişi", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        int idx = BuilderRegisters.IndexOf(SelectedBuilderRegister);
        if (idx >= 0 && updated is not null)
        {
            BuilderRegisters[idx] = updated;
            SelectedBuilderRegister = updated;
            BuilderStatusText = IsEnglish
                ? $"✓ Updated register '{updated.Name}' (@{updated.Address} / {updated.HexAddress})."
                : $"✓ Parametre güncellendi: '{updated.Name}' (@{updated.Address} / {updated.HexAddress}).";
        }
    }

    [RelayCommand]
    private void DeleteSelectedBuilderRegister()
    {
        if (SelectedBuilderRegister is null)
            return;

        string removedName = SelectedBuilderRegister.Name;
        int idx = BuilderRegisters.IndexOf(SelectedBuilderRegister);
        BuilderRegisters.Remove(SelectedBuilderRegister);

        if (BuilderRegisters.Count > 0)
            SelectedBuilderRegister = BuilderRegisters[Math.Clamp(idx, 0, BuilderRegisters.Count - 1)];
        else
            SelectedBuilderRegister = null;

        BuilderStatusText = IsEnglish
            ? $"🗑 Removed register '{removedName}'. Remaining: {BuilderRegisters.Count}"
            : $"🗑 '{removedName}' silindi. Kalan kayıt: {BuilderRegisters.Count}";
    }

    [RelayCommand]
    private void MoveBuilderRegisterUp()
    {
        if (SelectedBuilderRegister is null)
            return;

        int idx = BuilderRegisters.IndexOf(SelectedBuilderRegister);
        if (idx > 0)
        {
            ProfileBuilderRegisterItem item = SelectedBuilderRegister;
            BuilderRegisters.Move(idx, idx - 1);
            SelectedBuilderRegister = item;
        }
    }

    [RelayCommand]
    private void MoveBuilderRegisterDown()
    {
        if (SelectedBuilderRegister is null)
            return;

        int idx = BuilderRegisters.IndexOf(SelectedBuilderRegister);
        if (idx >= 0 && idx < BuilderRegisters.Count - 1)
        {
            ProfileBuilderRegisterItem item = SelectedBuilderRegister;
            BuilderRegisters.Move(idx, idx + 1);
            SelectedBuilderRegister = item;
        }
    }

    [RelayCommand]
    private async Task SaveBuilderProfileToCatalogAsync()
    {
        if (!TryBuildDeviceProfileFromBuilder(out DeviceProfile? profile, out string error))
        {
            BuilderStatusText = error;
            MessageBox.Show(error, IsEnglish ? "Profile Validation Error" : "Profil Doğrulama Hatası", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            string profilesDir = Path.Combine(AppRootDirectory, "profiles");
            Directory.CreateDirectory(profilesDir);

            string safeFileName = SanitizeFileName(profile!.ProfileId);
            if (!safeFileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
                safeFileName += ".json";

            string fullPath = Path.Combine(profilesDir, safeFileName);
            await _profileRepository.SaveAsync(profile, fullPath);

            // Also save to source profiles folder if running inside workspace
            string workspaceProfilesDir = Path.GetFullPath(Path.Combine(AppRootDirectory, "..", "..", "..", "..", "profiles"));
            if (Directory.Exists(workspaceProfilesDir) && !workspaceProfilesDir.Equals(profilesDir, StringComparison.OrdinalIgnoreCase))
            {
                try { await _profileRepository.SaveAsync(profile, Path.Combine(workspaceProfilesDir, safeFileName)); } catch { }
            }

            _activeProfileFilePath = fullPath;
            ApplyProfile(profile);
            RefreshProfileCatalog();
            SaveUserSettings();

            BuilderStatusText = IsEnglish
                ? $"✓ Profile '{profile.DeviceInfo.Name}' saved to '{fullPath}' ({profile.Registers.Count} registers) and activated!"
                : $"✓ '{profile.DeviceInfo.Name}' profili '{fullPath}' dosyasına kaydedildi ({profile.Registers.Count} kayıt) ve aktif edildi!";
            AddSystemLog(BuilderStatusText);
        }
        catch (Exception ex)
        {
            BuilderStatusText = $"Profil kaydetme hatası: {ex.Message}";
            MessageBox.Show(ex.Message, IsEnglish ? "Save Error" : "Kaydetme Hatası", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    public async Task SaveBuilderProfileToCustomPathAsync(string filePath)
    {
        if (!TryBuildDeviceProfileFromBuilder(out DeviceProfile? profile, out string error))
        {
            BuilderStatusText = error;
            MessageBox.Show(error, IsEnglish ? "Profile Validation Error" : "Profil Doğrulama Hatası", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        await _profileRepository.SaveAsync(profile!, filePath);
        _activeProfileFilePath = filePath;
        ApplyProfile(profile!);
        RefreshProfileCatalog();
        SaveUserSettings();

        BuilderStatusText = IsEnglish
            ? $"✓ Profile saved to '{filePath}' and loaded into Live Monitor."
            : $"✓ Profil '{filePath}' konumuna kaydedildi ve Canlı İzlemeye yüklendi.";
        AddSystemLog(BuilderStatusText);
    }

    private bool TryBuildDeviceProfileFromBuilder(out DeviceProfile? profile, out string error)
    {
        profile = null;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(BuilderDeviceName))
        {
            error = IsEnglish ? "Please enter a Device Name." : "Lütfen Cihaz Adı girin.";
            return false;
        }

        if (BuilderRegisters.Count == 0)
        {
            error = IsEnglish
                ? "Please add at least one register to the profile before saving."
                : "Profili kaydetmeden önce lütfen en az bir parametre (register) ekleyin.";
            return false;
        }

        string profileId = string.IsNullOrWhiteSpace(BuilderProfileId)
            ? SanitizeFileName(BuilderDeviceName.ToLowerInvariant())
            : SanitizeFileName(BuilderProfileId.Trim().ToLowerInvariant());

        BuilderProfileId = profileId;

        var usedIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var regs = new List<RegisterDefinition>(BuilderRegisters.Count);
        for (int i = 0; i < BuilderRegisters.Count; i++)
        {
            RegisterDefinition def = BuilderRegisters[i].ToRegisterDefinition();
            string baseId = string.IsNullOrWhiteSpace(def.Id) ? $"reg_{def.Address}" : def.Id;
            string uniqueId = baseId;
            int suffix = 2;
            while (!usedIds.Add(uniqueId))
            {
                uniqueId = $"{baseId}_{suffix++}";
            }
            def.Id = uniqueId;
            regs.Add(def);
        }

        profile = new DeviceProfile
        {
            SchemaVersion = "1.0",
            ProfileId = profileId,
            DeviceInfo = new DeviceInfoMetadata
            {
                Name = BuilderDeviceName.Trim(),
                VendorName = BuilderVendorName?.Trim() ?? string.Empty,
                ProductCode = BuilderProductCode?.Trim() ?? string.Empty,
                Revision = string.IsNullOrWhiteSpace(BuilderRevision) ? "1.0" : BuilderRevision.Trim(),
                Description = BuilderDescription?.Trim() ?? string.Empty,
                AutoMatchFc43 = true
            },
            Defaults = new ProfileDefaults
            {
                AddressBase = 0,
                ByteOrder = BuilderDefaultByteOrder,
                PollIntervalMs = Math.Max(100, BuilderPollIntervalMs),
                TimeoutMs = Math.Max(50, BuilderTimeoutMs),
                RetryCount = Math.Max(0, BuilderRetryCount)
            },
            Notes = BuilderDescription?.Trim() ?? string.Empty,
            Registers = regs
        };

        return true;
    }

    private bool TryBuildRegisterItemFromForm(out ProfileBuilderRegisterItem? item, out string error)
    {
        item = null;
        error = string.Empty;

        if (string.IsNullOrWhiteSpace(BuilderRegName))
        {
            error = IsEnglish ? "Please enter a Parameter Name." : "Lütfen Parametre Adı girin.";
            return false;
        }

        if (!TryParseBuilderAddress(BuilderRegAddressText, BuilderRegInputIsOneBased, BuilderRegArea, out ushort zeroAddr))
        {
            error = IsEnglish
                ? "Invalid register address. Enter a decimal address (0..65535), 1-based address (40001), or Hex (0x2000)."
                : "Geçersiz adres! Lütfen 0-tabanlı (0..65535), 1-tabanlı (40001) veya Hex (0x2000) formatında geçerli bir adres girin.";
            return false;
        }

        double scale = 1.0;
        if (!string.IsNullOrWhiteSpace(BuilderRegScaleText))
        {
            string normScale = BuilderRegScaleText.Trim().Replace(',', '.');
            if (!double.TryParse(normScale, NumberStyles.Float, CultureInfo.InvariantCulture, out scale) || scale == 0)
            {
                error = IsEnglish ? "Invalid Scale value (cannot be 0)." : "Geçersiz Ölçek (Scale) değeri (0 olamaz).";
                return false;
            }
        }

        double offset = 0.0;
        if (!string.IsNullOrWhiteSpace(BuilderRegOffsetText))
        {
            string normOffset = BuilderRegOffsetText.Trim().Replace(',', '.');
            double.TryParse(normOffset, NumberStyles.Float, CultureInfo.InvariantCulture, out offset);
        }

        double? alarmLow = null;
        if (!string.IsNullOrWhiteSpace(BuilderRegAlarmLowText) &&
            double.TryParse(BuilderRegAlarmLowText.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double al))
        {
            alarmLow = al;
        }

        double? alarmHigh = null;
        if (!string.IsNullOrWhiteSpace(BuilderRegAlarmHighText) &&
            double.TryParse(BuilderRegAlarmHighText.Trim().Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out double ah))
        {
            alarmHigh = ah;
        }

        string id = string.IsNullOrWhiteSpace(BuilderRegId)
            ? $"{SanitizeFileName(BuilderRegName.ToLowerInvariant())}_{zeroAddr}"
            : SanitizeFileName(BuilderRegId.Trim().ToLowerInvariant());

        byte fc = BuilderRegArea switch
        {
            ModbusArea.Coil => (byte)1,
            ModbusArea.DiscreteInput => (byte)2,
            ModbusArea.InputRegister => (byte)4,
            _ => (byte)3
        };

        item = new ProfileBuilderRegisterItem
        {
            Id = id,
            Name = BuilderRegName.Trim(),
            Area = BuilderRegArea,
            FunctionCode = fc,
            Address = zeroAddr,
            Length = Math.Max((ushort)1, BuilderRegLength),
            DataType = BuilderRegDataType,
            ByteOrder = BuilderRegByteOrder,
            Access = BuilderRegAccess,
            Scale = scale,
            Offset = offset,
            Unit = BuilderRegUnit?.Trim() ?? string.Empty,
            AlarmLow = alarmLow,
            AlarmHigh = alarmHigh,
            BitLabelsText = BuilderRegBitLabelsText?.Trim() ?? string.Empty,
            Description = string.IsNullOrWhiteSpace(BuilderRegDescription)
                ? BuilderRegName.Trim()
                : BuilderRegDescription.Trim()
        };

        return true;
    }

    [RelayCommand]
    private void ClearBuilderPdfPaste()
    {
        BuilderPdfPasteText = string.Empty;
    }

    [RelayCommand]
    private void ParseBuilderPdfLine()
    {
        if (string.IsNullOrWhiteSpace(BuilderPdfPasteText))
        {
            BuilderStatusText = IsEnglish
                ? "Please paste a register line from a PDF manual into the box above first."
                : "Lütfen önce PDF kılavuzundan kopyaladığınız satırı yukarıdaki kutuya yapıştırın.";
            return;
        }

        string rawInput = BuilderPdfPasteText.Trim();
        string[] rawLines = rawInput
            .Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToArray();

        string combined = string.Join(" ", rawLines);

        // 1. Detect Address, Area & Access from the beginning (or anywhere in the line)
        ModbusArea detectedArea = ModbusArea.HoldingRegister;
        RegisterAccess detectedAccess = RegisterAccess.ReadWrite;
        ushort detectedZeroAddr = 0;
        bool addressFound = false;
        string remainingText = combined;

        // Pattern A: Modicon + Hex in parens at start (possibly repeated, e.g. "40001(0000) 40001(0000) CH1 SV...")
        Match mModHex = Regex.Match(combined, @"^\s*(?:(?<mod>[0134]\d{4,5})\s*\(\s*(?:0x)?(?<hex>[0-9A-Fa-f]{1,4})h?\s*\)\s*)+", RegexOptions.IgnoreCase);
        if (mModHex.Success)
        {
            string modStr = mModHex.Groups["mod"].Captures[0].Value;
            string hexStr = mModHex.Groups["hex"].Captures[0].Value;
            ApplyModiconPrefixToAreaAndAccess(modStr[0], out detectedArea, out detectedAccess);
            if (!ushort.TryParse(hexStr, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out detectedZeroAddr) &&
                int.TryParse(modStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out int modNum))
            {
                detectedZeroAddr = AddressConverter.ToZeroBased(modNum, 1, detectedArea);
            }
            addressFound = true;
            remainingText = combined[mModHex.Length..].Trim();
        }
        else
        {
            // Pattern B: Standalone 5-digit Modicon at start (possibly repeated, e.g. "40001 40001 CH1 SV..." or "31001 Present Value")
            Match mModOnly = Regex.Match(combined, @"^\s*(?:(?<mod>[0134]\d{4})\b\s*(?:\(\s*\d+\s*\)\s*)?)+");
            if (mModOnly.Success)
            {
                string modStr = mModOnly.Groups["mod"].Captures[0].Value;
                ApplyModiconPrefixToAreaAndAccess(modStr[0], out detectedArea, out detectedAccess);
                if (int.TryParse(modStr, NumberStyles.Integer, CultureInfo.InvariantCulture, out int modNum))
                    detectedZeroAddr = AddressConverter.ToZeroBased(modNum, 1, detectedArea);
                addressFound = true;
                remainingText = combined[mModOnly.Length..].Trim();
            }
            else
            {
                // Pattern C: Hex address at start (e.g. "0x2000", "2000H", "03E8h", "(0000)")
                Match mHex = Regex.Match(combined, @"^\s*(?:(?:\(\s*)?(?<hex>0x[0-9A-Fa-f]{1,4}|[0-9A-Fa-f]{2,4}[hH])(?:\s*\))?\s*)+");
                if (mHex.Success)
                {
                    string h = mHex.Groups["hex"].Captures[0].Value.TrimEnd('h', 'H');
                    if (h.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
                        h = h[2..];
                    ushort.TryParse(h, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out detectedZeroAddr);
                    addressFound = true;
                    remainingText = combined[mHex.Length..].Trim();
                }
                else
                {
                    // Pattern D: Decimal address at start (e.g. "0", "100", "1000")
                    Match mDec = Regex.Match(combined, @"^\s*(?<dec>\d{1,5})\b\s*");
                    if (mDec.Success && ushort.TryParse(mDec.Groups["dec"].Value, NumberStyles.Integer, CultureInfo.InvariantCulture, out detectedZeroAddr))
                    {
                        addressFound = true;
                        remainingText = combined[mDec.Length..].Trim();
                    }
                }
            }
        }

        // Check explicit Read/Write or Read-Only tokens in the text
        if (Regex.IsMatch(combined, @"\b(R/O|RO|Read\s*Only|Input\s*Register|FC\s*0?4)\b", RegexOptions.IgnoreCase) &&
            detectedArea == ModbusArea.HoldingRegister && !combined.StartsWith('4'))
        {
            detectedAccess = RegisterAccess.ReadOnly;
        }
        else if (Regex.IsMatch(combined, @"\b(R/W|RW|Read\s*/\s*Write|Write)\b", RegexOptions.IgnoreCase) &&
                 detectedArea is ModbusArea.HoldingRegister or ModbusArea.Coil)
        {
            detectedAccess = RegisterAccess.ReadWrite;
        }

        // 2. Detect Engineering Unit
        string detectedUnit = DetectUnitFromPdfText(combined);

        // 3. Detect Bit Labels / Enumerations (e.g. "0: Run, 1: Stop" or "0=OFF 1=ON")
        string detectedBits = ExtractBitLabelsFromPdfText(combined);

        // 4. Detect DataType, Length & Scale
        ModbusDataType detectedType;
        ushort detectedLen = 1;
        string detectedScale = "1";

        if (detectedArea is ModbusArea.Coil or ModbusArea.DiscreteInput)
        {
            detectedType = ModbusDataType.Bool;
            detectedLen = 1;
            detectedScale = "1";
            detectedUnit = string.Empty;
        }
        else if (Regex.IsMatch(combined, @"\b(Float32|FLOAT|REAL|IEEE\s*754)\b", RegexOptions.IgnoreCase))
        {
            detectedType = ModbusDataType.Float32;
            detectedLen = 2;
            detectedScale = "1";
        }
        else if (Regex.IsMatch(combined, @"\b(Int32|UInt32|DWord|32\s*-?\s*bit|2\s*word)\b", RegexOptions.IgnoreCase))
        {
            detectedType = ModbusDataType.Int32;
            detectedLen = 2;
            detectedScale = "1";
        }
        else
        {
            bool isSigned = detectedUnit is "°C" or "°F" ||
                            Regex.IsMatch(combined, @"(-\d+|\b(Temp|Temperature|Sıcaklık|SV|PV|MV|Offset|Bias|Int16)\b)", RegexOptions.IgnoreCase);
            detectedType = isSigned ? ModbusDataType.Int16 : ModbusDataType.UInt16;

            if (!string.IsNullOrEmpty(detectedBits) && string.IsNullOrEmpty(detectedUnit))
            {
                detectedType = ModbusDataType.UInt16;
                detectedScale = "1";
            }
            else if (Regex.IsMatch(combined, @"\b0\.001\b|\d+\.\d{3}\b"))
            {
                detectedScale = "0.001";
            }
            else if (Regex.IsMatch(combined, @"\b0\.01\b|\d+\.\d{2}\b"))
            {
                detectedScale = "0.01";
            }
            else if (Regex.IsMatch(combined, @"\b0\.1\b|\d+\.\d{1}\b") || detectedUnit is "°C" or "°F")
            {
                detectedScale = "0.1";
            }
            else
            {
                detectedScale = "1";
            }
        }

        // 5. Extract Clean Parameter Name vs Description
        ExtractCleanNameAndDescription(rawLines, remainingText, out string cleanName, out string cleanDesc);

        // Apply all parsed values to Builder form fields
        BuilderRegArea = detectedArea;
        BuilderRegAccess = detectedAccess;
        BuilderRegInputIsOneBased = false;
        if (addressFound)
            BuilderRegAddressText = detectedZeroAddr.ToString(CultureInfo.InvariantCulture);

        BuilderRegName = cleanName;
        BuilderRegId = $"{SanitizeFileName(cleanName.ToLowerInvariant())}_{detectedZeroAddr}";
        BuilderRegDataType = detectedType;
        BuilderRegLength = detectedLen;
        BuilderRegScaleText = detectedScale;
        BuilderRegOffsetText = "0";
        BuilderRegUnit = detectedUnit;
        BuilderRegBitLabelsText = detectedBits;
        BuilderRegDescription = cleanDesc;
        SyncQuickFormatFromAdvanced();
        OnPropertyChanged(nameof(BuilderAddressPreviewText));

        BuilderStatusText = IsEnglish
            ? $"🪄 Parsed PDF line -> Name: '{BuilderRegName}', Area: {BuilderRegArea} (@{BuilderRegAddressText}), Type: {BuilderRegDataType}, Scale: {BuilderRegScaleText}, Unit: '{BuilderRegUnit}'. Review and click '➕ Add to List'."
            : $"🪄 PDF satırı çözümlendi -> Ad: '{BuilderRegName}', Bölge: {BuilderRegArea} (@{BuilderRegAddressText}), Tip: {BuilderRegDataType}, Scale: {BuilderRegScaleText}, Birim: '{BuilderRegUnit}'. Kontrol edip '➕ Listeye Ekle' butonuna basın.";
    }

    private static void ApplyModiconPrefixToAreaAndAccess(char prefix, out ModbusArea area, out RegisterAccess access)
    {
        switch (prefix)
        {
            case '3':
                area = ModbusArea.InputRegister;
                access = RegisterAccess.ReadOnly;
                break;
            case '1':
                area = ModbusArea.DiscreteInput;
                access = RegisterAccess.ReadOnly;
                break;
            case '0':
                area = ModbusArea.Coil;
                access = RegisterAccess.ReadWrite;
                break;
            default:
                area = ModbusArea.HoldingRegister;
                access = RegisterAccess.ReadWrite;
                break;
        }
    }

    private static string DetectUnitFromPdfText(string text)
    {
        if (text.Contains('℃') || text.Contains("°C", StringComparison.OrdinalIgnoreCase))
            return "°C";
        if (text.Contains('℉') || text.Contains("°F", StringComparison.OrdinalIgnoreCase))
            return "°F";

        Match mUnit = Regex.Match(text, @"\b(mbar|bar|PSI|MPa|kPa|kHz|Hz|mV|kW|kWh|mA|RPM|rpm|%RH|kg|L/min|L/dk|m3/h|m³/h|ms|sec)\b");
        if (mUnit.Success)
            return mUnit.Value;

        if (Regex.IsMatch(text, @"(?<=\d|\s)%(\s|$)"))
            return "%";

        return string.Empty;
    }

    private static string ExtractBitLabelsFromPdfText(string text)
    {
        MatchCollection matches = Regex.Matches(text, @"\b(?<bit>\d{1,2})\s*[:=]\s*(?<lbl>[A-Za-zÇĞİÖŞÜçğıöşü0-9_/\-]+(?:\s+[A-Za-zÇĞİÖŞÜçğıöşü0-9_/\-]+)?)");
        if (matches.Count < 2)
            return string.Empty;

        var list = new List<string>();
        foreach (Match m in matches)
        {
            string b = m.Groups["bit"].Value;
            string lbl = m.Groups["lbl"].Value.Trim();
            // Stop at common trailing words
            lbl = Regex.Replace(lbl, @"\s+(Value|Range|Default|SV|PV|℃|℉).*$", "", RegexOptions.IgnoreCase).Trim();
            if (!string.IsNullOrEmpty(lbl))
                list.Add($"{b}:{lbl}");
        }
        return list.Count >= 2 ? string.Join(", ", list) : string.Empty;
    }

    private static void ExtractCleanNameAndDescription(string[] rawLines, string remainingSingleLine, out string cleanName, out string cleanDesc)
    {
        // Strip leading address patterns from the first line if multi-line paste was used
        if (rawLines.Length >= 2)
        {
            string firstLine = Regex.Replace(
                rawLines[0],
                @"^\s*(?:(?:[0134]\d{4,5}\s*(?:\(\s*(?:0x)?[0-9A-Fa-f]{1,4}h?\s*\))?)|(?:0x[0-9A-Fa-f]{1,4}|[0-9A-Fa-f]{2,4}[hH])|\d{1,5})+\s*",
                "").Trim();

            if (string.IsNullOrWhiteSpace(firstLine) && rawLines.Length >= 2)
                firstLine = rawLines[1].Trim();

            cleanName = CleanTrailingMetadataFromTitle(firstLine);
            cleanDesc = string.Join(" | ", rawLines.Skip(1)).Trim();
            if (string.IsNullOrWhiteSpace(cleanDesc))
                cleanDesc = remainingSingleLine;
            return;
        }

        // Single-line paste: split concise title from explanatory phrases / range / units
        string candidate = remainingSingleLine;
        Match splitMatch = Regex.Match(
            candidate,
            @"\s+(?:Value\s+controlled|Current\s+value|Setting\s+range|SV\s+Low\s+Limit|[-\+]?\d+(?:\.\d+)?\s*[~～]\s*[-\+]?\d+|\b0\s*[:=]\s*[A-Za-z]|℃|℉|°C|°F)\b",
            RegexOptions.IgnoreCase);

        if (splitMatch.Success && splitMatch.Index >= 3)
        {
            cleanName = CleanTrailingMetadataFromTitle(candidate[..splitMatch.Index]);
            cleanDesc = candidate[splitMatch.Index..].Trim();
        }
        else
        {
            cleanName = CleanTrailingMetadataFromTitle(candidate);
            cleanDesc = candidate;
        }

        if (string.IsNullOrWhiteSpace(cleanName))
            cleanName = "Parameter";
    }

    private static string CleanTrailingMetadataFromTitle(string title)
    {
        string t = Regex.Replace(title, @"\s*(℃/℉|°C/°F|℃|℉|°C|°F|\bR/W\b|\bR/O\b|\bRO\b|\bRW\b)\s*$", "", RegexOptions.IgnoreCase).Trim();
        if (t.Length > 64)
            t = t[..64].Trim();
        return string.IsNullOrWhiteSpace(t) ? title.Trim() : t;
    }

    private static bool TryParseBuilderAddress(string? text, bool isOneBased, ModbusArea area, out ushort zeroAddr)
    {
        zeroAddr = 0;
        if (string.IsNullOrWhiteSpace(text))
            return false;

        string t = text.Trim();

        // Support "40001(0000)" or "31001 (03E8)" directly in the address box
        Match parenMatch = Regex.Match(t, @"^(?<mod>\d{5,6})\s*\(\s*(?:0x)?(?<hex>[0-9A-Fa-f]{1,4})h?\s*\)$");
        if (parenMatch.Success)
        {
            if (ushort.TryParse(parenMatch.Groups["hex"].Value, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out zeroAddr))
                return true;
            t = parenMatch.Groups["mod"].Value;
        }

        if (t.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            return ushort.TryParse(t[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out zeroAddr);

        if (t.EndsWith("h", StringComparison.OrdinalIgnoreCase) &&
            ushort.TryParse(t[..^1], NumberStyles.HexNumber, CultureInfo.InvariantCulture, out zeroAddr))
            return true;

        if (!int.TryParse(t, NumberStyles.Integer, CultureInfo.InvariantCulture, out int raw) || raw < 0)
            return false;

        if (t.Length == 5 && t[0] == '0' && raw >= 1)
        {
            zeroAddr = (ushort)(raw - 1);
            return true;
        }

        if (isOneBased || raw >= 10001)
        {
            zeroAddr = AddressConverter.ToZeroBased(raw, 1, area);
            return true;
        }

        if (raw > ushort.MaxValue)
            return false;

        zeroAddr = (ushort)raw;
        return true;
    }

    private void ClearBuilderRegisterForm(ushort nextAddress)
    {
        BuilderRegId = string.Empty;
        BuilderRegName = string.Empty;
        BuilderRegAddressText = nextAddress.ToString(CultureInfo.InvariantCulture);
        BuilderRegInputIsOneBased = false;
        BuilderRegAlarmLowText = string.Empty;
        BuilderRegAlarmHighText = string.Empty;
        BuilderRegBitLabelsText = string.Empty;
        BuilderRegDescription = string.Empty;
    }

    private static string SanitizeFileName(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return "custom_profile";

        var sb = new StringBuilder(input.Length);
        foreach (char c in input.Trim())
        {
            if (char.IsLetterOrDigit(c) || c is '-' or '_')
                sb.Append(c);
            else if (char.IsWhiteSpace(c) || c is '.' or '/')
                sb.Append('_');
        }
        string res = sb.ToString().Trim('_');
        return string.IsNullOrWhiteSpace(res) ? "custom_profile" : res;
    }

    private void OnRawFrameCaptured(object? sender, RawFrameRecord frame)
    {
        if (IsSnifferPaused)
            return;

        RunOnUi(() =>
        {
            _allSnifferFrames.Add(frame);
            if (_allSnifferFrames.Count > 2000)
                _allSnifferFrames.RemoveAt(0);

            if (MatchesSnifferFilter(frame))
            {
                FilteredSnifferFrames.Add(frame);
                if (FilteredSnifferFrames.Count > 2000)
                    FilteredSnifferFrames.RemoveAt(0);
            }
        });
    }

    private void RebuildSnifferFilter()
    {
        FilteredSnifferFrames.Clear();
        foreach (RawFrameRecord frame in _allSnifferFrames)
        {
            if (MatchesSnifferFilter(frame))
                FilteredSnifferFrames.Add(frame);
        }
    }

    private bool MatchesSnifferFilter(RawFrameRecord frame)
    {
        if (SnifferDirectionFilter == "TX" && frame.Direction != FrameDirection.Tx)
            return false;
        if (SnifferDirectionFilter == "RX" && frame.Direction != FrameDirection.Rx)
            return false;
        if (!string.IsNullOrWhiteSpace(SnifferSearchText))
        {
            bool matchHex = frame.HexString.Contains(SnifferSearchText, StringComparison.OrdinalIgnoreCase);
            bool matchSummary = frame.Summary.Contains(SnifferSearchText, StringComparison.OrdinalIgnoreCase);
            return matchHex || matchSummary;
        }
        return true;
    }

    private void AddSystemLog(string message)
    {
        RunOnUi(() =>
        {
            SystemLogs.Insert(0, $"[{DateTime.Now:HH:mm:ss.fff}] {message}");
            if (SystemLogs.Count > 500)
                SystemLogs.RemoveAt(SystemLogs.Count - 1);
        });
    }

    private void RunOnUi(Action action)
    {
        if (_isDisposing)
            return;

        if (Application.Current?.Dispatcher is { } dispatcher)
        {
            if (dispatcher.HasShutdownStarted || dispatcher.HasShutdownFinished)
                return;

            if (dispatcher.CheckAccess())
                action();
            else
                dispatcher.BeginInvoke(action);
        }
        else
        {
            action();
        }
    }

    private static bool ParseBoolInput(string text)
    {
        string t = text.Trim().ToLowerInvariant();
        return t is "1" or "true" or "on" or "açık" or "evet";
    }

    private static ushort ParseUShortInput(string text)
    {
        string t = text.Trim();
        if (t.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
            return ushort.Parse(t[2..], NumberStyles.HexNumber, CultureInfo.InvariantCulture);
        return ushort.Parse(t, CultureInfo.InvariantCulture);
    }

    private static readonly HashSet<string> PersistedPropertyNames = new(StringComparer.Ordinal)
    {
        nameof(SelectedTabIndex),
        nameof(SelectedTransport),
        nameof(Host),
        nameof(Port),
        nameof(SelectedComPort),
        nameof(BaudRate),
        nameof(DataBits),
        nameof(SelectedParity),
        nameof(SelectedStopBits),
        nameof(UnitId),
        nameof(TimeoutMs),
        nameof(RetryCount),
        nameof(AutoReconnect),
        nameof(SimulatorPort),
        nameof(IsOneBasedAddressing),
        nameof(PollIntervalMs),
        nameof(PollOnlyFilteredRegisters),
        nameof(MoveChangedToTop),
        nameof(RegisterSearchText),
        nameof(SelectedRegisterAccessFilter),
        nameof(SelectedManualFunction),
        nameof(ManualAddress),
        nameof(ManualCount),
        nameof(ManualWriteValue),
        nameof(InspectorArea),
        nameof(InspectorAddress),
        nameof(SelectedDiscoveryMode),
        nameof(SelectedDiscoveryComPort),
        nameof(DiscoverySerialTransport),
        nameof(DiscoveryTcpTransport),
        nameof(ScanBaud1200),
        nameof(ScanBaud2400),
        nameof(ScanBaud4800),
        nameof(ScanBaud9600),
        nameof(ScanBaud19200),
        nameof(ScanBaud38400),
        nameof(ScanBaud57600),
        nameof(ScanBaud115200),
        nameof(ScanDataBits8),
        nameof(ScanDataBits7),
        nameof(ScanParityNone),
        nameof(ScanParityEven),
        nameof(ScanParityOdd),
        nameof(ScanStopBits1),
        nameof(ScanStopBits2),
        nameof(DiscoveryStartIp),
        nameof(DiscoveryEndIp),
        nameof(DiscoveryPortsText),
        nameof(DiscoveryStartUnitId),
        nameof(DiscoveryEndUnitId),
        nameof(DiscoveryProbeAddress),
        nameof(DiscoveryTimeoutMs),
        nameof(DiscoveryStopOnFirst),
        nameof(SunSpecBaseAddressText),
        nameof(ScanArea),
        nameof(ScanStartAddress),
        nameof(ScanEndAddress),
        nameof(SnifferDirectionFilter),
        nameof(SnifferSearchText),
        nameof(EnableCsvLog),
        nameof(EnableSqliteLog),
        nameof(CsvLogPath),
        nameof(SqliteLogPath),
        nameof(IsRs232Workspace),
        nameof(SelectedRs232TabIndex),
        nameof(Rs232ComPort),
        nameof(Rs232BaudRate),
        nameof(Rs232DataBits),
        nameof(Rs232Parity),
        nameof(Rs232StopBits),
        nameof(Rs232Handshake),
        nameof(Rs232DtrEnable),
        nameof(Rs232RtsEnable),
        nameof(Rs232LineEnding),
        nameof(Rs232Checksum),
        nameof(Rs232SendText),
        nameof(Rs232SendAsHex),
        nameof(Rs232AutoSendIntervalMs),
        nameof(Rs232PlotToTrend),
        nameof(SelectedRs232AutoBaudMode),
        nameof(Rs232ProbeCommandText),
        nameof(Rs232ProbeIsHex),
        nameof(Rs232ListenWindowMs),
        nameof(Rs232StopOnFirstMatch),
        nameof(Rs232ScanBaud1200),
        nameof(Rs232ScanBaud2400),
        nameof(Rs232ScanBaud4800),
        nameof(Rs232ScanBaud9600),
        nameof(Rs232ScanBaud19200),
        nameof(Rs232ScanBaud38400),
        nameof(Rs232ScanBaud57600),
        nameof(Rs232ScanBaud115200),
        nameof(Rs232ScanDataBits8),
        nameof(Rs232ScanDataBits7),
        nameof(Rs232ScanParityNone),
        nameof(Rs232ScanParityEven),
        nameof(Rs232ScanParityOdd),
        nameof(Rs232ScanStopBits1),
        nameof(Rs232ScanStopBits2)
    };

    private void OnSelfPropertyChangedForPersistence(object? sender, PropertyChangedEventArgs e)
    {
        if (_isLoadingSettings || _isDisposing || string.IsNullOrEmpty(e.PropertyName))
            return;

        if (PersistedPropertyNames.Contains(e.PropertyName))
            SaveUserSettings();
    }

    public void SaveUserSettings()
    {
        if (_isLoadingSettings)
            return;

        try
        {
            bool isNetworkDisc = SelectedDiscoveryMode.StartsWith("Ağ", StringComparison.OrdinalIgnoreCase) ||
                                 SelectedDiscoveryMode.StartsWith("Network", StringComparison.OrdinalIgnoreCase);

            var s = new PersistentUserSettings
            {
                SelectedTabIndex = SelectedTabIndex,
                SelectedTransport = SelectedTransport,
                Host = Host,
                Port = Port,
                SelectedComPort = SelectedComPort,
                BaudRate = BaudRate,
                DataBits = DataBits,
                SelectedParity = SelectedParity,
                SelectedStopBits = SelectedStopBits,
                UnitId = UnitId,
                TimeoutMs = TimeoutMs,
                RetryCount = RetryCount,
                AutoReconnect = AutoReconnect,
                SimulatorPort = SimulatorPort,
                ActiveProfileId = _activeProfile?.ProfileId,
                ActiveProfileFilePath = _activeProfileFilePath ?? SelectedCatalogProfile?.FilePath,
                IsOneBasedAddressing = IsOneBasedAddressing,
                PollIntervalMs = PollIntervalMs,
                PollOnlyFilteredRegisters = PollOnlyFilteredRegisters,
                MoveChangedToTop = MoveChangedToTop,
                RegisterSearchText = RegisterSearchText,
                RegisterAccessFilterIndex = Math.Max(0, RegisterAccessFilterOptions.IndexOf(SelectedRegisterAccessFilter)),
                SelectedManualFunction = SelectedManualFunction,
                ManualAddress = ManualAddress,
                ManualCount = ManualCount,
                ManualWriteValue = ManualWriteValue,
                InspectorArea = InspectorArea,
                InspectorAddress = InspectorAddress,
                DiscoveryModeIsNetwork = isNetworkDisc,
                SelectedDiscoveryComPort = SelectedDiscoveryComPort,
                DiscoverySerialTransport = DiscoverySerialTransport,
                DiscoveryTcpTransport = DiscoveryTcpTransport,
                ScanBaud1200 = ScanBaud1200,
                ScanBaud2400 = ScanBaud2400,
                ScanBaud4800 = ScanBaud4800,
                ScanBaud9600 = ScanBaud9600,
                ScanBaud19200 = ScanBaud19200,
                ScanBaud38400 = ScanBaud38400,
                ScanBaud57600 = ScanBaud57600,
                ScanBaud115200 = ScanBaud115200,
                ScanDataBits8 = ScanDataBits8,
                ScanDataBits7 = ScanDataBits7,
                ScanParityNone = ScanParityNone,
                ScanParityEven = ScanParityEven,
                ScanParityOdd = ScanParityOdd,
                ScanStopBits1 = ScanStopBits1,
                ScanStopBits2 = ScanStopBits2,
                DiscoveryStartIp = DiscoveryStartIp,
                DiscoveryEndIp = DiscoveryEndIp,
                DiscoveryPortsText = DiscoveryPortsText,
                DiscoveryStartUnitId = DiscoveryStartUnitId,
                DiscoveryEndUnitId = DiscoveryEndUnitId,
                DiscoveryProbeAddress = DiscoveryProbeAddress,
                DiscoveryTimeoutMs = DiscoveryTimeoutMs,
                DiscoveryStopOnFirst = DiscoveryStopOnFirst,
                SunSpecBaseAddressText = SunSpecBaseAddressText,
                ScanArea = ScanArea,
                ScanStartAddress = ScanStartAddress,
                ScanEndAddress = ScanEndAddress,
                SnifferDirectionFilterIndex = Math.Max(0, SnifferFilterOptions.IndexOf(SnifferDirectionFilter)),
                SnifferSearchText = SnifferSearchText,
                EnableCsvLog = EnableCsvLog,
                EnableSqliteLog = EnableSqliteLog,
                CsvLogPath = CsvLogPath,
                SqliteLogPath = SqliteLogPath,
                IsRs232Workspace = IsRs232Workspace,
                SelectedRs232TabIndex = SelectedRs232TabIndex,
                Rs232ComPort = Rs232ComPort,
                Rs232BaudRate = Rs232BaudRate,
                Rs232DataBits = Rs232DataBits,
                Rs232Parity = Rs232Parity,
                Rs232StopBits = Rs232StopBits,
                Rs232Handshake = Rs232Handshake,
                Rs232DtrEnable = Rs232DtrEnable,
                Rs232RtsEnable = Rs232RtsEnable,
                Rs232LineEnding = Rs232LineEnding,
                Rs232Checksum = Rs232Checksum,
                Rs232SendText = Rs232SendText,
                Rs232SendAsHex = Rs232SendAsHex,
                Rs232AutoSendIntervalMs = Rs232AutoSendIntervalMs,
                Rs232PlotToTrend = Rs232PlotToTrend,
                Rs232AutoBaudModeIndex = GetRs232AutoBaudModeIndex(SelectedRs232AutoBaudMode),
                Rs232AutoBaudIsActiveProbe = GetRs232AutoBaudModeIndex(SelectedRs232AutoBaudMode) == 2,
                Rs232ProbeCommandText = Rs232ProbeCommandText,
                Rs232ProbeIsHex = Rs232ProbeIsHex,
                Rs232ListenWindowMs = Rs232ListenWindowMs,
                Rs232StopOnFirstMatch = Rs232StopOnFirstMatch,
                Rs232ScanBaud1200 = Rs232ScanBaud1200,
                Rs232ScanBaud2400 = Rs232ScanBaud2400,
                Rs232ScanBaud4800 = Rs232ScanBaud4800,
                Rs232ScanBaud9600 = Rs232ScanBaud9600,
                Rs232ScanBaud19200 = Rs232ScanBaud19200,
                Rs232ScanBaud38400 = Rs232ScanBaud38400,
                Rs232ScanBaud57600 = Rs232ScanBaud57600,
                Rs232ScanBaud115200 = Rs232ScanBaud115200,
                Rs232ScanDataBits8 = Rs232ScanDataBits8,
                Rs232ScanDataBits7 = Rs232ScanDataBits7,
                Rs232ScanParityNone = Rs232ScanParityNone,
                Rs232ScanParityEven = Rs232ScanParityEven,
                Rs232ScanParityOdd = Rs232ScanParityOdd,
                Rs232ScanStopBits1 = Rs232ScanStopBits1,
                Rs232ScanStopBits2 = Rs232ScanStopBits2
            };

            string json = JsonSerializer.Serialize(s, SettingsJsonOptions);
            File.WriteAllText(UserSettingsFilePath, json, Encoding.UTF8);
        }
        catch
        {
        }
    }

    public void LoadUserSettings()
    {
        if (!File.Exists(UserSettingsFilePath))
            return;

        _isLoadingSettings = true;
        try
        {
            string json = File.ReadAllText(UserSettingsFilePath, Encoding.UTF8);
            PersistentUserSettings? s = JsonSerializer.Deserialize<PersistentUserSettings>(json);
            if (s is null)
                return;

            // 1. Restore Device Profile first (so subsequent Timeout/PollInterval overrides win)
            ProfileCatalogEntry? matchedCatalog = null;
            if (!string.IsNullOrWhiteSpace(s.ActiveProfileId))
            {
                matchedCatalog = AvailableProfiles.FirstOrDefault(p =>
                    p.ProfileId.Equals(s.ActiveProfileId, StringComparison.OrdinalIgnoreCase));
            }

            string? profilePathToLoad = matchedCatalog?.FilePath;
            if (string.IsNullOrWhiteSpace(profilePathToLoad) &&
                !string.IsNullOrWhiteSpace(s.ActiveProfileFilePath) &&
                File.Exists(s.ActiveProfileFilePath))
            {
                profilePathToLoad = s.ActiveProfileFilePath;
            }

            if (!string.IsNullOrWhiteSpace(profilePathToLoad) && File.Exists(profilePathToLoad))
            {
                try
                {
                    DeviceProfile loadedProfile = _profileRepository.LoadAsync(profilePathToLoad).GetAwaiter().GetResult();
                    _activeProfileFilePath = profilePathToLoad;
                    ApplyProfile(loadedProfile);
                }
                catch
                {
                }
            }

            // 2. Restore Connection & Simulator Settings
            SelectedTransport = s.SelectedTransport;
            if (!string.IsNullOrWhiteSpace(s.Host))
                Host = s.Host;
            if (s.Port is >= 1 and <= 65535)
                Port = s.Port;

            if (!string.IsNullOrWhiteSpace(s.SelectedComPort))
            {
                if (!AvailableComPorts.Contains(s.SelectedComPort))
                    AvailableComPorts.Add(s.SelectedComPort);
                SelectedComPort = s.SelectedComPort;
            }

            if (BaudRates.Contains(s.BaudRate))
                BaudRate = s.BaudRate;
            if (DataBitsOptions.Contains(s.DataBits))
                DataBits = s.DataBits;
            SelectedParity = s.SelectedParity;
            SelectedStopBits = s.SelectedStopBits;
            if (s.UnitId >= 1)
                UnitId = s.UnitId;
            if (s.TimeoutMs >= 50)
                TimeoutMs = s.TimeoutMs;
            if (s.RetryCount >= 0)
                RetryCount = s.RetryCount;
            AutoReconnect = s.AutoReconnect;
            if (s.SimulatorPort is >= 1 and <= 65535)
                SimulatorPort = s.SimulatorPort;

            // 3. Restore Live Monitor & Addressing Settings
            IsOneBasedAddressing = s.IsOneBasedAddressing;
            if (s.PollIntervalMs >= 100)
                PollIntervalMs = s.PollIntervalMs;
            PollOnlyFilteredRegisters = s.PollOnlyFilteredRegisters;
            MoveChangedToTop = s.MoveChangedToTop;
            RegisterSearchText = s.RegisterSearchText ?? string.Empty;
            if (s.RegisterAccessFilterIndex >= 0 && s.RegisterAccessFilterIndex < RegisterAccessFilterOptions.Count)
                SelectedRegisterAccessFilter = RegisterAccessFilterOptions[s.RegisterAccessFilterIndex];

            SelectedManualFunction = s.SelectedManualFunction;
            ManualAddress = s.ManualAddress;
            if (s.ManualCount >= 1)
                ManualCount = s.ManualCount;
            if (!string.IsNullOrWhiteSpace(s.ManualWriteValue))
                ManualWriteValue = s.ManualWriteValue;
            InspectorArea = s.InspectorArea;
            InspectorAddress = s.InspectorAddress;

            // 4. Restore Auto Device Discovery Settings
            if (DiscoveryModes.Count >= 2)
                SelectedDiscoveryMode = DiscoveryModes[s.DiscoveryModeIsNetwork ? 1 : 0];

            if (!string.IsNullOrWhiteSpace(s.SelectedDiscoveryComPort))
            {
                bool isAllCom = s.SelectedDiscoveryComPort is "Tüm COM Portları" or "All COM Ports";
                if (isAllCom)
                {
                    SelectedDiscoveryComPort = IsEnglish ? "All COM Ports" : "Tüm COM Portları";
                }
                else
                {
                    if (!DiscoveryComPortOptions.Contains(s.SelectedDiscoveryComPort))
                        DiscoveryComPortOptions.Add(s.SelectedDiscoveryComPort);
                    SelectedDiscoveryComPort = s.SelectedDiscoveryComPort;
                }
            }

            DiscoverySerialTransport = s.DiscoverySerialTransport;
            DiscoveryTcpTransport = s.DiscoveryTcpTransport;
            ScanBaud1200 = s.ScanBaud1200;
            ScanBaud2400 = s.ScanBaud2400;
            ScanBaud4800 = s.ScanBaud4800;
            ScanBaud9600 = s.ScanBaud9600;
            ScanBaud19200 = s.ScanBaud19200;
            ScanBaud38400 = s.ScanBaud38400;
            ScanBaud57600 = s.ScanBaud57600;
            ScanBaud115200 = s.ScanBaud115200;
            ScanDataBits8 = s.ScanDataBits8;
            ScanDataBits7 = s.ScanDataBits7;
            ScanParityNone = s.ScanParityNone;
            ScanParityEven = s.ScanParityEven;
            ScanParityOdd = s.ScanParityOdd;
            ScanStopBits1 = s.ScanStopBits1;
            ScanStopBits2 = s.ScanStopBits2;

            if (!string.IsNullOrWhiteSpace(s.DiscoveryStartIp))
                DiscoveryStartIp = s.DiscoveryStartIp;
            if (!string.IsNullOrWhiteSpace(s.DiscoveryEndIp))
                DiscoveryEndIp = s.DiscoveryEndIp;
            if (!string.IsNullOrWhiteSpace(s.DiscoveryPortsText))
                DiscoveryPortsText = s.DiscoveryPortsText;
            if (s.DiscoveryStartUnitId >= 1)
                DiscoveryStartUnitId = s.DiscoveryStartUnitId;
            if (s.DiscoveryEndUnitId >= 1)
                DiscoveryEndUnitId = s.DiscoveryEndUnitId;
            DiscoveryProbeAddress = s.DiscoveryProbeAddress;
            if (s.DiscoveryTimeoutMs >= 30)
                DiscoveryTimeoutMs = s.DiscoveryTimeoutMs;
            DiscoveryStopOnFirst = s.DiscoveryStopOnFirst;

            // 5. Restore Discovery & Address Scan Settings
            if (!string.IsNullOrWhiteSpace(s.SunSpecBaseAddressText))
                SunSpecBaseAddressText = s.SunSpecBaseAddressText;
            ScanArea = s.ScanArea;
            ScanStartAddress = s.ScanStartAddress;
            ScanEndAddress = s.ScanEndAddress;

            // 6. Restore Sniffer, Trend & Logging Settings
            if (s.SnifferDirectionFilterIndex >= 0 && s.SnifferDirectionFilterIndex < SnifferFilterOptions.Count)
                SnifferDirectionFilter = SnifferFilterOptions[s.SnifferDirectionFilterIndex];
            SnifferSearchText = s.SnifferSearchText ?? string.Empty;
            EnableCsvLog = s.EnableCsvLog;
            EnableSqliteLog = s.EnableSqliteLog;
            if (!string.IsNullOrWhiteSpace(s.CsvLogPath))
                CsvLogPath = s.CsvLogPath;
            if (!string.IsNullOrWhiteSpace(s.SqliteLogPath))
                SqliteLogPath = s.SqliteLogPath;

            // 7. Restore Active Tab Index & RS-232 Workspace Settings
            if (s.SelectedTabIndex is >= 0 and <= 9)
                SelectedTabIndex = s.SelectedTabIndex;

            IsRs232Workspace = s.IsRs232Workspace;
            if (s.SelectedRs232TabIndex is >= 0 and <= 2)
                SelectedRs232TabIndex = s.SelectedRs232TabIndex;

            if (!string.IsNullOrWhiteSpace(s.Rs232ComPort))
            {
                if (!AvailableComPorts.Contains(s.Rs232ComPort))
                    AvailableComPorts.Add(s.Rs232ComPort);
                Rs232ComPort = s.Rs232ComPort;
            }
            if (BaudRates.Contains(s.Rs232BaudRate))
                Rs232BaudRate = s.Rs232BaudRate;
            if (DataBitsOptions.Contains(s.Rs232DataBits))
                Rs232DataBits = s.Rs232DataBits;
            Rs232Parity = s.Rs232Parity;
            Rs232StopBits = s.Rs232StopBits;
            Rs232Handshake = s.Rs232Handshake;
            Rs232DtrEnable = s.Rs232DtrEnable;
            Rs232RtsEnable = s.Rs232RtsEnable;
            Rs232LineEnding = s.Rs232LineEnding;
            Rs232Checksum = s.Rs232Checksum;
            if (!string.IsNullOrWhiteSpace(s.Rs232SendText))
                Rs232SendText = s.Rs232SendText;
            Rs232SendAsHex = s.Rs232SendAsHex;
            if (s.Rs232AutoSendIntervalMs >= 50)
                Rs232AutoSendIntervalMs = s.Rs232AutoSendIntervalMs;
            Rs232PlotToTrend = s.Rs232PlotToTrend;
            if (Rs232AutoBaudModes.Count >= 3)
            {
                int idx = Math.Clamp(s.Rs232AutoBaudModeIndex, 0, Rs232AutoBaudModes.Count - 1);
                SelectedRs232AutoBaudMode = Rs232AutoBaudModes[idx];
            }
            if (!string.IsNullOrWhiteSpace(s.Rs232ProbeCommandText))
                Rs232ProbeCommandText = s.Rs232ProbeCommandText;
            Rs232ProbeIsHex = s.Rs232ProbeIsHex;
            if (s.Rs232ListenWindowMs >= 100)
                Rs232ListenWindowMs = s.Rs232ListenWindowMs;
            Rs232StopOnFirstMatch = s.Rs232StopOnFirstMatch;
            Rs232ScanBaud1200 = s.Rs232ScanBaud1200;
            Rs232ScanBaud2400 = s.Rs232ScanBaud2400;
            Rs232ScanBaud4800 = s.Rs232ScanBaud4800;
            Rs232ScanBaud9600 = s.Rs232ScanBaud9600;
            Rs232ScanBaud19200 = s.Rs232ScanBaud19200;
            Rs232ScanBaud38400 = s.Rs232ScanBaud38400;
            Rs232ScanBaud57600 = s.Rs232ScanBaud57600;
            Rs232ScanBaud115200 = s.Rs232ScanBaud115200;
            Rs232ScanDataBits8 = s.Rs232ScanDataBits8;
            Rs232ScanDataBits7 = s.Rs232ScanDataBits7;
            Rs232ScanParityNone = s.Rs232ScanParityNone;
            Rs232ScanParityEven = s.Rs232ScanParityEven;
            Rs232ScanParityOdd = s.Rs232ScanParityOdd;
            Rs232ScanStopBits1 = s.Rs232ScanStopBits1;
            Rs232ScanStopBits2 = s.Rs232ScanStopBits2;
        }
        catch
        {
        }
        finally
        {
            _isLoadingSettings = false;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        SaveUserSettings();
        _isDisposing = true;
        StopPolling();
        StopRs232AutoSendLoop();
        try { _scanCts?.Cancel(); } catch { }
        try { _discoveryCts?.Cancel(); } catch { }
        try { _backupCts?.Cancel(); } catch { }
        try { _rs232AutoBaudCts?.Cancel(); } catch { }
        try { _rs232Service.Dispose(); } catch { }

        if (_transport is not null)
        {
            try { await _transport.DisposeAsync().ConfigureAwait(false); } catch { }
            _transport = null;
        }

        try { await _dataLogger.DisposeAsync().ConfigureAwait(false); } catch { }
        try { await _simulator.DisposeAsync().ConfigureAwait(false); } catch { }
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        SaveUserSettings();
        _isDisposing = true;
        StopPolling();
        StopRs232AutoSendLoop();
        try { _scanCts?.Cancel(); } catch { }
        try { _discoveryCts?.Cancel(); } catch { }
        try { _backupCts?.Cancel(); } catch { }
        try { _rs232AutoBaudCts?.Cancel(); } catch { }
        try { _rs232Service.Dispose(); } catch { }
        _dataLogger.Dispose();
        _simulator.Dispose();
    }
}
