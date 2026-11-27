using System.Buffers.Binary;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Core.Decoding;

/// <summary>
/// Centralized byte and word ordering converter for 16-bit, 32-bit, and 64-bit Modbus values.
/// Supports ABCD (Big Endian), DCBA (Little Endian), CDAB (Word Swap), and BADC (Byte Swap).
/// </summary>
public static class EndianConverter
{
    public static short ToInt16(ushort register, ByteOrder byteOrder = ByteOrder.ABCD)
    {
        ushort ordered = OrderWord(register, byteOrder);
        return unchecked((short)ordered);
    }

    public static ushort ToUInt16(ushort register, ByteOrder byteOrder = ByteOrder.ABCD)
        => OrderWord(register, byteOrder);

    public static int ToInt32(ReadOnlySpan<ushort> registers, ByteOrder byteOrder)
    {
        Span<byte> bigEndianBytes = stackalloc byte[4];
        ReorderRegistersToBigEndianBytes(registers[..2], byteOrder, bigEndianBytes);
        return BinaryPrimitives.ReadInt32BigEndian(bigEndianBytes);
    }

    public static uint ToUInt32(ReadOnlySpan<ushort> registers, ByteOrder byteOrder)
    {
        Span<byte> bigEndianBytes = stackalloc byte[4];
        ReorderRegistersToBigEndianBytes(registers[..2], byteOrder, bigEndianBytes);
        return BinaryPrimitives.ReadUInt32BigEndian(bigEndianBytes);
    }

    public static float ToFloat32(ReadOnlySpan<ushort> registers, ByteOrder byteOrder)
    {
        Span<byte> bigEndianBytes = stackalloc byte[4];
        ReorderRegistersToBigEndianBytes(registers[..2], byteOrder, bigEndianBytes);
        return BinaryPrimitives.ReadSingleBigEndian(bigEndianBytes);
    }

    public static double ToFloat64(ReadOnlySpan<ushort> registers, ByteOrder byteOrder)
    {
        Span<byte> bigEndianBytes = stackalloc byte[8];
        ReorderRegistersToBigEndianBytes(registers[..4], byteOrder, bigEndianBytes);
        return BinaryPrimitives.ReadDoubleBigEndian(bigEndianBytes);
    }

    public static ushort[] FromInt16(short value, ByteOrder byteOrder = ByteOrder.ABCD)
        => [OrderWord(unchecked((ushort)value), byteOrder)];

    public static ushort[] FromUInt16(ushort value, ByteOrder byteOrder = ByteOrder.ABCD)
        => [OrderWord(value, byteOrder)];

    public static ushort[] FromInt32(int value, ByteOrder byteOrder)
    {
        Span<byte> bigEndianBytes = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(bigEndianBytes, value);
        return BigEndianBytesToRegisters(bigEndianBytes, byteOrder);
    }

    public static ushort[] FromUInt32(uint value, ByteOrder byteOrder)
    {
        Span<byte> bigEndianBytes = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(bigEndianBytes, value);
        return BigEndianBytesToRegisters(bigEndianBytes, byteOrder);
    }

    public static ushort[] FromFloat32(float value, ByteOrder byteOrder)
    {
        Span<byte> bigEndianBytes = stackalloc byte[4];
        BinaryPrimitives.WriteSingleBigEndian(bigEndianBytes, value);
        return BigEndianBytesToRegisters(bigEndianBytes, byteOrder);
    }

    public static ushort[] FromFloat64(double value, ByteOrder byteOrder)
    {
        Span<byte> bigEndianBytes = stackalloc byte[8];
        BinaryPrimitives.WriteDoubleBigEndian(bigEndianBytes, value);
        return BigEndianBytesToRegisters(bigEndianBytes, byteOrder);
    }

    private static ushort OrderWord(ushort register, ByteOrder byteOrder)
    {
        bool swapBytes = byteOrder is ByteOrder.BADC or ByteOrder.DCBA;
        return swapBytes ? BinaryPrimitives.ReverseEndianness(register) : register;
    }

    private static void ReorderRegistersToBigEndianBytes(ReadOnlySpan<ushort> registers, ByteOrder byteOrder, Span<byte> destination)
    {
        bool reverseWords = byteOrder is ByteOrder.CDAB or ByteOrder.DCBA;
        bool swapBytesInWord = byteOrder is ByteOrder.BADC or ByteOrder.DCBA;

        int count = registers.Length;
        for (int i = 0; i < count; i++)
        {
            int srcIndex = reverseWords ? (count - 1 - i) : i;
            ushort word = registers[srcIndex];
            byte hi = (byte)(word >> 8);
            byte lo = (byte)(word & 0xFF);

            if (swapBytesInWord)
            {
                destination[i * 2] = lo;
                destination[i * 2 + 1] = hi;
            }
            else
            {
                destination[i * 2] = hi;
                destination[i * 2 + 1] = lo;
            }
        }
    }

    private static ushort[] BigEndianBytesToRegisters(ReadOnlySpan<byte> bigEndianBytes, ByteOrder byteOrder)
    {
        bool reverseWords = byteOrder is ByteOrder.CDAB or ByteOrder.DCBA;
        bool swapBytesInWord = byteOrder is ByteOrder.BADC or ByteOrder.DCBA;

        int count = bigEndianBytes.Length / 2;
        var registers = new ushort[count];
        for (int i = 0; i < count; i++)
        {
            byte b0 = bigEndianBytes[i * 2];
            byte b1 = bigEndianBytes[i * 2 + 1];
            ushort word = swapBytesInWord
                ? (ushort)((b1 << 8) | b0)
                : (ushort)((b0 << 8) | b1);

            int destIndex = reverseWords ? (count - 1 - i) : i;
            registers[destIndex] = word;
        }

        return registers;
    }
}
