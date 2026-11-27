using System.Globalization;
using System.IO.Ports;
using System.Text;
using System.Text.RegularExpressions;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Transport;

public enum Rs232HandshakeKind
{
    None,
    XOnXOff,
    RtsCts,
    RtsCtsXOnXOff
}

public enum Rs232LineEndingKind
{
    CrLf,
    Cr,
    Lf,
    StxEtx,
    None
}

public enum Rs232ChecksumKind
{
    None,
    Crc16Modbus,
    LrcAscii,
    XorBcc,
    Sum8
}

public enum Rs232AutoBaudScanKind
{
    Both,
    PassiveOnly,
    ActiveOnly
}

public sealed class Rs232TerminalFrame
{
    public DateTime Timestamp { get; init; } = DateTime.Now;
    public string TimestampFormatted => Timestamp.ToString("HH:mm:ss.fff", CultureInfo.InvariantCulture);
    public FrameDirection Direction { get; init; }
    public string DirectionText => Direction == FrameDirection.Tx ? "TX" : "RX";
    public byte[] RawBytes { get; init; } = Array.Empty<byte>();
    public int ByteCount => RawBytes.Length;
    public string HexText => BitConverter.ToString(RawBytes).Replace("-", " ");
    public string AsciiText { get; init; } = string.Empty;
    public double? ExtractedNumber { get; init; }
    public string ExtractedNumberDisplay { get; init; } = "-";
}

public sealed class Rs232AutoBaudCandidate
{
    public required string PortName { get; init; }
    public required int BaudRate { get; init; }
    public required int DataBits { get; init; }
    public required ModbusParity Parity { get; init; }
    public required ModbusStopBits StopBits { get; init; }
    public required int ConfidencePercent { get; init; }
    public required string SampleAscii { get; init; }
    public required string SampleHex { get; init; }

    public string FramingDisplay
    {
        get
        {
            string p = Parity switch
            {
                ModbusParity.Even => "E",
                ModbusParity.Odd => "O",
                ModbusParity.Mark => "M",
                ModbusParity.Space => "S",
                _ => "N"
            };
            string s = StopBits switch
            {
                ModbusStopBits.Two => "2",
                ModbusStopBits.OnePointFive => "1.5",
                _ => "1"
            };
            return $"{BaudRate}, {DataBits}-{p}-{s}";
        }
    }
}

public sealed record Rs232AutoBaudProgress(
    int CompletedSteps,
    int TotalSteps,
    string CurrentTarget,
    Rs232AutoBaudCandidate? Candidate = null);

/// <summary>
/// Full-featured RS-232 serial terminal, hardware pin controller (DTR/RTS/CTS/DSR/CD),
/// custom frame &amp; checksum builder, loopback hardware tester, and passive/active auto-baud detector.
/// </summary>
public sealed class Rs232TerminalService : IAsyncDisposable, IDisposable
{
    private static readonly Regex NumberRegex = new(@"([-+]?\d+(?:[.,]\d+)?)\s*([a-zA-Z°%µ/]*)", RegexOptions.Compiled);

    private SerialPort? _port;
    private CancellationTokenSource? _listenCts;
    private Task? _listenTask;
    private readonly object _writeLock = new();

    public bool IsOpen => _port is { IsOpen: true };

    public bool CtsHolding { get; private set; }
    public bool DsrHolding { get; private set; }
    public bool CdHolding { get; private set; }

    public event EventHandler<Rs232TerminalFrame>? FrameCaptured;
    public event EventHandler<(bool Cts, bool Dsr, bool Cd)>? PinStatesUpdated;
    public event EventHandler<string>? StatusMessageRaised;
    public event EventHandler<bool>? ConnectionStateChanged;

