using ModbusStudio.Core.Models;

namespace ModbusStudio.Core.Interfaces;

/// <summary>
/// Protocol-agnostic asynchronous Modbus transport abstraction.
/// All register and coil addresses are 0-based (0..65535).
/// </summary>
public interface IModbusTransport : IAsyncDisposable
{
    ModbusConnectionOptions Options { get; }
    bool IsConnected { get; }

    /// <summary>
    /// Raised whenever a raw TX or RX frame passes through the transport.
    /// </summary>
    event EventHandler<RawFrameRecord>? RawFrameCaptured;

    /// <summary>
    /// Raised when transport connection status changes or an error/reconnect occurs.
    /// </summary>
    event EventHandler<string>? StatusMessageRaised;

    /// <summary>
    /// Raised when connection state transitions between connected and disconnected.
    /// </summary>
    event EventHandler<bool>? ConnectionStateChanged;

    Task ConnectAsync(CancellationToken cancellationToken = default);
    Task DisconnectAsync(CancellationToken cancellationToken = default);

    Task<bool[]> ReadCoilsAsync(byte unitId, ushort startAddress, ushort count, CancellationToken cancellationToken = default);
    Task<bool[]> ReadDiscreteInputsAsync(byte unitId, ushort startAddress, ushort count, CancellationToken cancellationToken = default);
    Task<ushort[]> ReadHoldingRegistersAsync(byte unitId, ushort startAddress, ushort count, CancellationToken cancellationToken = default);
    Task<ushort[]> ReadInputRegistersAsync(byte unitId, ushort startAddress, ushort count, CancellationToken cancellationToken = default);

    Task WriteSingleCoilAsync(byte unitId, ushort address, bool value, CancellationToken cancellationToken = default);
    Task WriteSingleRegisterAsync(byte unitId, ushort address, ushort value, CancellationToken cancellationToken = default);
    Task WriteMultipleCoilsAsync(byte unitId, ushort startAddress, IReadOnlyList<bool> values, CancellationToken cancellationToken = default);
    Task WriteMultipleRegistersAsync(byte unitId, ushort startAddress, IReadOnlyList<ushort> values, CancellationToken cancellationToken = default);

    Task<DeviceIdentity> ReadDeviceIdentificationAsync(byte unitId, byte readDeviceIdCode = 0x01, byte objectId = 0x00, CancellationToken cancellationToken = default);
}
