using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;
using ModbusStudio.Core.Decoding;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Simulator;

/// <summary>
/// Built-in asynchronous Modbus TCP Slave simulator with live telemetry updates,
/// FC 01-16 support, FC 43/14 device identification, and SunSpec registers.
/// </summary>
public sealed class BuiltInModbusSlave : IAsyncDisposable, IDisposable
{
    private readonly ConcurrentDictionary<ushort, bool> _coils = new();
    private readonly ConcurrentDictionary<ushort, bool> _discreteInputs = new();
    private readonly ConcurrentDictionary<ushort, ushort> _holdingRegisters = new();
    private readonly ConcurrentDictionary<ushort, ushort> _inputRegisters = new();
    private readonly Dictionary<byte, string> _deviceIdentityObjects = new()
    {
        [0x00] = "SampleCorp",
        [0x01] = "PM-100",
        [0x02] = "1.0",
        [0x03] = "https://samplecorp.local",
        [0x04] = "Örnek Enerji Analizörü PM-100",
        [0x05] = "PM-100",
        [0x06] = "Modbus RS232 Finder & Tester Simülatör"
    };

    private TcpListener? _listener;
    private CancellationTokenSource? _cts;
    private Task? _acceptTask;
    private Task? _simulationTask;
    private int _tickCount;

    public bool IsRunning { get; private set; }
    public int ActualPort { get; private set; }
    public byte UnitId { get; set; } = 1;
    public bool SimulateAlarmSpike { get; set; }

    public event EventHandler<string>? StatusChanged;

    public BuiltInModbusSlave()
    {
        SeedDefaultData();
    }

    public void SeedDefaultData()
    {
        _coils.Clear();
        _discreteInputs.Clear();
        _holdingRegisters.Clear();
        _inputRegisters.Clear();

        for (ushort i = 0; i < 16; i++)
        {
            _coils[i] = i % 2 == 0;
            _discreteInputs[i] = i % 3 == 0;
        }

        // Holding Registers matching profiles/sample_meter.json and Inspector/Trend tests
        WriteFloat32Holding(0, 42.5f, ByteOrder.ABCD); // Motor temperature (°C)
        WriteFloat32Holding(2, 123.45f, ByteOrder.CDAB); // Word-swapped Float32 for Inspector testing
        ushort[] f64Regs = EndianConverter.FromFloat64(9876.54321, ByteOrder.ABCD);
        for (int i = 0; i < f64Regs.Length; i++)
            _holdingRegisters[(ushort)(4 + i)] = f64Regs[i];

        ushort[] asciiRegs = DataDecoder.EncodeAscii("PM-100", 5, ByteOrder.ABCD);
        for (int i = 0; i < asciiRegs.Length; i++)
            _holdingRegisters[(ushort)(8 + i)] = asciiRegs[i];

        _holdingRegisters[20] = 0x0001; // Status word: Bit 0 = Çalışıyor
        _holdingRegisters[30] = 1500;   // Setpoint RPM

        // Writable scratch area 31..49
        for (ushort addr = 31; addr < 50; addr++)
            _holdingRegisters[addr] = addr;

        // Input Registers
        _inputRegisters[10] = 2314; // Voltage L1: 231.4 V (scale 0.1)
        _inputRegisters[11] = 2308; // Voltage L2
        _inputRegisters[12] = 2321; // Voltage L3
        ushort[] powerRegs = EndianConverter.FromFloat32(12.45f, ByteOrder.ABCD);
        _inputRegisters[13] = powerRegs[0];
        _inputRegisters[14] = powerRegs[1];

        SeedSunSpecMap();
    }

    private void SeedSunSpecMap()
    {
        // SunSpec base at 0-based address 40000 (1-based 40001): "SunS" = 0x5375, 0x6E53
        _holdingRegisters[40000] = 0x5375;
        _holdingRegisters[40001] = 0x6E53;

        // Model 1: Common Model (ID = 1, Length = 65)
        _holdingRegisters[40002] = 1;
        _holdingRegisters[40003] = 65;
        for (ushort i = 0; i < 65; i++)
            _holdingRegisters[(ushort)(40004 + i)] = 0;

        WriteAsciiBlock(40004, 16, "SampleCorp");
        WriteAsciiBlock(40020, 16, "PM-100");
        WriteAsciiBlock(40036, 8, "SunSpecSim");
        WriteAsciiBlock(40044, 8, "1.0.0");
        WriteAsciiBlock(40052, 16, "SN-2026-PM100");
        _holdingRegisters[40068] = 1; // Device Address

        // Model 203: Three Phase Wye Meter (simplified 10-register block + scale factors)
        _holdingRegisters[40069] = 203;
        _holdingRegisters[40070] = 10;
        _holdingRegisters[40071] = 154;     // A (Current) * 10^-1 = 15.4 A
        _holdingRegisters[40072] = 0xFFFF;  // A_SF = -1
        _holdingRegisters[40073] = 2314;    // PhV (Voltage) * 10^-1 = 231.4 V
        _holdingRegisters[40074] = 0xFFFF;  // V_SF = -1
        _holdingRegisters[40075] = 5000;    // Hz * 10^-2 = 50.00 Hz
        _holdingRegisters[40076] = 0xFFFE;  // Hz_SF = -2
        _holdingRegisters[40077] = 1070;    // W (Active Power) * 10^1 = 10700 W
        _holdingRegisters[40078] = 1;       // W_SF = +1
        _holdingRegisters[40079] = 98;      // PF * 10^-2 = 0.98
        _holdingRegisters[40080] = 0xFFFE;  // PF_SF = -2

        // End Model (0xFFFF, Length = 0)
        _holdingRegisters[40081] = 0xFFFF;
        _holdingRegisters[40082] = 0;
    }

