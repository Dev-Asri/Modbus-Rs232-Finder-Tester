using System.IO.Ports;
using System.Net.Sockets;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Transport;

/// <summary>
/// Shared helper for reading RTU frames from any async <see cref="Stream"/>.
/// </summary>
internal static class RtuFrameReader
{
    public static async Task<byte[]> ReadRtuAduAsync(Stream stream, CancellationToken cancellationToken)
    {
        var prefix = new byte[3];
        await ReadExactLocalAsync(stream, prefix, 0, 3, cancellationToken).ConfigureAwait(false);

        byte unitId = prefix[0];
        byte fc = prefix[1];
        byte b2 = prefix[2];

        if ((fc & 0x80) != 0)
        {
            var excAdu = new byte[5];
            prefix.CopyTo(excAdu, 0);
            await ReadExactLocalAsync(stream, excAdu, 3, 2, cancellationToken).ConfigureAwait(false);
            ModbusProtocolCodec.ValidateRtuCrc(excAdu);
            return excAdu;
        }

        if (fc is 1 or 2 or 3 or 4)
        {
            int total = 3 + b2 + 2;
            var adu = new byte[total];
            prefix.CopyTo(adu, 0);
            await ReadExactLocalAsync(stream, adu, 3, b2 + 2, cancellationToken).ConfigureAwait(false);
            ModbusProtocolCodec.ValidateRtuCrc(adu);
            return adu;
        }

        if (fc is 5 or 6 or 15 or 16)
        {
            var adu = new byte[8];
            prefix.CopyTo(adu, 0);
            await ReadExactLocalAsync(stream, adu, 3, 5, cancellationToken).ConfigureAwait(false);
            ModbusProtocolCodec.ValidateRtuCrc(adu);
            return adu;
        }

        if (fc == (byte)ModbusFunctionCode.EncapsulatedInterfaceTransport)
        {
            var buffer = new List<byte>(64);
            buffer.AddRange(prefix);

            var restHeader = new byte[5];
            await ReadExactLocalAsync(stream, restHeader, 0, 5, cancellationToken).ConfigureAwait(false);
            buffer.AddRange(restHeader);

            byte numObjects = restHeader[4];
            for (int i = 0; i < numObjects; i++)
            {
                var objHdr = new byte[2];
                await ReadExactLocalAsync(stream, objHdr, 0, 2, cancellationToken).ConfigureAwait(false);
                buffer.AddRange(objHdr);

                int objLen = objHdr[1];
                if (objLen > 0)
                {
                    var objVal = new byte[objLen];
                    await ReadExactLocalAsync(stream, objVal, 0, objLen, cancellationToken).ConfigureAwait(false);
                    buffer.AddRange(objVal);
                }
            }

            var crcBytes = new byte[2];
            await ReadExactLocalAsync(stream, crcBytes, 0, 2, cancellationToken).ConfigureAwait(false);
            buffer.AddRange(crcBytes);

            var adu = buffer.ToArray();
            ModbusProtocolCodec.ValidateRtuCrc(adu);
            return adu;
        }

        throw new ModbusProtocolException($"RTU yanıtında desteklenmeyen fonksiyon kodu: 0x{fc:X2} (Unit {unitId}).");
    }

    private static async Task ReadExactLocalAsync(Stream stream, byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        int totalRead = 0;
        while (totalRead < count)
        {
            int read = await stream.ReadAsync(buffer.AsMemory(offset + totalRead, count - totalRead), cancellationToken)
                .AsTask()
                .WaitAsync(cancellationToken)
                .ConfigureAwait(false);
            if (read == 0)
                throw new IOException("Haberleşme akışı kapandı.");
            totalRead += read;
        }
    }
    public static async Task<byte[]> ReadRtuAduFromSerialPortAsync(SerialPort port, CancellationToken cancellationToken)
    {
        var prefix = new byte[3];
        await ModbusSerialTransportBase.ReadSerialBytesAsync(port, prefix, 0, 3, cancellationToken).ConfigureAwait(false);

        byte unitId = prefix[0];
        byte fc = prefix[1];
        byte b2 = prefix[2];

        if ((fc & 0x80) != 0)
        {
            var excAdu = new byte[5];
            prefix.CopyTo(excAdu, 0);
            await ModbusSerialTransportBase.ReadSerialBytesAsync(port, excAdu, 3, 2, cancellationToken).ConfigureAwait(false);
            ModbusProtocolCodec.ValidateRtuCrc(excAdu);
            return excAdu;
        }

        if (fc is 1 or 2 or 3 or 4)
        {
            int total = 3 + b2 + 2;
            var adu = new byte[total];
            prefix.CopyTo(adu, 0);
            await ModbusSerialTransportBase.ReadSerialBytesAsync(port, adu, 3, b2 + 2, cancellationToken).ConfigureAwait(false);
            ModbusProtocolCodec.ValidateRtuCrc(adu);
            return adu;
        }

        if (fc is 5 or 6 or 15 or 16)
        {
            var adu = new byte[8];
            prefix.CopyTo(adu, 0);
            await ModbusSerialTransportBase.ReadSerialBytesAsync(port, adu, 3, 5, cancellationToken).ConfigureAwait(false);
            ModbusProtocolCodec.ValidateRtuCrc(adu);
            return adu;
        }

        if (fc == (byte)ModbusFunctionCode.EncapsulatedInterfaceTransport)
        {
            var buffer = new List<byte>(64);
            buffer.AddRange(prefix);

            var restHeader = new byte[5];
            await ModbusSerialTransportBase.ReadSerialBytesAsync(port, restHeader, 0, 5, cancellationToken).ConfigureAwait(false);
            buffer.AddRange(restHeader);

            byte numObjects = restHeader[4];
            for (int i = 0; i < numObjects; i++)
            {
                var objHdr = new byte[2];
                await ModbusSerialTransportBase.ReadSerialBytesAsync(port, objHdr, 0, 2, cancellationToken).ConfigureAwait(false);
                buffer.AddRange(objHdr);

                int objLen = objHdr[1];
                if (objLen > 0)
                {
                    var objVal = new byte[objLen];
                    await ModbusSerialTransportBase.ReadSerialBytesAsync(port, objVal, 0, objLen, cancellationToken).ConfigureAwait(false);
                    buffer.AddRange(objVal);
                }
            }

            var crcBytes = new byte[2];
            await ModbusSerialTransportBase.ReadSerialBytesAsync(port, crcBytes, 0, 2, cancellationToken).ConfigureAwait(false);
            buffer.AddRange(crcBytes);

            var adu = buffer.ToArray();
            ModbusProtocolCodec.ValidateRtuCrc(adu);
            return adu;
        }

        throw new ModbusProtocolException($"RTU yanıtında desteklenmeyen fonksiyon kodu: 0x{fc:X2} (Unit {unitId}).");
    }
}

