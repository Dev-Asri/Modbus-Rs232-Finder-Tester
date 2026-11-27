using System.Buffers.Binary;
using System.Text;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Transport;

/// <summary>
/// Builds and parses Modbus PDU payloads, CRC-16 (RTU), and LRC (ASCII) checksums.
/// </summary>
public static class ModbusProtocolCodec
{
    public static byte[] BuildReadBitsPdu(ModbusFunctionCode fc, ushort startAddress, ushort count)
    {
        if (count is < 1 or > 2000)
            throw new ArgumentOutOfRangeException(nameof(count), "Coil/Discrete Input okuma adedi 1..2000 aralığında olmalıdır.");

        var pdu = new byte[5];
        pdu[0] = (byte)fc;
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(1, 2), startAddress);
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(3, 2), count);
        return pdu;
    }

    public static byte[] BuildReadRegistersPdu(ModbusFunctionCode fc, ushort startAddress, ushort count)
    {
        if (count is < 1 or > 125)
            throw new ArgumentOutOfRangeException(nameof(count), "Register okuma adedi 1..125 aralığında olmalıdır.");

        var pdu = new byte[5];
        pdu[0] = (byte)fc;
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(1, 2), startAddress);
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(3, 2), count);
        return pdu;
    }

    public static byte[] BuildWriteSingleCoilPdu(ushort address, bool value)
    {
        var pdu = new byte[5];
        pdu[0] = (byte)ModbusFunctionCode.WriteSingleCoil;
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(1, 2), address);
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(3, 2), value ? (ushort)0xFF00 : (ushort)0x0000);
        return pdu;
    }

    public static byte[] BuildWriteSingleRegisterPdu(ushort address, ushort value)
    {
        var pdu = new byte[5];
        pdu[0] = (byte)ModbusFunctionCode.WriteSingleRegister;
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(1, 2), address);
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(3, 2), value);
        return pdu;
    }

    public static byte[] BuildWriteMultipleCoilsPdu(ushort startAddress, IReadOnlyList<bool> values)
    {
        if (values.Count is < 1 or > 1968)
            throw new ArgumentOutOfRangeException(nameof(values), "Çoklu coil yazma adedi 1..1968 aralığında olmalıdır.");

        int byteCount = (values.Count + 7) / 8;
        var pdu = new byte[6 + byteCount];
        pdu[0] = (byte)ModbusFunctionCode.WriteMultipleCoils;
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(1, 2), startAddress);
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(3, 2), (ushort)values.Count);
        pdu[5] = (byte)byteCount;

        for (int i = 0; i < values.Count; i++)
        {
            if (values[i])
                pdu[6 + (i / 8)] |= (byte)(1 << (i % 8));
        }

        return pdu;
    }

    public static byte[] BuildWriteMultipleRegistersPdu(ushort startAddress, IReadOnlyList<ushort> values)
    {
        if (values.Count is < 1 or > 123)
            throw new ArgumentOutOfRangeException(nameof(values), "Çoklu register yazma adedi 1..123 aralığında olmalıdır.");

        int byteCount = values.Count * 2;
        var pdu = new byte[6 + byteCount];
        pdu[0] = (byte)ModbusFunctionCode.WriteMultipleRegisters;
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(1, 2), startAddress);
        BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(3, 2), (ushort)values.Count);
        pdu[5] = (byte)byteCount;

        for (int i = 0; i < values.Count; i++)
            BinaryPrimitives.WriteUInt16BigEndian(pdu.AsSpan(6 + i * 2, 2), values[i]);

        return pdu;
    }

    public static byte[] BuildReadDeviceIdPdu(byte readDeviceIdCode = 0x01, byte objectId = 0x00)
        => [(byte)ModbusFunctionCode.EncapsulatedInterfaceTransport, 0x0E, readDeviceIdCode, objectId];

    public static void ValidateResponsePdu(ReadOnlySpan<byte> pdu, byte expectedFunctionCode)
    {
        if (pdu.Length < 2)
            throw new ModbusProtocolException("Geçersiz Modbus PDU uzunluğu.");

        byte fc = pdu[0];
        if (fc == (byte)(expectedFunctionCode | 0x80))
            throw new ModbusProtocolException(expectedFunctionCode, pdu[1]);

        if (fc != expectedFunctionCode)
            throw new ModbusProtocolException($"Beklenmeyen fonksiyon kodu alındı: 0x{fc:X2} (beklenen: 0x{expectedFunctionCode:X2}).");
    }

    public static bool[] ParseBitsResponse(ReadOnlySpan<byte> pdu, byte expectedFunctionCode, ushort expectedCount)
    {
        ValidateResponsePdu(pdu, expectedFunctionCode);
        byte byteCount = pdu[1];
        if (pdu.Length < 2 + byteCount)
            throw new ModbusProtocolException("Eksik bit yanıtı alındı.");

        var bits = new bool[expectedCount];
        for (int i = 0; i < expectedCount; i++)
        {
            int byteIndex = 2 + (i / 8);
            int bitOffset = i % 8;
            bits[i] = (pdu[byteIndex] & (1 << bitOffset)) != 0;
        }

        return bits;
    }

    public static ushort[] ParseRegistersResponse(ReadOnlySpan<byte> pdu, byte expectedFunctionCode, ushort expectedCount)
    {
        ValidateResponsePdu(pdu, expectedFunctionCode);
        byte byteCount = pdu[1];
        if (byteCount != expectedCount * 2 || pdu.Length < 2 + byteCount)
            throw new ModbusProtocolException($"Register yanıt uzunluğu uyumsuz (beklenen byte: {expectedCount * 2}, gelen: {byteCount}).");

        var registers = new ushort[expectedCount];
        for (int i = 0; i < expectedCount; i++)
            registers[i] = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(2 + i * 2, 2));

        return registers;
    }

    public static DeviceIdentity ParseDeviceIdentityResponse(ReadOnlySpan<byte> pdu)
    {
        ValidateResponsePdu(pdu, (byte)ModbusFunctionCode.EncapsulatedInterfaceTransport);
        if (pdu.Length < 7 || pdu[1] != 0x0E)
            throw new ModbusProtocolException("Geçersiz FC 43/14 (MEI 0x0E) yanıt çerçevesi.");

        byte conformity = pdu[3];
        bool moreFollows = pdu[4] != 0x00;
        byte nextObjId = pdu[5];
        byte numObjects = pdu[6];

        var objects = new Dictionary<byte, string>();
        int offset = 7;
        for (int i = 0; i < numObjects && offset + 2 <= pdu.Length; i++)
        {
            byte objId = pdu[offset++];
            byte objLen = pdu[offset++];
            if (offset + objLen > pdu.Length)
                break;

            string text = Encoding.ASCII.GetString(pdu.Slice(offset, objLen));
            objects[objId] = text;
            offset += objLen;
        }

        return new DeviceIdentity
        {
            ConformityLevel = conformity,
            MoreFollows = moreFollows,
            NextObjectId = nextObjId,
            VendorName = objects.GetValueOrDefault((byte)0x00, string.Empty),
            ProductCode = objects.GetValueOrDefault((byte)0x01, string.Empty),
            MajorMinorRevision = objects.GetValueOrDefault((byte)0x02, string.Empty),
            VendorUrl = objects.GetValueOrDefault((byte)0x03, string.Empty),
            ProductName = objects.GetValueOrDefault((byte)0x04, string.Empty),
            ModelName = objects.GetValueOrDefault((byte)0x05, string.Empty),
            UserApplicationName = objects.GetValueOrDefault((byte)0x06, string.Empty),
            AllObjects = objects
        };
    }

    public static ushort ComputeCrc16(ReadOnlySpan<byte> data)
    {
        ushort crc = 0xFFFF;
        foreach (byte b in data)
        {
            crc ^= b;
            for (int bit = 0; bit < 8; bit++)
            {
                bool lsb = (crc & 0x0001) != 0;
                crc >>= 1;
                if (lsb)
                    crc ^= 0xA001;
            }
        }
        return crc;
    }

    public static byte[] BuildRtuAdu(byte unitId, ReadOnlySpan<byte> pdu)
    {
        var adu = new byte[1 + pdu.Length + 2];
        adu[0] = unitId;
        pdu.CopyTo(adu.AsSpan(1));
        ushort crc = ComputeCrc16(adu.AsSpan(0, 1 + pdu.Length));
        BinaryPrimitives.WriteUInt16LittleEndian(adu.AsSpan(1 + pdu.Length, 2), crc);
        return adu;
    }

    public static void ValidateRtuCrc(ReadOnlySpan<byte> adu)
    {
        if (adu.Length < 4)
            throw new ModbusProtocolException("RTU çerçevesi çok kısa.");

        ushort computed = ComputeCrc16(adu[..^2]);
        ushort received = BinaryPrimitives.ReadUInt16LittleEndian(adu[^2..]);
        if (computed != received)
            throw new ModbusProtocolException($"RTU CRC-16 doğrulama hatası (beklenen: 0x{computed:X4}, alınan: 0x{received:X4}).");
    }

    public static byte ComputeLrc(ReadOnlySpan<byte> data)
    {
        int sum = 0;
        foreach (byte b in data)
            sum = (sum + b) & 0xFF;

        return (byte)((-sum) & 0xFF);
    }

    public static byte[] BuildAsciiAduBytes(byte unitId, ReadOnlySpan<byte> pdu)
    {
        var binary = new byte[1 + pdu.Length + 1];
        binary[0] = unitId;
        pdu.CopyTo(binary.AsSpan(1));
        binary[^1] = ComputeLrc(binary.AsSpan(0, 1 + pdu.Length));

        var sb = new StringBuilder(1 + binary.Length * 2 + 2);
        sb.Append(':');
        foreach (byte b in binary)
            sb.Append(b.ToString("X2"));
        sb.Append("\r\n");
        return Encoding.ASCII.GetBytes(sb.ToString());
    }

    public static byte[] ParseAsciiAduToBinary(ReadOnlySpan<byte> asciiBytes)
    {
        string text = Encoding.ASCII.GetString(asciiBytes).Trim();
        if (!text.StartsWith(':') || text.Length < 9 || (text.Length - 1) % 2 != 0)
            throw new ModbusProtocolException("Geçersiz Modbus ASCII çerçevesi.");

        string hex = text[1..];
        var binary = Convert.FromHexString(hex);
        byte expectedLrc = ComputeLrc(binary.AsSpan(0, binary.Length - 1));
        byte actualLrc = binary[^1];
        if (expectedLrc != actualLrc)
            throw new ModbusProtocolException($"ASCII LRC doğrulama hatası (beklenen: 0x{expectedLrc:X2}, alınan: 0x{actualLrc:X2}).");

        return binary;
    }
}
