using System.IO.Ports;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Transport;

/// <summary>
/// Asynchronous Modbus ASCII transport (:HEX...LRC\r\n) over COM serial ports.
/// </summary>
public sealed class ModbusAsciiTransport : ModbusSerialTransportBase
{
    public ModbusAsciiTransport(ModbusConnectionOptions options) : base(options)
    {
    }

    protected override async Task<byte[]> SendAndReceivePduAsync(byte unitId, byte[] pdu, string summary, CancellationToken cancellationToken)
    {
        if (SerialPort is null || !SerialPort.IsOpen)
            throw new IOException("Seri port açık değil.");

        SerialPort.DiscardInBuffer();
        byte[] txAdu = ModbusProtocolCodec.BuildAsciiAduBytes(unitId, pdu);
        EmitRawFrame(FrameDirection.Tx, ModbusTransportKind.Ascii, unitId, txAdu, 1, 4, summary);

        await WriteSerialBytesAsync(SerialPort, txAdu, cancellationToken).ConfigureAwait(false);

        byte[] rxAscii = await ReadAsciiFrameAsync(SerialPort, cancellationToken).ConfigureAwait(false);
        byte[] binary = ModbusProtocolCodec.ParseAsciiAduToBinary(rxAscii);
        EmitRawFrame(FrameDirection.Rx, ModbusTransportKind.Ascii, binary[0], rxAscii, 1, 4, summary);

        if (binary[0] != unitId)
            throw new ModbusProtocolException($"ASCII Unit ID uyuşmazlığı (beklenen: {unitId}, gelen: {binary[0]}).");

        return binary.AsSpan(1, binary.Length - 2).ToArray();
    }

    private static async Task<byte[]> ReadAsciiFrameAsync(SerialPort port, CancellationToken cancellationToken)
    {
        var frame = new List<byte>(128);
        var single = new byte[1];
        bool started = false;

        while (frame.Count < 520)
        {
            await ReadSerialBytesAsync(port, single, 0, 1, cancellationToken).ConfigureAwait(false);

            byte b = single[0];
            if (!started)
            {
                if (b == (byte)':')
                {
                    started = true;
                    frame.Add(b);
                }
                continue;
            }

            frame.Add(b);
            if (b == (byte)'\n' && frame.Count >= 2 && frame[^2] == (byte)'\r')
                return frame.ToArray();
        }

        throw new ModbusProtocolException("ASCII çerçevesi maksimum uzunluğu aştı.");
    }
}

/// <summary>
/// Factory creating the appropriate <see cref="ModbusStudio.Core.Interfaces.IModbusTransport"/> implementation.
/// </summary>
public static class ModbusTransportFactory
{
    public static ModbusTransportBase Create(ModbusConnectionOptions options) => options.TransportKind switch
    {
        ModbusTransportKind.Tcp => new ModbusTcpTransport(options),
        ModbusTransportKind.Rtu => new ModbusRtuTransport(options),
        ModbusTransportKind.RtuOverTcp => new ModbusRtuOverTcpTransport(options),
        ModbusTransportKind.Ascii => new ModbusAsciiTransport(options),
        _ => throw new NotSupportedException($"Desteklenmeyen aktarım türü: {options.TransportKind}")
    };
}
