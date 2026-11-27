using ModbusStudio.Core.Decoding;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Tests;

public sealed class EndianConverterTests
{
    [Theory]
    [InlineData(ByteOrder.ABCD, new ushort[] { 0x422A, 0x0000 })] // 42.5f IEEE 754 = 0x422A0000
    [InlineData(ByteOrder.CDAB, new ushort[] { 0x0000, 0x422A })]
    [InlineData(ByteOrder.BADC, new ushort[] { 0x2A42, 0x0000 })]
    [InlineData(ByteOrder.DCBA, new ushort[] { 0x0000, 0x2A42 })]
    public void Float32_AllFourByteOrders_DecodeAndEncodeCorrectly(ByteOrder order, ushort[] registers)
    {
        float decoded = EndianConverter.ToFloat32(registers, order);
        Assert.Equal(42.5f, decoded, precision: 5);

        ushort[] encoded = EndianConverter.FromFloat32(42.5f, order);
        Assert.Equal(registers, encoded);
    }

    [Theory]
    [InlineData(ByteOrder.ABCD, 0x1234, 0x5678)]
    [InlineData(ByteOrder.CDAB, 0x5678, 0x1234)]
    [InlineData(ByteOrder.BADC, 0x3412, 0x7856)]
    [InlineData(ByteOrder.DCBA, 0x7856, 0x3412)]
    public void Int32AndUInt32_AllFourByteOrders_DecodeAndEncodeCorrectly(ByteOrder order, ushort r0, ushort r1)
    {
        ushort[] regs = [r0, r1];
        const uint expectedUInt = 0x12345678u;
        const int expectedInt = 0x12345678;

        Assert.Equal(expectedUInt, EndianConverter.ToUInt32(regs, order));
        Assert.Equal(expectedInt, EndianConverter.ToInt32(regs, order));
        Assert.Equal(regs, EndianConverter.FromUInt32(expectedUInt, order));
        Assert.Equal(regs, EndianConverter.FromInt32(expectedInt, order));
    }

    [Fact]
    public void Int32_NegativeValue_RoundTripsAcrossAllModes()
    {
        const int value = -123456789;
        foreach (ByteOrder order in Enum.GetValues<ByteOrder>())
        {
            ushort[] regs = EndianConverter.FromInt32(value, order);
            int decoded = EndianConverter.ToInt32(regs, order);
            Assert.Equal(value, decoded);
        }
    }

    [Fact]
    public void Float64_AllFourByteOrders_RoundTripCorrectly()
    {
        const double expected = 9876.543210123;
        foreach (ByteOrder order in Enum.GetValues<ByteOrder>())
        {
            ushort[] regs = EndianConverter.FromFloat64(expected, order);
            Assert.Equal(4, regs.Length);
            double decoded = EndianConverter.ToFloat64(regs, order);
            Assert.Equal(expected, decoded, precision: 9);
        }
    }

    [Fact]
    public void Int16AndUInt16_ByteSwapOrders_WorkCorrectly()
    {
        Assert.Equal((ushort)0x1234, EndianConverter.ToUInt16(0x1234, ByteOrder.ABCD));
        Assert.Equal((ushort)0x3412, EndianConverter.ToUInt16(0x1234, ByteOrder.DCBA));
        Assert.Equal((short)-1, EndianConverter.ToInt16(0xFFFF, ByteOrder.ABCD));
    }
}
