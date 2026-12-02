using CommunityToolkit.Mvvm.ComponentModel;
using ModbusStudio.Core.Models;

namespace ModbusStudio.UI.ViewModels;

/// <summary>
/// Observable row model displayed in the Backup / Restore DataGrid.
/// </summary>
public sealed partial class BackupRowViewModel : ObservableObject
{
    public event Action<BackupRowViewModel>? SelectionChanged;

    private bool _isSelected = true;
    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (SetProperty(ref _isSelected, value))
                SelectionChanged?.Invoke(this);
        }
    }

    public string Id { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public ModbusArea Area { get; init; } = ModbusArea.HoldingRegister;
    public byte FunctionCode { get; init; } = 3;
    public byte? WriteFunctionCode { get; init; }
    public ushort Address { get; init; }
    public ushort Length { get; init; } = 1;
    public ModbusDataType DataType { get; init; } = ModbusDataType.UInt16;
    public ByteOrder ByteOrder { get; init; } = ByteOrder.ABCD;
    public double Scale { get; init; } = 1.0;
    public double Offset { get; init; }
    public string Unit { get; init; } = string.Empty;
    public RegisterAccess Access { get; init; } = RegisterAccess.ReadWrite;

    public bool CanWrite => Access != RegisterAccess.ReadOnly && Area is ModbusArea.HoldingRegister or ModbusArea.Coil;
    public string AccessText => Access switch
    {
        RegisterAccess.ReadWrite => "R/W",
        RegisterAccess.WriteOnly => "WO",
        _ => "RO"
    };

    public string HexAddress => $"0x{Address:X4}";
    public string HmiMonitouchAddress => RegisterDefinition.FormatHmiMonitouchAddress(Area, Address);
    public string ModiconAddress => RegisterDefinition.FormatModiconAddress(Area, Address);
    public string FunctionCodeSummary => RegisterDefinition.FormatFunctionCodeSummary(Area, FunctionCode, WriteFunctionCode, Access, Length);

    public ushort[] RawRegisters { get; set; } = Array.Empty<ushort>();
    public bool? RawCoil { get; set; }

    public bool HasCapturedValue => Area is ModbusArea.Coil or ModbusArea.DiscreteInput
        ? RawCoil.HasValue
        : RawRegisters.Length > 0;

    [ObservableProperty] private string _displayValue = "-";
    [ObservableProperty] private string _rawHexDisplay = "-";
    [ObservableProperty] private string _restoreStatus = "Hazır";

    public BackupRegisterRecord ToRecord() => new()
    {
        Id = Id,
        Name = Name,
        Area = Area,
        FunctionCode = FunctionCode,
        WriteFunctionCode = WriteFunctionCode,
        Address = Address,
        Length = Length,
        DataType = DataType,
        ByteOrder = ByteOrder,
        Scale = Scale,
        Offset = Offset,
        Unit = Unit,
        Access = Access,
        RawRegisters = RawRegisters.ToArray(),
        RawCoil = RawCoil,
        DisplayValue = DisplayValue,
        RawHexDisplay = RawHexDisplay
    };

    public static BackupRowViewModel FromRecord(BackupRegisterRecord r) => new()
    {
        Id = r.Id,
        Name = r.Name,
        Area = r.Area,
        FunctionCode = RegisterDefinition.GetEffectiveReadFunctionCode(r.Area, r.FunctionCode),
        WriteFunctionCode = RegisterDefinition.GetEffectiveWriteFunctionCode(r.Area, r.WriteFunctionCode, r.Access, r.Length),
        Address = r.Address,
        Length = Math.Max((ushort)1, r.Length),
        DataType = r.DataType,
        ByteOrder = r.ByteOrder,
        Scale = r.Scale == 0 ? 1.0 : r.Scale,
        Offset = r.Offset,
        Unit = r.Unit ?? string.Empty,
        Access = r.Access,
        RawRegisters = r.RawRegisters?.ToArray() ?? Array.Empty<ushort>(),
        RawCoil = r.RawCoil,
        DisplayValue = string.IsNullOrWhiteSpace(r.DisplayValue) ? "-" : r.DisplayValue,
        RawHexDisplay = string.IsNullOrWhiteSpace(r.RawHexDisplay) ? "-" : r.RawHexDisplay,
        IsSelected = r.Access != RegisterAccess.ReadOnly && r.Area is ModbusArea.HoldingRegister or ModbusArea.Coil,
        RestoreStatus = "Hazır"
    };
}
