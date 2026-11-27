using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using ModbusStudio.Core.Interfaces;
using ModbusStudio.Core.Models;
using ModbusStudio.Transport;

namespace ModbusStudio.Discovery;

/// <summary>
/// Parameters for scanning unknown Modbus serial (RTU/ASCII) devices.
/// </summary>
public sealed class SerialDiscoveryRequest
{
    public ModbusTransportKind TransportKind { get; set; } = ModbusTransportKind.Rtu;
    public IReadOnlyList<string> PortNames { get; set; } = Array.Empty<string>();
    public IReadOnlyList<int> BaudRates { get; set; } = [9600, 19200, 38400, 115200];
    public IReadOnlyList<(int DataBits, ModbusParity Parity, ModbusStopBits StopBits)> Framings { get; set; } =
    [
        (8, ModbusParity.None, ModbusStopBits.One),
        (8, ModbusParity.Even, ModbusStopBits.One),
        (8, ModbusParity.Odd, ModbusStopBits.One)
    ];
    public byte StartUnitId { get; set; } = 1;
    public byte EndUnitId { get; set; } = 10;
    public ushort ProbeAddress { get; set; }
    public int TimeoutMs { get; set; } = 250;
    public bool StopOnFirstMatch { get; set; }
}

/// <summary>
/// Parameters for scanning unknown Modbus TCP / RTU-over-TCP devices across IP ranges and ports.
/// </summary>
public sealed class TcpDiscoveryRequest
{
    public ModbusTransportKind TransportKind { get; set; } = ModbusTransportKind.Tcp;
    public string StartIp { get; set; } = "192.168.1.1";
    public string EndIp { get; set; } = "192.168.1.254";
    public IReadOnlyList<int> Ports { get; set; } = [502];
    public byte StartUnitId { get; set; } = 1;
    public byte EndUnitId { get; set; } = 5;
    public ushort ProbeAddress { get; set; }
    public int TimeoutMs { get; set; } = 350;
    public int MaxConcurrency { get; set; } = 16;
    public bool StopOnFirstMatch { get; set; }
}

/// <summary>
/// Represents a discovered Modbus endpoint with its working communication parameters.
/// </summary>
public sealed class DiscoveredDeviceEntry
{
    public ModbusConnectionOptions Options { get; init; } = new();
    public string EndpointDisplay { get; init; } = string.Empty;
    public string ParametersDisplay { get; init; } = string.Empty;
    public byte UnitId => Options.UnitId;
    public string ResponseDetail { get; init; } = string.Empty;
    public string DeviceIdentitySummary { get; init; } = "-";
}

/// <summary>
/// Progress report emitted during unknown-parameter connection discovery.
/// </summary>
public sealed record ConnectionDiscoveryProgress(
    int CompletedSteps,
    int TotalSteps,
    string CurrentTarget,
    DiscoveredDeviceEntry? FoundDevice = null);

/// <summary>
/// Automatically discovers unknown Modbus RTU/ASCII and TCP/RTU-over-TCP devices
/// by sweeping communication parameters (COM, Baud, Framing, IP, Port, Unit ID).
/// </summary>
public sealed class ConnectionAutoDiscoverer
{
    public async Task<IReadOnlyList<DiscoveredDeviceEntry>> DiscoverSerialAsync(
        SerialDiscoveryRequest request,
        IProgress<ConnectionDiscoveryProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var results = new List<DiscoveredDeviceEntry>();
        IReadOnlyList<string> ports = request.PortNames.Count > 0
            ? request.PortNames
            : ModbusRtuTransport.GetAvailablePorts();

        if (ports.Count == 0)
            return results;

        (byte startUnit, byte endUnit) = NormalizeUnitRange(request.StartUnitId, request.EndUnitId);
        int unitCount = endUnit - startUnit + 1;
        int totalSteps = ports.Count * request.BaudRates.Count * request.Framings.Count * unitCount;
        int completed = 0;

        foreach (string portName in ports)
        {
            foreach (int baud in request.BaudRates)
            {
                foreach (var (dataBits, parity, stopBits) in request.Framings)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var opts = new ModbusConnectionOptions
                    {
                        TransportKind = request.TransportKind,
                        PortName = portName,
                        BaudRate = baud,
                        DataBits = dataBits,
                        Parity = parity,
                        StopBits = stopBits,
                        TimeoutMs = Math.Clamp(request.TimeoutMs, 80, 5000),
                        RetryCount = 0,
                        AutoReconnect = false
                    };

                    await using ModbusTransportBase transport = ModbusTransportFactory.Create(opts);
                    using var cancelReg = cancellationToken.Register(() =>
                    {
                        try { _ = transport.DisconnectAsync(); } catch { }
                    });
                    try
                    {
                        await Task.Run(() => transport.ConnectAsync(cancellationToken), cancellationToken).ConfigureAwait(false);
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        completed += unitCount;
                        progress?.Report(new ConnectionDiscoveryProgress(completed, totalSteps, $"{portName} açılamadı: {ex.Message}"));
                        break; // Port unavailable/busy; skip remaining baud/framings for this COM port
                    }

                    for (int u = startUnit; u <= endUnit; u++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        byte unitId = (byte)u;
                        string label = $"{portName} | {baud} {dataBits}{FormatParityShort(parity)}{(int)stopBits + 1} | Unit {unitId}";

                        DiscoveredDeviceEntry? found = await ProbeUnitAsync(
                            transport,
                            opts,
                            unitId,
                            request.ProbeAddress,
                            portName,
                            $"{baud} bps, {dataBits}{FormatParityShort(parity)}{(stopBits == ModbusStopBits.Two ? "2" : "1")}",
                            cancellationToken).ConfigureAwait(false);

                        completed++;
                        if (found is not null)
                            results.Add(found);

                        progress?.Report(new ConnectionDiscoveryProgress(completed, totalSteps, label, found));

                        if (found is not null && request.StopOnFirstMatch)
                            return results;
                    }
                }
            }
        }

