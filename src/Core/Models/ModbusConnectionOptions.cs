namespace ModbusStudio.Core.Models;

/// <summary>
/// Connection parameters for TCP, RTU, RTU-over-TCP, and ASCII transports.
/// </summary>
public sealed class ModbusConnectionOptions
{
    public ModbusTransportKind TransportKind { get; set; } = ModbusTransportKind.Tcp;

    // TCP / RTU-over-TCP settings
    public string Host { get; set; } = "127.0.0.1";
    public int Port { get; set; } = 502;

    // Serial settings (RTU / ASCII)
    public string PortName { get; set; } = "COM1";
    public int BaudRate { get; set; } = 9600;
    public int DataBits { get; set; } = 8;
    public ModbusParity Parity { get; set; } = ModbusParity.None;
    public ModbusStopBits StopBits { get; set; } = ModbusStopBits.One;

    // Protocol and reliability settings
    public byte UnitId { get; set; } = 1;
    public int TimeoutMs { get; set; } = 1000;
    public int RetryCount { get; set; } = 2;
    public bool AutoReconnect { get; set; } = true;
    public int ReconnectDelayMs { get; set; } = 1500;

    public ModbusConnectionOptions Clone() => new()
    {
        TransportKind = TransportKind,
        Host = Host,
        Port = Port,
        PortName = PortName,
        BaudRate = BaudRate,
        DataBits = DataBits,
        Parity = Parity,
        StopBits = StopBits,
        UnitId = UnitId,
        TimeoutMs = TimeoutMs,
        RetryCount = RetryCount,
        AutoReconnect = AutoReconnect,
        ReconnectDelayMs = ReconnectDelayMs
    };
}