/// <summary>
/// Asynchronous Modbus RTU transport over COM serial ports.
/// </summary>
public sealed class ModbusRtuTransport : ModbusSerialTransportBase
{
    public ModbusRtuTransport(ModbusConnectionOptions options) : base(options)
    {
    }

    public static string[] GetAvailablePorts()
        => SerialPort.GetPortNames().OrderBy(p => p, StringComparer.OrdinalIgnoreCase).ToArray();

    protected override async Task<byte[]> SendAndReceivePduAsync(byte unitId, byte[] pdu, string summary, CancellationToken cancellationToken)
    {
        if (SerialPort is null || !SerialPort.IsOpen)
            throw new IOException("Seri port açık değil.");

        SerialPort.DiscardInBuffer();
        byte[] txAdu = ModbusProtocolCodec.BuildRtuAdu(unitId, pdu);
        EmitRawFrame(FrameDirection.Tx, ModbusTransportKind.Rtu, unitId, txAdu, 1, 2, summary);

        await WriteSerialBytesAsync(SerialPort, txAdu, cancellationToken).ConfigureAwait(false);

        byte[] rxAdu = await RtuFrameReader.ReadRtuAduFromSerialPortAsync(SerialPort, cancellationToken).ConfigureAwait(false);
        EmitRawFrame(FrameDirection.Rx, ModbusTransportKind.Rtu, rxAdu[0], rxAdu, 1, 2, summary);

        if (rxAdu[0] != unitId)
            throw new ModbusProtocolException($"RTU Unit ID uyuşmazlığı (beklenen: {unitId}, gelen: {rxAdu[0]}).");

        return rxAdu.AsSpan(1, rxAdu.Length - 3).ToArray();
    }
}

/// <summary>
/// Asynchronous Modbus RTU-over-TCP transport (raw RTU frames with CRC-16 over TCP socket).
/// </summary>
public sealed class ModbusRtuOverTcpTransport : ModbusTransportBase
{
    private TcpClient? _client;
    private NetworkStream? _stream;

    public ModbusRtuOverTcpTransport(ModbusConnectionOptions options) : base(options)
    {
    }

    protected override async Task ConnectCoreAsync(CancellationToken cancellationToken)
    {
        var client = new TcpClient { NoDelay = true };
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(Math.Max(200, Options.TimeoutMs));

        try
        {
            await client.ConnectAsync(Options.Host, Options.Port, timeoutCts.Token).ConfigureAwait(false);
            _client = client;
            _stream = client.GetStream();
        }
        catch
        {
            client.Dispose();
            throw;
        }
    }

    protected override Task DisconnectCoreAsync()
    {
        _stream?.Dispose();
        _stream = null;
        _client?.Dispose();
        _client = null;
        return Task.CompletedTask;
    }

    protected override async Task<byte[]> SendAndReceivePduAsync(byte unitId, byte[] pdu, string summary, CancellationToken cancellationToken)
    {
        if (_stream is null)
            throw new IOException("RTU over TCP akışı bağlı değil.");

        byte[] txAdu = ModbusProtocolCodec.BuildRtuAdu(unitId, pdu);
        EmitRawFrame(FrameDirection.Tx, ModbusTransportKind.RtuOverTcp, unitId, txAdu, 1, 2, summary);

        await _stream.WriteAsync(txAdu, cancellationToken).ConfigureAwait(false);
        await _stream.FlushAsync(cancellationToken).ConfigureAwait(false);

        byte[] rxAdu = await RtuFrameReader.ReadRtuAduAsync(_stream, cancellationToken).ConfigureAwait(false);
        EmitRawFrame(FrameDirection.Rx, ModbusTransportKind.RtuOverTcp, rxAdu[0], rxAdu, 1, 2, summary);

        if (rxAdu[0] != unitId)
            throw new ModbusProtocolException($"RTU Unit ID uyuşmazlığı (beklenen: {unitId}, gelen: {rxAdu[0]}).");

        return rxAdu.AsSpan(1, rxAdu.Length - 3).ToArray();
    }
}