    public void Open(
        string portName,
        int baudRate,
        int dataBits,
        ModbusParity parity,
        ModbusStopBits stopBits,
        Rs232HandshakeKind handshake,
        bool dtrEnable,
        bool rtsEnable)
    {
        Close();

        var port = new SerialPort(
            portName,
            baudRate,
            ModbusSerialTransportBase.ToSystemParity(parity),
            dataBits,
            ModbusSerialTransportBase.ToSystemStopBits(stopBits))
        {
            Handshake = ToSystemHandshake(handshake),
            ReadTimeout = 200,
            WriteTimeout = 500
        };

        if (handshake is not (Rs232HandshakeKind.RtsCts or Rs232HandshakeKind.RtsCtsXOnXOff))
            port.RtsEnable = rtsEnable;

        port.DtrEnable = dtrEnable;
        port.Open();
        port.DiscardInBuffer();
        port.DiscardOutBuffer();

        _port = port;
        _listenCts = new CancellationTokenSource();
        _listenTask = Task.Run(() => ListenLoopAsync(port, _listenCts.Token));

        ConnectionStateChanged?.Invoke(this, true);
        StatusMessageRaised?.Invoke(this, $"RS-232 açıldı: {portName} ({baudRate}, {dataBits}-{parity}-{stopBits}, Handshake={handshake}, DTR={dtrEnable}, RTS={rtsEnable})");
    }

    public void SetDtr(bool enabled)
    {
        if (_port is { IsOpen: true })
        {
            try { _port.DtrEnable = enabled; } catch { }
        }
    }

    public void SetRts(bool enabled, Rs232HandshakeKind currentHandshake)
    {
        if (_port is { IsOpen: true } &&
            currentHandshake is not (Rs232HandshakeKind.RtsCts or Rs232HandshakeKind.RtsCtsXOnXOff))
        {
            try { _port.RtsEnable = enabled; } catch { }
        }
    }

    public void Close()
    {
        try { _listenCts?.Cancel(); } catch { }

        SerialPort? port = _port;
        _port = null;

        if (port is not null)
        {
            try
            {
                if (port.IsOpen)
                {
                    try { port.DiscardInBuffer(); } catch { }
                    try { port.DiscardOutBuffer(); } catch { }
                    port.Close();
                }
            }
            catch
            {
            }
            finally
            {
                try { port.Dispose(); } catch { }
            }
        }

        try { _listenCts?.Dispose(); } catch { }
        _listenCts = null;
        _listenTask = null;

        CtsHolding = false;
        DsrHolding = false;
        CdHolding = false;
        PinStatesUpdated?.Invoke(this, (false, false, false));
        ConnectionStateChanged?.Invoke(this, false);
    }

    public void Send(
        string input,
        bool isHexMode,
        Rs232LineEndingKind lineEnding,
        Rs232ChecksumKind checksumKind)
    {
        if (_port is not { IsOpen: true } port)
            throw new InvalidOperationException("RS-232 portu açık değil.");

        byte[] payload = BuildFrameBytes(input, isHexMode, lineEnding, checksumKind);
        if (payload.Length == 0)
            return;

        lock (_writeLock)
        {
            port.Write(payload, 0, payload.Length);
        }

        FrameCaptured?.Invoke(this, CreateFrameRecord(FrameDirection.Tx, payload));
    }

    public static byte[] BuildFrameBytes(
        string input,
        bool isHexMode,
        Rs232LineEndingKind lineEnding,
        Rs232ChecksumKind checksumKind)
    {
        byte[] core;
        if (isHexMode)
        {
            core = ParseHexBytes(input);
        }
        else
        {
            core = Encoding.ASCII.GetBytes(input ?? string.Empty);
        }

        var list = new List<byte>(core.Length + 8);
        if (lineEnding == Rs232LineEndingKind.StxEtx)
            list.Add(0x02); // STX

        list.AddRange(core);

        switch (checksumKind)
        {
            case Rs232ChecksumKind.Crc16Modbus:
            {
                ushort crc = ModbusProtocolCodec.ComputeCrc16(list.ToArray());
                list.Add((byte)(crc & 0xFF));
                list.Add((byte)((crc >> 8) & 0xFF));
                break;
            }
            case Rs232ChecksumKind.LrcAscii:
            {
                int sum = 0;
                foreach (byte b in list)
                    sum = (sum + b) & 0xFF;
                byte lrc = (byte)((-sum) & 0xFF);
                if (isHexMode)
                    list.Add(lrc);
                else
                    list.AddRange(Encoding.ASCII.GetBytes(lrc.ToString("X2", CultureInfo.InvariantCulture)));
                break;
            }
            case Rs232ChecksumKind.XorBcc:
            {
                byte xor = 0;
                foreach (byte b in list)
                    xor ^= b;
                list.Add(xor);
                break;
            }
            case Rs232ChecksumKind.Sum8:
            {
                int sum = 0;
                foreach (byte b in list)
                    sum = (sum + b) & 0xFF;
                list.Add((byte)sum);
                break;
            }
        }

        switch (lineEnding)
        {
            case Rs232LineEndingKind.CrLf:
                list.Add((byte)'\r');
                list.Add((byte)'\n');
                break;
            case Rs232LineEndingKind.Cr:
                list.Add((byte)'\r');
                break;
            case Rs232LineEndingKind.Lf:
                list.Add((byte)'\n');
                break;
            case Rs232LineEndingKind.StxEtx:
                list.Add(0x03); // ETX
                break;
        }

        return list.ToArray();
    }

