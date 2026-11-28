using CommunityToolkit.Mvvm.ComponentModel;
using ModbusStudio.Core.Decoding;
using ModbusStudio.Core.Models;

namespace ModbusStudio.UI.ViewModels;

/// <summary>
/// Observable row model representing a register or coil in the live monitoring grid.
/// </summary>
public sealed partial class RegisterRowViewModel : ObservableObject
{
    public RegisterRowViewModel(RegisterDefinition definition, bool isOneBased)
    {
        Definition = definition;
        _isOneBased = isOneBased;
        _writeValueText = string.Empty;
    }

    public RegisterDefinition Definition { get; }

    private bool _isOneBased;
    public bool IsOneBased
    {
        get => _isOneBased;
        set
        {
            if (SetProperty(ref _isOneBased, value))
                OnPropertyChanged(nameof(DisplayAddress));
        }
    }

    public string Id => Definition.Id;
    public string Name => Definition.Name;
    public ModbusArea Area => Definition.Area;
    public byte FunctionCode => Definition.FunctionCode;
    public ushort ZeroBasedAddress => Definition.Address;
    public string HexAddress => $"0x{Definition.Address:X4}";
    public int DisplayAddress => AddressConverter.ToDisplayAddress(Definition.Address, IsOneBased ? 1 : 0, Definition.Area);
    public string FunctionCodeSummary => RegisterDefinition.FormatFunctionCodeSummary(Definition.Area, Definition.FunctionCode, Definition.WriteFunctionCode, Definition.Access, Definition.Length);
    public string HmiMonitouchAddress => RegisterDefinition.FormatHmiMonitouchAddress(Definition.Area, Definition.Address);
    public string HmiSixDigitAddress => RegisterDefinition.FormatHmiSixDigitAddress(Definition.Area, Definition.Address);
    public string ModiconAddress => RegisterDefinition.FormatModiconAddress(Definition.Area, Definition.Address);
    public string PlcAddressSummary => RegisterDefinition.FormatPlcAddressSummary(Definition.Area, Definition.Address, Definition.FunctionCode, Definition.WriteFunctionCode, Definition.Access, Definition.Length);
    public string HmiFullSummary => $"{HmiMonitouchAddress} ({HmiSixDigitAddress} / {ModiconAddress})";
    public ModbusDataType DataType => Definition.DataType;
    public ByteOrder ByteOrder => Definition.ByteOrder;
    public string Unit => Definition.Unit;
    public string Description => Definition.Description;
    public bool CanWrite => Definition.Access != RegisterAccess.ReadOnly;
    public string AccessText => Definition.Access switch
    {
        RegisterAccess.ReadWrite => "R/W",
        RegisterAccess.WriteOnly => "WO",
        _ => "RO"
    };
    public double Scale => Definition.Scale;
    public double Offset => Definition.Offset;

    [ObservableProperty]
    private string _rawDisplay = "-";

    [ObservableProperty]
    private string _displayValue = "-";

    [ObservableProperty]
    private string _bitSummary = string.Empty;

    [ObservableProperty]
    private string _lastUpdated = "-";

    [ObservableProperty]
    private AlarmState _alarmState = AlarmState.Normal;

    [ObservableProperty]
    private string _alarmText = "Normal";

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    [ObservableProperty]
    private string _writeValueText = string.Empty;

    [ObservableProperty]
    private bool _isSelectedForTrend;

    public ushort[] LastRawRegisters { get; private set; } = Array.Empty<ushort>();

    public void ApplyPollResult(PollResult result)
    {
        LastUpdated = result.Timestamp.ToLocalTime().ToString("HH:mm:ss.fff");
        if (result.IsSuccess)
        {
            LastRawRegisters = result.RawRegisters;
            RawDisplay = result.RawDisplay;
            DisplayValue = result.DisplayValue;
            BitSummary = result.BitSummary;
            AlarmState = result.AlarmState;
            AlarmText = result.AlarmState switch
            {
                AlarmState.LowAlarm => "Düşük Alarm",
                AlarmState.HighAlarm => "Yüksek Alarm",
                _ => "Normal"
            };
            ErrorMessage = string.Empty;
        }
        else
        {
            ErrorMessage = result.ErrorMessage ?? "Okuma hatası";
            AlarmState = AlarmState.Normal;
            AlarmText = "Hata";
        }
    }
}
