using System.Buffers.Binary;
using System.Net.Sockets;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Transport;

/// <summary>
/// Asynchronous Modbus TCP transport using a 7-byte MBAP header.
/// </summary>
public sealed class ModbusTcpTransport : ModbusTransportBase
{
    private TcpClient? _client;
    private NetworkStream? _stream;
    private ushort _transactionId;

    public ModbusTcpTransport(ModbusConnectionOptions options) : base(options)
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
            throw new IOException("TCP akışı bağlı değil.");

        ushort txId = ++_transactionId;
        var adu = new byte[7 + pdu.Length];
        BinaryPrimitives.WriteUInt16BigEndian(adu.AsSpan(0, 2), txId);
        BinaryPrimitives.WriteUInt16BigEndian(adu.AsSpan(2, 2), 0); // Protocol ID = 0
        BinaryPrimitives.WriteUInt16BigEndian(adu.AsSpan(4, 2), (ushort)(1 + pdu.Length));
        adu[6] = unitId;
        pdu.CopyTo(adu.AsSpan(7));

        EmitRawFrame(FrameDirection.Tx, ModbusTransportKind.Tcp, unitId, adu, 7, 0, summary);
        await _stream.WriteAsync(adu, cancellationToken).ConfigureAwait(false);
        await _stream.FlushAsync(cancellationToken).ConfigureAwait(false);

        var mbap = new byte[7];
        await ReadExactAsync(_stream, mbap, 0, 7, cancellationToken).ConfigureAwait(false);

        ushort rxTxId = BinaryPrimitives.ReadUInt16BigEndian(mbap.AsSpan(0, 2));
        ushort remainingLength = BinaryPrimitives.ReadUInt16BigEndian(mbap.AsSpan(4, 2));
        if (remainingLength < 2 || remainingLength > 260)
            throw new ModbusProtocolException($"Geçersiz MBAP uzunluğu: {remainingLength}");

        int pduLen = remainingLength - 1;
        var rxAdu = new byte[7 + pduLen];
        mbap.CopyTo(rxAdu, 0);
        await ReadExactAsync(_stream, rxAdu, 7, pduLen, cancellationToken).ConfigureAwait(false);

        EmitRawFrame(FrameDirection.Rx, ModbusTransportKind.Tcp, rxAdu[6], rxAdu, 7, 0, summary);

        if (rxTxId != txId)
            throw new ModbusProtocolException($"MBAP Transaction ID uyuşmazlığı (beklenen: {txId}, gelen: {rxTxId}).");

        return rxAdu.AsSpan(7).ToArray();
    }
}