    private void WriteAsciiBlock(ushort startAddress, int regCount, string text)
    {
        ushort[] encoded = DataDecoder.EncodeAscii(text, regCount, ByteOrder.ABCD);
        for (int i = 0; i < encoded.Length; i++)
            _holdingRegisters[(ushort)(startAddress + i)] = encoded[i];
    }

    private void WriteFloat32Holding(ushort startAddress, float value, ByteOrder order)
    {
        ushort[] regs = EndianConverter.FromFloat32(value, order);
        _holdingRegisters[startAddress] = regs[0];
        _holdingRegisters[(ushort)(startAddress + 1)] = regs[1];
    }

    public Task StartAsync(int port = 502, CancellationToken cancellationToken = default)
    {
        if (IsRunning)
            return Task.CompletedTask;

        _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var listener = new TcpListener(IPAddress.Loopback, port);
        listener.Start();
        _listener = listener;
        ActualPort = ((IPEndPoint)listener.LocalEndpoint).Port;
        IsRunning = true;

        _acceptTask = Task.Run(() => AcceptLoopAsync(listener, _cts.Token), _cts.Token);
        _simulationTask = Task.Run(() => SimulationLoopAsync(_cts.Token), _cts.Token);

        StatusChanged?.Invoke(this, $"Dahili Modbus TCP Simülatörü 127.0.0.1:{ActualPort} adresinde başlatıldı.");
        return Task.CompletedTask;
    }

    public async Task StopAsync()
    {
        if (!IsRunning)
            return;

        IsRunning = false;
        _cts?.Cancel();
        _listener?.Stop();

        if (_acceptTask is not null)
        {
            try { await _acceptTask.ConfigureAwait(false); } catch { /* expected on shutdown */ }
        }
        if (_simulationTask is not null)
        {
            try { await _simulationTask.ConfigureAwait(false); } catch { /* expected on shutdown */ }
        }

        _cts?.Dispose();
        _cts = null;
        _listener = null;
        _acceptTask = null;
        _simulationTask = null;
        StatusChanged?.Invoke(this, "Dahili Modbus TCP Simülatörü durduruldu.");
    }

    public void SetHoldingRegister(ushort address, ushort value) => _holdingRegisters[address] = value;
    public void SetInputRegister(ushort address, ushort value) => _inputRegisters[address] = value;
    public void SetCoil(ushort address, bool value) => _coils[address] = value;
    public void SetDiscreteInput(ushort address, bool value) => _discreteInputs[address] = value;

