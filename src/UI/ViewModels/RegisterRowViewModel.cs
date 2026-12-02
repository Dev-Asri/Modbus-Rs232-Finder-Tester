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

    public event Action<RegisterRowViewModel>? PinnedStateChanged;

    public RegisterDefinition Definition { get; }
    public int OriginalOrder { get; set; }
    public long LastChangeOrder { get; set; }
    private bool _hasInitialRead;

    private bool _isPinnedTop;
    public bool IsPinnedTop
    {
        get => _isPinnedTop;
        set
        {
            if (SetProperty(ref _isPinnedTop, value))
                PinnedStateChanged?.Invoke(this);
        }
    }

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
    private string _previousDisplayValue = "-";

    [ObservableProperty]
    private string _displayValue = "-";

    [ObservableProperty]
    private bool _hasValueChanged;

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
    public bool? LastRawCoil { get; private set; }

    /// <summary>
    /// Applies a new poll result and returns true if the value changed compared to the previous successful read.
    /// </summary>
    public bool ApplyPollResult(PollResult result)
    {
        LastUpdated = result.Timestamp.ToLocalTime().ToString("HH:mm:ss.fff");
        if (result.IsSuccess)
        {
            bool? incomingCoil = result.RawCoils.Length > 0 ? result.RawCoils[0] : null;
            bool valueChanged = false;
            if (_hasInitialRead)
            {
                bool displayChanged = !string.Equals(DisplayValue, result.DisplayValue, StringComparison.Ordinal);
                bool rawChanged = Area is ModbusArea.Coil or ModbusArea.DiscreteInput
                    ? LastRawCoil != incomingCoil
                    : !LastRawRegisters.SequenceEqual(result.RawRegisters);

                if (displayChanged || rawChanged)
                {
                    PreviousDisplayValue = DisplayValue;
                    HasValueChanged = true;
                    valueChanged = true;
                }
            }
            else
            {
                _hasInitialRead = true;
                PreviousDisplayValue = "-";
                HasValueChanged = false;
            }

            LastRawRegisters = result.RawRegisters.ToArray();
            LastRawCoil = incomingCoil;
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
            return valueChanged;
        }
        else
        {
            ErrorMessage = result.ErrorMessage ?? "Okuma hatası";
            AlarmState = AlarmState.Normal;
            AlarmText = "Hata";
            return false;
        }
    }
}