    public static byte[] ParseHexBytes(string hexInput)
    {
        if (string.IsNullOrWhiteSpace(hexInput))
            return Array.Empty<byte>();

        string cleaned = hexInput
            .Replace("0x", " ", StringComparison.OrdinalIgnoreCase)
            .Replace("-", " ")
            .Replace(",", " ")
            .Replace(";", " ");

        string[] tokens = cleaned.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var bytes = new List<byte>();

        if (tokens.Length == 1 && tokens[0].Length > 2 && tokens[0].Length % 2 == 0)
        {
            string raw = tokens[0];
            for (int i = 0; i < raw.Length; i += 2)
                bytes.Add(byte.Parse(raw.AsSpan(i, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture));
            return bytes.ToArray();
        }

        foreach (string tok in tokens)
        {
            bytes.Add(byte.Parse(tok, NumberStyles.HexNumber, CultureInfo.InvariantCulture));
        }

        return bytes.ToArray();
    }

    /// <summary>
    /// Performs a hardware loopback test (DB9 Pin 2 RXD jumpered to Pin 3 TXD).
    /// Works either on the already-open port or by temporarily opening the selected port.
    /// </summary>
    public async Task<(bool Passed, string Report)> RunLoopbackTestAsync(
        string portName,
        int baudRate,
        int dataBits,
        ModbusParity parity,
        ModbusStopBits stopBits,
        bool isEnglish,
        CancellationToken cancellationToken = default)
    {
        bool wasAlreadyOpen = IsOpen;
        if (wasAlreadyOpen)
            Close();

        try
        {
            return await Task.Run(async () =>
            {
                using var port = new SerialPort(
                    portName,
                    baudRate,
                    ModbusSerialTransportBase.ToSystemParity(parity),
                    dataBits,
                    ModbusSerialTransportBase.ToSystemStopBits(stopBits))
                {
                    ReadTimeout = 300,
                    WriteTimeout = 300,
                    DtrEnable = true,
                    RtsEnable = true
                };

                port.Open();
                port.DiscardInBuffer();
                port.DiscardOutBuffer();

                byte[] testPayload = Encoding.ASCII.GetBytes("RS232-LOOPBACK-OK-2026\r\n");
                port.Write(testPayload, 0, testPayload.Length);

                var rxList = new List<byte>(testPayload.Length);
                var buf = new byte[64];
                int elapsed = 0;
                while (rxList.Count < testPayload.Length && elapsed < 450)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    int avail = port.BytesToRead;
                    if (avail > 0)
                    {
                        int r = port.Read(buf, 0, Math.Min(buf.Length, avail));
                        for (int i = 0; i < r; i++)
                            rxList.Add(buf[i]);
                    }
                    else
                    {
                        await Task.Delay(15, cancellationToken).ConfigureAwait(false);
                        elapsed += 15;
                    }
                }

                bool ctsActive = false;
                bool dsrActive = false;
                try
                {
                    ctsActive = port.CtsHolding;
                    dsrActive = port.DsrHolding;
                }
                catch
                {
                }

                bool dataMatched = rxList.Count == testPayload.Length && rxList.SequenceEqual(testPayload);
                if (dataMatched)
                {
                    string pinNote = isEnglish
                        ? $"CTS(Pin8)={(ctsActive ? "HIGH" : "LOW")}, DSR(Pin6)={(dsrActive ? "HIGH" : "LOW")}"
                        : $"CTS(Pin8)={(ctsActive ? "AKTİF" : "PASİF")}, DSR(Pin6)={(dsrActive ? "AKTİF" : "PASİF")}";
                    string okMsg = isEnglish
                        ? $"✓ LOOPBACK PASSED ({portName} @ {baudRate}): Sent {testPayload.Length} bytes on Pin 3 (TXD) and received 100% matching bytes on Pin 2 (RXD)! [{pinNote}]"
                        : $"✓ LOOPBACK TESTİ BAŞARILI ({portName} @ {baudRate}): Pin 3 (TXD) üzerinden gönderilen {testPayload.Length} bayt Pin 2 (RXD) üzerinden %100 eksiksiz geri alındı! [{pinNote}]";
                    return (true, okMsg);
                }

                if (rxList.Count > 0)
                {
                    string partialMsg = isEnglish
                        ? $"⚠️ Partial/Corrupted Loopback ({portName}): Sent {testPayload.Length} bytes, received {rxList.Count} bytes. Check cable shielding or Baud rate."
                        : $"⚠️ Kısmi/Bozuk Veri Alındı ({portName}): {testPayload.Length} bayt gönderildi, {rxList.Count} bayt döndü. Kablo temasını kontrol edin.";
                    return (false, partialMsg);
                }

                string failMsg = isEnglish
                    ? $"✗ No Loopback Response on {portName}: 0 bytes returned. Make sure DB9 Pin 2 (RXD) and Pin 3 (TXD) are shorted together."
                    : $"✗ {portName} Portunda Loopback Yanıtı Yok (0 bayt döndü). DB9 soketinde Pin 2 (RXD) ile Pin 3 (TXD) uçlarının kısa devre edildiğinden emin olun.";
                return (false, failMsg);
            }, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            string err = isEnglish
                ? $"✗ Loopback Error ({portName}): {ex.Message}"
                : $"✗ Loopback Test Hatası ({portName}): {ex.Message}";
            return (false, err);
        }
    }

    /// <summary>
    /// Scans selected Baud rates, Data bits, Parities, and Stop bits in Passive Listening mode,
    /// Active Probe mode, or Both (Passive first, then Active Query if no passive stream arrives).
    /// </summary>
    public async Task<IReadOnlyList<Rs232AutoBaudCandidate>> DiscoverRs232BaudAsync(
        IReadOnlyList<string> portNames,
        IReadOnlyList<int> baudRates,
        IReadOnlyList<(int DataBits, ModbusParity Parity, ModbusStopBits StopBits)> framings,
        Rs232AutoBaudScanKind scanKind,
        string probeCommand,
        bool probeIsHex,
        Rs232LineEndingKind probeLineEnding,
        int listenWindowMs,
        bool stopOnFirstMatch,
        IProgress<Rs232AutoBaudProgress>? progress,
        CancellationToken cancellationToken)
    {
        if (IsOpen)
            Close();

        var found = new List<Rs232AutoBaudCandidate>();
        int totalSteps = Math.Max(1, portNames.Count * baudRates.Count * framings.Count);
        int completed = 0;
        int windowMs = Math.Clamp(listenWindowMs, 150, 3000);

        byte[]? activePayload = scanKind is Rs232AutoBaudScanKind.ActiveOnly or Rs232AutoBaudScanKind.Both
            ? BuildFrameBytes(probeCommand, probeIsHex, probeLineEnding, Rs232ChecksumKind.None)
            : null;

        foreach (string portName in portNames)
        {
            foreach (int baud in baudRates)
            {
                foreach (var (dataBits, parity, stopBits) in framings)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    completed++;
                    string targetDesc = $"{portName} @ {baud} ({dataBits}-{parity}-{stopBits})";
                    progress?.Report(new Rs232AutoBaudProgress(completed, totalSteps, targetDesc));

                    var sampleBytes = new List<byte>(128);
                    bool matchedViaActiveProbe = false;
                    try
                    {
                        await Task.Run(async () =>
                        {
                            using var port = new SerialPort(
                                portName,
                                baud,
                                ModbusSerialTransportBase.ToSystemParity(parity),
                                dataBits,
                                ModbusSerialTransportBase.ToSystemStopBits(stopBits))
                            {
                                ReadTimeout = 100,
                                WriteTimeout = 200,
                                DtrEnable = true,
                                RtsEnable = true
                            };

                            using var reg = cancellationToken.Register(() =>
                            {
                                try { if (port.IsOpen) port.Close(); } catch { }
                            });

                            port.Open();
                            port.DiscardInBuffer();
                            port.DiscardOutBuffer();

                            var buf = new byte[128];

                            // Step 1: Passive listening (if PassiveOnly or Both)
                            if (scanKind is Rs232AutoBaudScanKind.PassiveOnly or Rs232AutoBaudScanKind.Both)
                            {
                                int elapsed = 0;
                                while (elapsed < windowMs && sampleBytes.Count < 96)
                                {
                                    cancellationToken.ThrowIfCancellationRequested();
                                    int avail = port.BytesToRead;
                                    if (avail > 0)
                                    {
                                        int r = port.Read(buf, 0, Math.Min(buf.Length, avail));
                                        for (int i = 0; i < r; i++)
                                            sampleBytes.Add(buf[i]);
                                    }
                                    else
                                    {
                                        await Task.Delay(20, cancellationToken).ConfigureAwait(false);
                                        elapsed += 20;
                                    }
                                }
                            }

                            // Step 2: Active query probe (if ActiveOnly, or if Both and passive listening received 0 bytes)
                            if ((scanKind == Rs232AutoBaudScanKind.ActiveOnly ||
                                 (scanKind == Rs232AutoBaudScanKind.Both && sampleBytes.Count == 0)) &&
                                activePayload is { Length: > 0 })
                            {
                                matchedViaActiveProbe = true;
                                port.DiscardInBuffer();
                                port.Write(activePayload, 0, activePayload.Length);

                                int elapsed = 0;
                                while (elapsed < windowMs && sampleBytes.Count < 96)
                                {
                                    cancellationToken.ThrowIfCancellationRequested();
                                    int avail = port.BytesToRead;
                                    if (avail > 0)
                                    {
                                        int r = port.Read(buf, 0, Math.Min(buf.Length, avail));
                                        for (int i = 0; i < r; i++)
                                            sampleBytes.Add(buf[i]);
                                    }
                                    else
                                    {
                                        await Task.Delay(20, cancellationToken).ConfigureAwait(false);
                                        elapsed += 20;
                                    }
                                }
                            }
                        }, cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                    {
                        throw;
                    }
                    catch
                    {
                        continue;
                    }

                    if (sampleBytes.Count == 0)
                        continue;

                    int confidence = ScoreAsciiConfidence(sampleBytes, matchedViaActiveProbe);
                    if (confidence >= 55)
                    {
                        byte[] rawArr = sampleBytes.ToArray();
                        var candidate = new Rs232AutoBaudCandidate
                        {
                            PortName = portName,
                            BaudRate = baud,
                            DataBits = dataBits,
                            Parity = parity,
                            StopBits = stopBits,
                            ConfidencePercent = confidence,
                            SampleAscii = SanitizeAsciiForDisplay(rawArr),
                            SampleHex = BitConverter.ToString(rawArr).Replace("-", " ")
                        };

                        found.Add(candidate);
                        progress?.Report(new Rs232AutoBaudProgress(completed, totalSteps, targetDesc, candidate));

                        if (stopOnFirstMatch && confidence >= 80)
                            return found;
                    }
                }
            }
        }

        return found;
    }

    private static int ScoreAsciiConfidence(List<byte> bytes, bool isActiveProbeMode)
    {
        if (bytes.Count == 0)
            return 0;

        int printable = 0;
        int lineBreaks = 0;
        int framingZerosOrFF = 0;

        foreach (byte b in bytes)
        {
            if (b is >= 0x20 and <= 0x7E)
                printable++;
            else if (b is (byte)'\r' or (byte)'\n' or (byte)'\t' or 0x02 or 0x03)
            {
                printable++;
                lineBreaks++;
            }
            else if (b is 0x00 or 0xFF)
            {
                framingZerosOrFF++;
            }
        }

        double ratio = (double)printable / bytes.Count;
        int score = (int)Math.Round(ratio * 85.0);
        if (lineBreaks > 0)
            score += 15;
        if (framingZerosOrFF > bytes.Count / 2)
            score -= 40;

        // In active probe mode, even binary replies (if non-zero/non-FF noise) get a base score
        if (isActiveProbeMode && score < 55 && framingZerosOrFF < bytes.Count)
            score = 65;

        return Math.Clamp(score, 0, 100);
    }

    private async Task ListenLoopAsync(SerialPort port, CancellationToken ct)
    {
        var lineBuffer = new List<byte>(256);
        var readChunk = new byte[256];
        DateTime lastByteTime = DateTime.UtcNow;
        DateTime lastPinPoll = DateTime.MinValue;

        try
        {
            while (!ct.IsCancellationRequested && port.IsOpen)
            {
                DateTime now = DateTime.UtcNow;
                if ((now - lastPinPoll).TotalMilliseconds >= 150)
                {
                    lastPinPoll = now;
                    try
                    {
                        bool cts = port.CtsHolding;
                        bool dsr = port.DsrHolding;
                        bool cd = port.CDHolding;
                        if (cts != CtsHolding || dsr != DsrHolding || cd != CdHolding)
                        {
                            CtsHolding = cts;
                            DsrHolding = dsr;
                            CdHolding = cd;
                            PinStatesUpdated?.Invoke(this, (cts, dsr, cd));
                        }
                    }
                    catch
                    {
                    }
                }

                int available = port.BytesToRead;
                if (available > 0)
                {
                    int read = port.Read(readChunk, 0, Math.Min(readChunk.Length, available));
                    if (read > 0)
                    {
                        lastByteTime = DateTime.UtcNow;
                        for (int i = 0; i < read; i++)
                        {
                            byte b = readChunk[i];
                            lineBuffer.Add(b);

                            // Emit a frame immediately on LF (\n), ETX (0x03), or max buffer length
                            if (b == (byte)'\n' || b == 0x03 || lineBuffer.Count >= 256)
                            {
                                EmitRxBuffer(lineBuffer);
                            }
                        }
                        continue;
                    }
                }

                // If bytes arrived without \n or ETX, flush after 45 ms idle gap (typical RS-232 packet end)
                if (lineBuffer.Count > 0 && (DateTime.UtcNow - lastByteTime).TotalMilliseconds >= 45)
                {
                    EmitRxBuffer(lineBuffer);
                }

                await Task.Delay(10, ct).ConfigureAwait(false);
            }
        }
        catch (OperationCanceledException)
        {
        }
        catch (Exception ex)
        {
            StatusMessageRaised?.Invoke(this, $"RS-232 okuma hatası: {ex.Message}");
        }
    }

    private void EmitRxBuffer(List<byte> buffer)
    {
        if (buffer.Count == 0)
            return;

        byte[] raw = buffer.ToArray();
        buffer.Clear();
        FrameCaptured?.Invoke(this, CreateFrameRecord(FrameDirection.Rx, raw));
    }

    public static Rs232TerminalFrame CreateFrameRecord(FrameDirection direction, byte[] raw)
    {
        string ascii = SanitizeAsciiForDisplay(raw);
        double? num = null;
        string numDisplay = "-";

        Match m = NumberRegex.Match(ascii);
        if (m.Success)
        {
            string rawNum = m.Groups[1].Value.Replace(',', '.');
            if (double.TryParse(rawNum, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsed))
            {
                num = parsed;
                string unit = m.Groups[2].Value.Trim();
                numDisplay = string.IsNullOrEmpty(unit)
                    ? parsed.ToString("0.###", CultureInfo.InvariantCulture)
                    : $"{parsed.ToString("0.###", CultureInfo.InvariantCulture)} {unit}";
            }
        }

        return new Rs232TerminalFrame
        {
            Timestamp = DateTime.Now,
            Direction = direction,
            RawBytes = raw,
            AsciiText = ascii,
            ExtractedNumber = num,
            ExtractedNumberDisplay = numDisplay
        };
    }

    public static string SanitizeAsciiForDisplay(byte[] raw)
    {
        var sb = new StringBuilder(raw.Length);
        foreach (byte b in raw)
        {
            if (b is >= 0x20 and <= 0x7E)
                sb.Append((char)b);
            else if (b == (byte)'\r')
                sb.Append("\\r");
            else if (b == (byte)'\n')
                sb.Append("\\n");
            else if (b == (byte)'\t')
                sb.Append("\\t");
            else if (b == 0x02)
                sb.Append("<STX>");
            else if (b == 0x03)
                sb.Append("<ETX>");
            else
                sb.Append($"[{b:X2}]");
        }
        return sb.ToString();
    }

    private static Handshake ToSystemHandshake(Rs232HandshakeKind kind) => kind switch
    {
        Rs232HandshakeKind.XOnXOff => Handshake.XOnXOff,
        Rs232HandshakeKind.RtsCts => Handshake.RequestToSend,
        Rs232HandshakeKind.RtsCtsXOnXOff => Handshake.RequestToSendXOnXOff,
        _ => Handshake.None
    };

    public ValueTask DisposeAsync()
    {
        Close();
        return ValueTask.CompletedTask;
    }

    public void Dispose() => Close();
}
