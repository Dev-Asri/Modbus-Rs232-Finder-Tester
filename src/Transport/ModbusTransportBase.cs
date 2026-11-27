using System.Net.Sockets;
using ModbusStudio.Core.Interfaces;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Transport;

/// <summary>
/// Shared base transport providing async request locking, timeouts, retries, auto-reconnect,
/// and raw TX/RX frame capture events.
/// </summary>
public abstract class ModbusTransportBase : IModbusTransport
{
    private readonly SemaphoreSlim _ioLock = new(1, 1);
    private CancellationTokenSource? _sessionCts;
    private bool _disposed;
    private bool _isConnected;

    protected ModbusTransportBase(ModbusConnectionOptions options)
    {
        Options = options.Clone();
    }

    public ModbusConnectionOptions Options { get; }

    public bool IsConnected
    {
        get => _isConnected;
        protected set
        {
            if (_isConnected != value)
            {
                _isConnected = value;
                ConnectionStateChanged?.Invoke(this, value);
            }
        }
    }

    public event EventHandler<RawFrameRecord>? RawFrameCaptured;
    public event EventHandler<string>? StatusMessageRaised;
    public event EventHandler<bool>? ConnectionStateChanged;

    public async Task ConnectAsync(CancellationToken cancellationToken = default)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        await _ioLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            _sessionCts?.Cancel();
            _sessionCts?.Dispose();
            _sessionCts = new CancellationTokenSource();

