namespace ModbusStudio.Core.Models;

/// <summary>
/// Captures a single raw TX or RX Modbus ADU frame with millisecond precision.
/// </summary>
public sealed class RawFrameRecord
{
    public DateTimeOffset Timestamp { get; init; } = DateTimeOffset.Now;
    public FrameDirection Direction { get; init; }
    public ModbusTransportKind TransportKind { get; init; }
    public byte UnitId { get; init; }
    public byte[] RawBytes { get; init; } = Array.Empty<byte>();
    public int HeaderBytesCount { get; init; }
    public int ChecksumBytesCount { get; init; }
    public string Summary { get; init; } = string.Empty;

    public string TimestampFormatted => Timestamp.ToLocalTime().ToString("HH:mm:ss.fff");

    public string DirectionText => Direction == FrameDirection.Tx ? "TX" : "RX";

    public string HexString => BitConverter.ToString(RawBytes).Replace('-', ' ');

    /// <summary>
    /// Formats header, PDU payload, and checksum segments distinctly for the Hex Sniffer view.
    /// </summary>
    public string HeaderHex => HeaderBytesCount > 0 && RawBytes.Length >= HeaderBytesCount
        ? BitConverter.ToString(RawBytes, 0, HeaderBytesCount).Replace('-', ' ')
        : string.Empty;

    public string PduHex
    {
        get
        {
            int pduStart = Math.Min(HeaderBytesCount, RawBytes.Length);
            int pduLength = Math.Max(0, RawBytes.Length - pduStart - ChecksumBytesCount);
            return pduLength > 0
                ? BitConverter.ToString(RawBytes, pduStart, pduLength).Replace('-', ' ')
                : string.Empty;
        }
    }

    public string ChecksumHex
    {
        get
        {
            if (ChecksumBytesCount <= 0 || RawBytes.Length < ChecksumBytesCount)
                return string.Empty;

            return BitConverter.ToString(RawBytes, RawBytes.Length - ChecksumBytesCount, ChecksumBytesCount).Replace('-', ' ');
        }
    }
}