    private async Task SimulationLoopAsync(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(500));
        while (await timer.WaitForNextTickAsync(ct).ConfigureAwait(false))
        {
            int t = Interlocked.Increment(ref _tickCount);
            double phase = t * 0.25;

            float temp = SimulateAlarmSpike
                ? 91.5f + (float)(Math.Sin(phase) * 1.5)
                : 45.0f + (float)(Math.Sin(phase) * 8.0);
            WriteFloat32Holding(0, temp, ByteOrder.ABCD);

            ushort v1 = (ushort)(2314 + (int)Math.Round(Math.Sin(phase) * 22));
            ushort v2 = (ushort)(2308 + (int)Math.Round(Math.Cos(phase) * 18));
            ushort v3 = (ushort)(2321 + (int)Math.Round(Math.Sin(phase + 1.0) * 15));
            _inputRegisters[10] = v1;
            _inputRegisters[11] = v2;
            _inputRegisters[12] = v3;

            float power = 12.4f + (float)(Math.Cos(phase * 0.7) * 1.8);
            ushort[] pRegs = EndianConverter.FromFloat32(power, ByteOrder.ABCD);
            _inputRegisters[13] = pRegs[0];
            _inputRegisters[14] = pRegs[1];

            // Set bit 2 (Aşırı Sıcaklık) when temp > 85 °C
            ushort status = 0x0001;
            if (temp > 85.0f)
                status |= 0x0004;
            _holdingRegisters[20] = status;

            // Update SunSpec live meter points
            _holdingRegisters[40073] = v1;
        }
    }

    private async Task AcceptLoopAsync(TcpListener listener, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            TcpClient client;
            try
            {
                client = await listener.AcceptTcpClientAsync(ct).ConfigureAwait(false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (SocketException)
            {
                break;
            }

            _ = Task.Run(() => HandleClientAsync(client, ct), ct);
        }
    }

    private async Task HandleClientAsync(TcpClient client, CancellationToken ct)
    {
        using (client)
        {
            client.NoDelay = true;
            using NetworkStream stream = client.GetStream();
            var mbap = new byte[7];

            while (!ct.IsCancellationRequested)
            {
                int headerRead = await ReadExactOrEofAsync(stream, mbap, 0, 7, ct).ConfigureAwait(false);
                if (headerRead == 0)
                    break;

                ushort txId = BinaryPrimitives.ReadUInt16BigEndian(mbap.AsSpan(0, 2));
                ushort length = BinaryPrimitives.ReadUInt16BigEndian(mbap.AsSpan(4, 2));
                byte unitId = mbap[6];

                if (length < 2 || length > 260)
                    break;

                int pduLen = length - 1;
                var pdu = new byte[pduLen];
                int pduRead = await ReadExactOrEofAsync(stream, pdu, 0, pduLen, ct).ConfigureAwait(false);
                if (pduRead < pduLen)
                    break;

                byte[] responsePdu = ProcessPdu(pdu);

                var txFrame = new byte[7 + responsePdu.Length];
                BinaryPrimitives.WriteUInt16BigEndian(txFrame.AsSpan(0, 2), txId);
                BinaryPrimitives.WriteUInt16BigEndian(txFrame.AsSpan(2, 2), 0);
                BinaryPrimitives.WriteUInt16BigEndian(txFrame.AsSpan(4, 2), (ushort)(1 + responsePdu.Length));
                txFrame[6] = unitId;
                responsePdu.CopyTo(txFrame.AsSpan(7));

                await stream.WriteAsync(txFrame, ct).ConfigureAwait(false);
                await stream.FlushAsync(ct).ConfigureAwait(false);
            }
        }
    }

    private byte[] ProcessPdu(ReadOnlySpan<byte> pdu)
    {
        if (pdu.Length == 0)
            return BuildExceptionPdu(0, 0x01);

        byte fc = pdu[0];
        return fc switch
        {
            1 => HandleReadBits(pdu, fc, _coils),
            2 => HandleReadBits(pdu, fc, _discreteInputs),
            3 => HandleReadRegisters(pdu, fc, _holdingRegisters),
            4 => HandleReadRegisters(pdu, fc, _inputRegisters),
            5 => HandleWriteSingleCoil(pdu, fc),
            6 => HandleWriteSingleRegister(pdu, fc),
            15 => HandleWriteMultipleCoils(pdu, fc),
            16 => HandleWriteMultipleRegisters(pdu, fc),
            43 => HandleReadDeviceIdentification(pdu, fc),
            _ => BuildExceptionPdu(fc, 0x01)
        };
    }

    private byte[] HandleReadBits(ReadOnlySpan<byte> pdu, byte fc, ConcurrentDictionary<ushort, bool> map)
    {
        if (pdu.Length < 5)
            return BuildExceptionPdu(fc, 0x03);

        ushort start = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(1, 2));
        ushort count = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(3, 2));
        if (count is < 1 or > 2000 || start + count > 65536)
            return BuildExceptionPdu(fc, 0x03);

        int byteCount = (count + 7) / 8;
        var resp = new byte[2 + byteCount];
        resp[0] = fc;
        resp[1] = (byte)byteCount;

        for (int i = 0; i < count; i++)
        {
            ushort addr = (ushort)(start + i);
            if (!map.TryGetValue(addr, out bool bitVal))
                return BuildExceptionPdu(fc, 0x02);

            if (bitVal)
                resp[2 + (i / 8)] |= (byte)(1 << (i % 8));
        }

        return resp;
    }

    private byte[] HandleReadRegisters(ReadOnlySpan<byte> pdu, byte fc, ConcurrentDictionary<ushort, ushort> map)
    {
        if (pdu.Length < 5)
            return BuildExceptionPdu(fc, 0x03);

        ushort start = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(1, 2));
        ushort count = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(3, 2));
        if (count is < 1 or > 125 || start + count > 65536)
            return BuildExceptionPdu(fc, 0x03);

        var resp = new byte[2 + count * 2];
        resp[0] = fc;
        resp[1] = (byte)(count * 2);

        for (int i = 0; i < count; i++)
        {
            ushort addr = (ushort)(start + i);
            if (!map.TryGetValue(addr, out ushort val))
                return BuildExceptionPdu(fc, 0x02);

            BinaryPrimitives.WriteUInt16BigEndian(resp.AsSpan(2 + i * 2, 2), val);
        }

        return resp;
    }

    private byte[] HandleWriteSingleCoil(ReadOnlySpan<byte> pdu, byte fc)
    {
        if (pdu.Length < 5)
            return BuildExceptionPdu(fc, 0x03);

        ushort addr = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(1, 2));
        ushort raw = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(3, 2));
        if (raw != 0xFF00 && raw != 0x0000)
            return BuildExceptionPdu(fc, 0x03);

        _coils[addr] = raw == 0xFF00;
        return pdu[..5].ToArray();
    }

    private byte[] HandleWriteSingleRegister(ReadOnlySpan<byte> pdu, byte fc)
    {
        if (pdu.Length < 5)
            return BuildExceptionPdu(fc, 0x03);

        ushort addr = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(1, 2));
        ushort val = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(3, 2));
        _holdingRegisters[addr] = val;
        return pdu[..5].ToArray();
    }

    private byte[] HandleWriteMultipleCoils(ReadOnlySpan<byte> pdu, byte fc)
    {
        if (pdu.Length < 6)
            return BuildExceptionPdu(fc, 0x03);

        ushort start = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(1, 2));
        ushort count = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(3, 2));
        byte byteCount = pdu[5];
        if (count is < 1 or > 1968 || pdu.Length < 6 + byteCount)
            return BuildExceptionPdu(fc, 0x03);

        for (int i = 0; i < count; i++)
        {
            bool val = (pdu[6 + (i / 8)] & (1 << (i % 8))) != 0;
            _coils[(ushort)(start + i)] = val;
        }

        return pdu[..5].ToArray();
    }

    private byte[] HandleWriteMultipleRegisters(ReadOnlySpan<byte> pdu, byte fc)
    {
        if (pdu.Length < 6)
            return BuildExceptionPdu(fc, 0x03);

        ushort start = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(1, 2));
        ushort count = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(3, 2));
        byte byteCount = pdu[5];
        if (count is < 1 or > 123 || byteCount != count * 2 || pdu.Length < 6 + byteCount)
            return BuildExceptionPdu(fc, 0x03);

        for (int i = 0; i < count; i++)
        {
            ushort val = BinaryPrimitives.ReadUInt16BigEndian(pdu.Slice(6 + i * 2, 2));
            _holdingRegisters[(ushort)(start + i)] = val;
        }

        return pdu[..5].ToArray();
    }

    private byte[] HandleReadDeviceIdentification(ReadOnlySpan<byte> pdu, byte fc)
    {
        if (pdu.Length < 4 || pdu[1] != 0x0E)
            return BuildExceptionPdu(fc, 0x01);

        byte readCode = pdu[2];
        byte startObj = pdu[3];
        if (readCode is < 1 or > 4)
            return BuildExceptionPdu(fc, 0x03);

        var selected = _deviceIdentityObjects
            .Where(kv => kv.Key >= startObj && (readCode != 0x01 || kv.Key <= 0x02))
            .OrderBy(kv => kv.Key)
            .ToList();

        var resp = new List<byte>(128)
        {
            fc,
            0x0E,
            readCode,
            0x81, // Conformity Level: Basic & Regular
            0x00, // MoreFollows = false
            0x00, // NextObjectId
            (byte)selected.Count
        };

        foreach (var kv in selected)
        {
            byte[] strBytes = Encoding.ASCII.GetBytes(kv.Value);
            resp.Add(kv.Key);
            resp.Add((byte)Math.Min(240, strBytes.Length));
            resp.AddRange(strBytes.Take(240));
        }

        return resp.ToArray();
    }

    private static byte[] BuildExceptionPdu(byte fc, byte exceptionCode)
        => [(byte)(fc | 0x80), exceptionCode];

    private static async Task<int> ReadExactOrEofAsync(Stream stream, byte[] buffer, int offset, int count, CancellationToken ct)
    {
        int total = 0;
        while (total < count)
        {
            int read = await stream.ReadAsync(buffer.AsMemory(offset + total, count - total), ct).ConfigureAwait(false);
            if (read == 0)
                return total;
            total += read;
        }
        return total;
    }

    public async ValueTask DisposeAsync()
    {
        await StopAsync().ConfigureAwait(false);
    }

    public void Dispose()
    {
        IsRunning = false;
        try { _cts?.Cancel(); } catch { }
        try { _listener?.Stop(); } catch { }
        _cts?.Dispose();
        _cts = null;
        _listener = null;
    }
}