        return results;
    }

    public async Task<IReadOnlyList<DiscoveredDeviceEntry>> DiscoverTcpAsync(
        TcpDiscoveryRequest request,
        IProgress<ConnectionDiscoveryProgress>? progress = null,
        CancellationToken cancellationToken = default)
    {
        var results = new List<DiscoveredDeviceEntry>();
        IReadOnlyList<IPAddress> ips = ExpandIpRange(request.StartIp, request.EndIp);
        if (ips.Count == 0 || request.Ports.Count == 0)
            return results;

        (byte startUnit, byte endUnit) = NormalizeUnitRange(request.StartUnitId, request.EndUnitId);
        var endpoints = (from ip in ips
                         from port in request.Ports
                         select (Ip: ip, Port: port)).ToList();

        int totalSteps = endpoints.Count;
        int completed = 0;
        using var gate = new SemaphoreSlim(Math.Clamp(request.MaxConcurrency, 1, 64));
        using var stopCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        var syncLock = new object();

        var tasks = endpoints.Select(async ep =>
        {
            await gate.WaitAsync(stopCts.Token).ConfigureAwait(false);
            try
            {
                if (stopCts.Token.IsCancellationRequested)
                    return;

                bool portOpen = await IsTcpPortOpenAsync(ep.Ip, ep.Port, request.TimeoutMs, stopCts.Token).ConfigureAwait(false);
                if (!portOpen)
                {
                    int step = Interlocked.Increment(ref completed);
                    progress?.Report(new ConnectionDiscoveryProgress(step, totalSteps, $"{ep.Ip}:{ep.Port} (kapalı)"));
                    return;
                }

                var baseOpts = new ModbusConnectionOptions
                {
                    TransportKind = request.TransportKind,
                    Host = ep.Ip.ToString(),
                    Port = ep.Port,
                    TimeoutMs = Math.Clamp(request.TimeoutMs, 100, 5000),
                    RetryCount = 0,
                    AutoReconnect = false
                };

                await using ModbusTransportBase transport = ModbusTransportFactory.Create(baseOpts);
                try
                {
                    await transport.ConnectAsync(stopCts.Token).ConfigureAwait(false);
                }
                catch
                {
                    int step = Interlocked.Increment(ref completed);
                    progress?.Report(new ConnectionDiscoveryProgress(step, totalSteps, $"{ep.Ip}:{ep.Port} (bağlantı reddedildi)"));
                    return;
                }

                for (int u = startUnit; u <= endUnit; u++)
                {
                    if (stopCts.Token.IsCancellationRequested)
                        break;

                    byte unitId = (byte)u;
                    DiscoveredDeviceEntry? found = await ProbeUnitAsync(
                        transport,
                        baseOpts,
                        unitId,
                        request.ProbeAddress,
                        $"{ep.Ip}:{ep.Port}",
                        request.TransportKind == ModbusTransportKind.Tcp ? "Modbus TCP" : "RTU over TCP",
                        stopCts.Token).ConfigureAwait(false);

                    if (found is not null)
                    {
                        lock (syncLock)
                        {
                            results.Add(found);
                        }
                        progress?.Report(new ConnectionDiscoveryProgress(completed, totalSteps, $"{ep.Ip}:{ep.Port} Unit {unitId} BULUNDU", found));

                        if (request.StopOnFirstMatch)
                        {
                            stopCts.Cancel();
                            break;
                        }
                    }
                }

                int doneStep = Interlocked.Increment(ref completed);
                progress?.Report(new ConnectionDiscoveryProgress(doneStep, totalSteps, $"{ep.Ip}:{ep.Port} tarandı"));
            }
            catch (OperationCanceledException)
            {
                // Expected when user cancels or StopOnFirstMatch triggers
            }
            finally
            {
                gate.Release();
            }
        });

        await Task.WhenAll(tasks).ConfigureAwait(false);
        return results;
    }

    public static (string StartIp, string EndIp) SuggestLocalSubnetRange()
    {
        try
        {
            foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
            {
                if (ni.OperationalStatus != OperationalStatus.Up ||
                    ni.NetworkInterfaceType == NetworkInterfaceType.Loopback)
                    continue;

                foreach (UnicastIPAddressInformation addr in ni.GetIPProperties().UnicastAddresses)
                {
                    if (addr.Address.AddressFamily == AddressFamily.InterNetwork)
                    {
                        byte[] bytes = addr.Address.GetAddressBytes();
                        return ($"{bytes[0]}.{bytes[1]}.{bytes[2]}.1", $"{bytes[0]}.{bytes[1]}.{bytes[2]}.254");
                    }
                }
            }
        }
        catch
        {
            // Fallback below
        }

        return ("127.0.0.1", "127.0.0.1");
    }

    private static async Task<DiscoveredDeviceEntry?> ProbeUnitAsync(
        IModbusTransport transport,
        ModbusConnectionOptions templateOptions,
        byte unitId,
        ushort probeAddress,
        string endpointDisplay,
        string parametersDisplay,
        CancellationToken ct)
    {
        string? responseDetail = null;

        try
        {
            ushort[] regs = await transport.ReadHoldingRegistersAsync(unitId, probeAddress, 1, ct).ConfigureAwait(false);
            responseDetail = $"FC03 @{probeAddress} = 0x{regs[0]:X4} ({regs[0]})";
        }
        catch (ModbusProtocolException ex) when (ex.ExceptionCode is not null)
        {
            // Any standard Modbus exception proves a real Modbus slave answered with valid framing.
            responseDetail = $"Modbus Exception 0x{ex.ExceptionCode.Value:X2} (Cihaz Yanıt Verdi)";
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return null;
        }

        string identitySummary = "-";
        try
        {
            DeviceIdentity id = await transport.ReadDeviceIdentificationAsync(unitId, 0x01, 0x00, ct).ConfigureAwait(false);
            string combined = $"{id.VendorName} {id.ProductCode} {id.MajorMinorRevision}".Trim();
            if (!string.IsNullOrWhiteSpace(combined))
                identitySummary = combined;
        }
        catch
        {
            // FC 43/14 is optional
        }

        ModbusConnectionOptions cloned = templateOptions.Clone();
        cloned.UnitId = unitId;
        cloned.TimeoutMs = 1000;
        cloned.RetryCount = 2;
        cloned.AutoReconnect = true;

        return new DiscoveredDeviceEntry
        {
            Options = cloned,
            EndpointDisplay = endpointDisplay,
            ParametersDisplay = parametersDisplay,
            ResponseDetail = responseDetail,
            DeviceIdentitySummary = identitySummary
        };
    }

    private static async Task<bool> IsTcpPortOpenAsync(IPAddress ip, int port, int timeoutMs, CancellationToken ct)
    {
        using var tcp = new TcpClient();
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(Math.Clamp(timeoutMs, 80, 3000));
        try
        {
            await tcp.ConnectAsync(ip, port, timeoutCts.Token).ConfigureAwait(false);
            return true;
        }
        catch
        {
            return false;
        }
    }

    internal static IReadOnlyList<IPAddress> ExpandIpRange(string startIpText, string endIpText)
    {
        if (!IPAddress.TryParse(startIpText.Trim(), out IPAddress? startIp) ||
            startIp.AddressFamily != AddressFamily.InterNetwork)
            throw new ArgumentException($"Geçersiz başlangıç IP adresi: {startIpText}");

        if (!IPAddress.TryParse(endIpText.Trim(), out IPAddress? endIp) ||
            endIp.AddressFamily != AddressFamily.InterNetwork)
            throw new ArgumentException($"Geçersiz bitiş IP adresi: {endIpText}");

        uint start = IpToUInt32(startIp);
        uint end = IpToUInt32(endIp);
        if (end < start)
            (start, end) = (end, start);

        // Guard against accidental huge /16 sweeps
        uint count = Math.Min(1024u, end - start + 1);
        var list = new List<IPAddress>((int)count);
        for (uint i = 0; i < count; i++)
            list.Add(UInt32ToIp(start + i));

        return list;
    }

    private static uint IpToUInt32(IPAddress ip)
    {
        byte[] b = ip.GetAddressBytes();
        return ((uint)b[0] << 24) | ((uint)b[1] << 16) | ((uint)b[2] << 8) | b[3];
    }

    private static IPAddress UInt32ToIp(uint value)
        => new([(byte)(value >> 24), (byte)(value >> 16), (byte)(value >> 8), (byte)value]);

    private static (byte Start, byte End) NormalizeUnitRange(byte start, byte end)
    {
        byte s = Math.Clamp(start, (byte)1, (byte)247);
        byte e = Math.Clamp(end, (byte)1, (byte)247);
        return e < s ? (e, s) : (s, e);
    }

    private static string FormatParityShort(ModbusParity parity) => parity switch
    {
        ModbusParity.Even => "E",
        ModbusParity.Odd => "O",
        ModbusParity.Mark => "M",
        ModbusParity.Space => "S",
        _ => "N"
    };
}