            await DisconnectCoreAsync().ConfigureAwait(false);
            await ConnectCoreAsync(cancellationToken).ConfigureAwait(false);
            IsConnected = true;
            RaiseStatus("Bağlantı başarıyla kuruldu.");
        }
        finally
        {
            _ioLock.Release();
        }
    }

    public async Task DisconnectAsync(CancellationToken cancellationToken = default)
    {
        if (_disposed)
            return;

        try { _sessionCts?.Cancel(); } catch { }

        bool locked = await _ioLock.WaitAsync(TimeSpan.FromSeconds(2), cancellationToken).ConfigureAwait(false);
        try
        {
            await DisconnectCoreAsync().ConfigureAwait(false);
            IsConnected = false;
            RaiseStatus("Bağlantı kapatıldı.");
        }
        finally
        {
            if (locked)
                _ioLock.Release();
        }
    }

    public async Task<bool[]> ReadCoilsAsync(byte unitId, ushort startAddress, ushort count, CancellationToken cancellationToken = default)
    {
        byte[] pdu = ModbusProtocolCodec.BuildReadBitsPdu(ModbusFunctionCode.ReadCoils, startAddress, count);
        byte[] responsePdu = await SendWithRetryAsync(unitId, pdu, $"FC01 ReadCoils @{startAddress} x{count}", cancellationToken).ConfigureAwait(false);
        return ModbusProtocolCodec.ParseBitsResponse(responsePdu, (byte)ModbusFunctionCode.ReadCoils, count);
    }

    public async Task<bool[]> ReadDiscreteInputsAsync(byte unitId, ushort startAddress, ushort count, CancellationToken cancellationToken = default)
    {
        byte[] pdu = ModbusProtocolCodec.BuildReadBitsPdu(ModbusFunctionCode.ReadDiscreteInputs, startAddress, count);
        byte[] responsePdu = await SendWithRetryAsync(unitId, pdu, $"FC02 ReadDiscrete @{startAddress} x{count}", cancellationToken).ConfigureAwait(false);
        return ModbusProtocolCodec.ParseBitsResponse(responsePdu, (byte)ModbusFunctionCode.ReadDiscreteInputs, count);
    }

    public async Task<ushort[]> ReadHoldingRegistersAsync(byte unitId, ushort startAddress, ushort count, CancellationToken cancellationToken = default)
    {
        byte[] pdu = ModbusProtocolCodec.BuildReadRegistersPdu(ModbusFunctionCode.ReadHoldingRegisters, startAddress, count);
        byte[] responsePdu = await SendWithRetryAsync(unitId, pdu, $"FC03 ReadHolding @{startAddress} x{count}", cancellationToken).ConfigureAwait(false);
        return ModbusProtocolCodec.ParseRegistersResponse(responsePdu, (byte)ModbusFunctionCode.ReadHoldingRegisters, count);
    }

    public async Task<ushort[]> ReadInputRegistersAsync(byte unitId, ushort startAddress, ushort count, CancellationToken cancellationToken = default)
    {
        byte[] pdu = ModbusProtocolCodec.BuildReadRegistersPdu(ModbusFunctionCode.ReadInputRegisters, startAddress, count);
        byte[] responsePdu = await SendWithRetryAsync(unitId, pdu, $"FC04 ReadInput @{startAddress} x{count}", cancellationToken).ConfigureAwait(false);
        return ModbusProtocolCodec.ParseRegistersResponse(responsePdu, (byte)ModbusFunctionCode.ReadInputRegisters, count);
    }

    public async Task WriteSingleCoilAsync(byte unitId, ushort address, bool value, CancellationToken cancellationToken = default)
    {
        byte[] pdu = ModbusProtocolCodec.BuildWriteSingleCoilPdu(address, value);
        byte[] responsePdu = await SendWithRetryAsync(unitId, pdu, $"FC05 WriteCoil @{address}={value}", cancellationToken).ConfigureAwait(false);
        ModbusProtocolCodec.ValidateResponsePdu(responsePdu, (byte)ModbusFunctionCode.WriteSingleCoil);
    }

    public async Task WriteSingleRegisterAsync(byte unitId, ushort address, ushort value, CancellationToken cancellationToken = default)
    {
        byte[] pdu = ModbusProtocolCodec.BuildWriteSingleRegisterPdu(address, value);
        byte[] responsePdu = await SendWithRetryAsync(unitId, pdu, $"FC06 WriteReg @{address}=0x{value:X4}", cancellationToken).ConfigureAwait(false);
        ModbusProtocolCodec.ValidateResponsePdu(responsePdu, (byte)ModbusFunctionCode.WriteSingleRegister);
    }

    public async Task WriteMultipleCoilsAsync(byte unitId, ushort startAddress, IReadOnlyList<bool> values, CancellationToken cancellationToken = default)
    {
        byte[] pdu = ModbusProtocolCodec.BuildWriteMultipleCoilsPdu(startAddress, values);
        byte[] responsePdu = await SendWithRetryAsync(unitId, pdu, $"FC15 WriteCoils @{startAddress} x{values.Count}", cancellationToken).ConfigureAwait(false);
        ModbusProtocolCodec.ValidateResponsePdu(responsePdu, (byte)ModbusFunctionCode.WriteMultipleCoils);
    }

    public async Task WriteMultipleRegistersAsync(byte unitId, ushort startAddress, IReadOnlyList<ushort> values, CancellationToken cancellationToken = default)
    {
        byte[] pdu = ModbusProtocolCodec.BuildWriteMultipleRegistersPdu(startAddress, values);
        byte[] responsePdu = await SendWithRetryAsync(unitId, pdu, $"FC16 WriteRegs @{startAddress} x{values.Count}", cancellationToken).ConfigureAwait(false);
        ModbusProtocolCodec.ValidateResponsePdu(responsePdu, (byte)ModbusFunctionCode.WriteMultipleRegisters);
    }

    public async Task<DeviceIdentity> ReadDeviceIdentificationAsync(byte unitId, byte readDeviceIdCode = 0x01, byte objectId = 0x00, CancellationToken cancellationToken = default)
    {
        var mergedObjects = new Dictionary<byte, string>();
        byte currentObjId = objectId;
        byte conformity = 0;
        bool moreFollows;
        byte nextObjectId;
        int guard = 0;

        do
        {
            byte[] pdu = ModbusProtocolCodec.BuildReadDeviceIdPdu(readDeviceIdCode, currentObjId);
            byte[] responsePdu = await SendWithRetryAsync(unitId, pdu, $"FC43/14 DeviceId (obj=0x{currentObjId:X2})", cancellationToken).ConfigureAwait(false);
            DeviceIdentity partial = ModbusProtocolCodec.ParseDeviceIdentityResponse(responsePdu);
            conformity = partial.ConformityLevel;
            moreFollows = partial.MoreFollows;
            nextObjectId = partial.NextObjectId;

            foreach (var kvp in partial.AllObjects)
                mergedObjects[kvp.Key] = kvp.Value;

            currentObjId = nextObjectId;
            guard++;
        } while (moreFollows && guard < 16);

        return new DeviceIdentity
        {
            ConformityLevel = conformity,
            MoreFollows = false,
            NextObjectId = nextObjectId,
            VendorName = mergedObjects.GetValueOrDefault((byte)0x00, string.Empty),
            ProductCode = mergedObjects.GetValueOrDefault((byte)0x01, string.Empty),
            MajorMinorRevision = mergedObjects.GetValueOrDefault((byte)0x02, string.Empty),
            VendorUrl = mergedObjects.GetValueOrDefault((byte)0x03, string.Empty),
            ProductName = mergedObjects.GetValueOrDefault((byte)0x04, string.Empty),
            ModelName = mergedObjects.GetValueOrDefault((byte)0x05, string.Empty),
            UserApplicationName = mergedObjects.GetValueOrDefault((byte)0x06, string.Empty),
            AllObjects = mergedObjects
        };
    }

    private async Task<byte[]> SendWithRetryAsync(byte unitId, byte[] pdu, string summary, CancellationToken cancellationToken)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);
        using var sessionLink = _sessionCts is not null
            ? CancellationTokenSource.CreateLinkedTokenSource(cancellationToken, _sessionCts.Token)
            : CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        CancellationToken effectiveCt = sessionLink.Token;

        await _ioLock.WaitAsync(effectiveCt).ConfigureAwait(false);
        try
        {
            int attempts = Math.Max(1, Options.RetryCount + 1);
            Exception? lastException = null;

            for (int attempt = 1; attempt <= attempts; attempt++)
            {
                effectiveCt.ThrowIfCancellationRequested();

                if (!IsConnected)
                {
                    if (!Options.AutoReconnect)
                        throw new InvalidOperationException("Bağlantı açık değil.");

                    await ReconnectCoreAsync(effectiveCt).ConfigureAwait(false);
                }

                using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(effectiveCt);
                timeoutCts.CancelAfter(Math.Max(50, Options.TimeoutMs));

                try
                {
                    return await SendAndReceivePduAsync(unitId, pdu, summary, timeoutCts.Token).ConfigureAwait(false);
                }
                catch (ModbusProtocolException)
                {
                    // Protocol exception (01..04) is a valid device reply; do not retry or reconnect.
                    throw;
                }
                catch (OperationCanceledException) when (effectiveCt.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex) when (ex is OperationCanceledException or TimeoutException or IOException or SocketException or InvalidOperationException)
                {
                    lastException = ex is OperationCanceledException
                        ? new TimeoutException($"Zaman aşımı ({Options.TimeoutMs} ms): {summary}", ex)
                        : ex;

                    RaiseStatus($"İletişim hatası (Deneme {attempt}/{attempts}): {lastException.Message}");

                    if (ex is IOException or SocketException or InvalidOperationException)
                    {
                        IsConnected = false;
                        await DisconnectCoreAsync().ConfigureAwait(false);
                    }

                    if (attempt < attempts && Options.AutoReconnect && !IsConnected)
                    {
                        await Task.Delay(Math.Clamp(Options.ReconnectDelayMs, 100, 10000), effectiveCt).ConfigureAwait(false);
                        try
                        {
                            await ReconnectCoreAsync(effectiveCt).ConfigureAwait(false);
                        }
                        catch (Exception reconnectEx)
                        {
                            lastException = reconnectEx;
                            RaiseStatus($"Yeniden bağlanma başarısız: {reconnectEx.Message}");
                        }
                    }
                }
            }

            throw lastException ?? new TimeoutException("İstek başarısız oldu.");
        }
        finally
        {
            _ioLock.Release();
        }
    }

    private async Task ReconnectCoreAsync(CancellationToken cancellationToken)
    {
        RaiseStatus("Yeniden bağlanılıyor...");
        await DisconnectCoreAsync().ConfigureAwait(false);
        await ConnectCoreAsync(cancellationToken).ConfigureAwait(false);
        IsConnected = true;
        RaiseStatus("Yeniden bağlantı başarılı.");
    }

    protected void EmitRawFrame(
        FrameDirection direction,
        ModbusTransportKind transportKind,
        byte unitId,
        byte[] rawBytes,
        int headerBytesCount,
        int checksumBytesCount,
        string summary)
    {
        RawFrameCaptured?.Invoke(this, new RawFrameRecord
        {
            Timestamp = DateTimeOffset.Now,
            Direction = direction,
            TransportKind = transportKind,
            UnitId = unitId,
            RawBytes = rawBytes,
            HeaderBytesCount = headerBytesCount,
            ChecksumBytesCount = checksumBytesCount,
            Summary = summary
        });
    }

    protected void RaiseStatus(string message) => StatusMessageRaised?.Invoke(this, message);

    protected static async Task ReadExactAsync(Stream stream, byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        int totalRead = 0;
        while (totalRead < count)
        {
            int read = await stream.ReadAsync(buffer.AsMemory(offset + totalRead, count - totalRead), cancellationToken)
                .AsTask()
                .WaitAsync(cancellationToken)
                .ConfigureAwait(false);
            if (read == 0)
                throw new IOException("Uzak bağlantı akışı kapandı.");

            totalRead += read;
        }
    }

    protected abstract Task ConnectCoreAsync(CancellationToken cancellationToken);
    protected abstract Task DisconnectCoreAsync();
    protected abstract Task<byte[]> SendAndReceivePduAsync(byte unitId, byte[] pdu, string summary, CancellationToken cancellationToken);

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        _disposed = true;
        try { _sessionCts?.Cancel(); } catch { }

        bool locked = await _ioLock.WaitAsync(TimeSpan.FromSeconds(2)).ConfigureAwait(false);
        try
        {
            await DisconnectCoreAsync().ConfigureAwait(false);
            IsConnected = false;
        }
        finally
        {
            if (locked)
                _ioLock.Release();
            _ioLock.Dispose();
            try { _sessionCts?.Dispose(); } catch { }
        }
        GC.SuppressFinalize(this);
    }
}
