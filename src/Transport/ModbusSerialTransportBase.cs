using System.IO.Ports;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Transport;

/// <summary>
/// Shared serial port lifecycle base class for Modbus RTU and Modbus ASCII transports.
/// </summary>
public abstract class ModbusSerialTransportBase : ModbusTransportBase
{
    protected SerialPort? SerialPort { get; private set; }

    protected ModbusSerialTransportBase(ModbusConnectionOptions options) : base(options)
    {
    }

    protected override Task ConnectCoreAsync(CancellationToken cancellationToken)
    {
        var port = new SerialPort(
            Options.PortName,
            Options.BaudRate,
            ToSystemParity(Options.Parity),
            Options.DataBits,
            ToSystemStopBits(Options.StopBits))
        {
            ReadTimeout = Math.Max(100, Options.TimeoutMs),
            WriteTimeout = Math.Max(100, Options.TimeoutMs)
        };

        port.Open();
        port.DiscardInBuffer();
        port.DiscardOutBuffer();
        SerialPort = port;
        return Task.CompletedTask;
    }

    protected override async Task DisconnectCoreAsync()
    {
        SerialPort? port = SerialPort;
        SerialPort = null;
        if (port is not null)
        {
            await Task.Run(() =>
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
            }).ConfigureAwait(false);
        }
    }

    /// <summary>
    /// Writes bytes to the serial port without queueing an uncancellable BaseStream async operation.
    /// </summary>
    internal static Task WriteSerialBytesAsync(SerialPort port, byte[] data, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (!port.IsOpen)
            throw new IOException("Seri port açık değil.");

        port.Write(data, 0, data.Length);
        return Task.CompletedTask;
    }

    /// <summary>
    /// Reads exact byte count from <see cref="SerialPort"/> by polling <see cref="SerialPort.BytesToRead"/>
    /// so that an unresponsive COM port never leaves a hung Win32 overlapped ReadFile in the kernel driver.
    /// </summary>
    internal static async Task ReadSerialBytesAsync(
        SerialPort port,
        byte[] buffer,
        int offset,
        int count,
        CancellationToken cancellationToken)
    {
        int totalRead = 0;
        while (totalRead < count)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!port.IsOpen)
                throw new IOException("Seri port kapandı.");

            int available = port.BytesToRead;
            if (available > 0)
            {
                int toRead = Math.Min(count - totalRead, available);
                int read = port.Read(buffer, offset + totalRead, toRead);
                if (read > 0)
                {
                    totalRead += read;
                    continue;
                }
            }

            await Task.Delay(4, cancellationToken).ConfigureAwait(false);
        }
    }

    internal static Parity ToSystemParity(ModbusParity parity) => parity switch
    {
        ModbusParity.Odd => Parity.Odd,
        ModbusParity.Even => Parity.Even,
        ModbusParity.Mark => Parity.Mark,
        ModbusParity.Space => Parity.Space,
        _ => Parity.None
    };

    internal static StopBits ToSystemStopBits(ModbusStopBits stopBits) => stopBits switch
    {
        ModbusStopBits.OnePointFive => StopBits.OnePointFive,
        ModbusStopBits.Two => StopBits.Two,
        _ => StopBits.One
    };
}
