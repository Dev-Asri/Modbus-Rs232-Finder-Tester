using ModbusStudio.Core.Decoding;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Tests;

public sealed class ScalerAndDecoderTests
{
    [Fact]
    public void Scaler_ApplyAndReverse_WorkCorrectly()
    {
        double scaled = Scaler.Apply(2314, 0.1, 0.0);
        Assert.Equal(231.4, scaled, precision: 3);

        double withOffset = Scaler.Apply(100, 0.5, -10.0);
        Assert.Equal(40.0, withOffset, precision: 3);

        double reversed = Scaler.Reverse(40.0, 0.5, -10.0);
        Assert.Equal(100.0, reversed, precision: 3);
    }

    [Fact]
    public void AddressConverter_ConvertsOneBasedAndZeroBased()
    {
        Assert.Equal((ushort)0, AddressConverter.ToZeroBased(40001, 1, ModbusArea.HoldingRegister));
        Assert.Equal((ushort)10, AddressConverter.ToZeroBased(30011, 1, ModbusArea.InputRegister));
        Assert.Equal((ushort)5, AddressConverter.ToZeroBased(10006, 1, ModbusArea.DiscreteInput));
        Assert.Equal((ushort)2, AddressConverter.ToZeroBased(3, 1, ModbusArea.Coil));

        Assert.Equal(40001, AddressConverter.ToDisplayAddress(0, 1, ModbusArea.HoldingRegister));
        Assert.Equal(30011, AddressConverter.ToDisplayAddress(10, 1, ModbusArea.InputRegister));
        Assert.Equal(10, AddressConverter.ToDisplayAddress(10, 0, ModbusArea.InputRegister));
    }

    [Fact]
    public void DataDecoder_BinaryWithBitLabels_ProducesActiveDescriptions()
    {
        var def = new RegisterDefinition
        {
            Id = "status_word",
            Name = "Durum",
            DataType = ModbusDataType.Binary,
            BitLabels = new Dictionary<string, string>
            {
                ["0"] = "Çalışıyor",
                ["1"] = "Hata Var",
                ["2"] = "Aşırı Sıcaklık"
            }
        };

        PollResult res = DataDecoder.DecodeRegister(def, [0b0101]);
        Assert.True(res.IsSuccess);
        Assert.Contains("B0:Çalışıyor", res.BitSummary);
        Assert.Contains("B2:Aşırı Sıcaklık", res.BitSummary);
        Assert.DoesNotContain("Hata Var", res.BitSummary);
    }

    [Fact]
    public void DataDecoder_AlarmThresholds_EvaluateLowAndHigh()
    {
        var def = new RegisterDefinition
        {
            Id = "temp",
            Name = "Sıcaklık",
            DataType = ModbusDataType.Float32,
            ByteOrder = ByteOrder.ABCD,
            Scale = 1.0,
            AlarmLow = 0.0,
            AlarmHigh = 85.0
        };

        PollResult normal = DataDecoder.DecodeRegister(def, EndianConverter.FromFloat32(45.0f, ByteOrder.ABCD));
        PollResult high = DataDecoder.DecodeRegister(def, EndianConverter.FromFloat32(90.0f, ByteOrder.ABCD));
        PollResult low = DataDecoder.DecodeRegister(def, EndianConverter.FromFloat32(-5.0f, ByteOrder.ABCD));

        Assert.Equal(AlarmState.Normal, normal.AlarmState);
        Assert.Equal(AlarmState.HighAlarm, high.AlarmState);
        Assert.Equal(AlarmState.LowAlarm, low.AlarmState);
    }

    [Fact]
    public void DataDecoder_InspectorSnapshot_ShowsMultipleTypesSimultaneously()
    {
        ushort[] regs = EndianConverter.FromFloat32(42.5f, ByteOrder.ABCD);
        InspectorSnapshot snap = DataDecoder.BuildInspectorSnapshot(regs);

        Assert.Equal("0x422A 0x0000", snap.RawHex);
        Assert.Equal("42.5", snap.Float32Abcd);
        Assert.Equal("16938", snap.UInt16);
    }
}
