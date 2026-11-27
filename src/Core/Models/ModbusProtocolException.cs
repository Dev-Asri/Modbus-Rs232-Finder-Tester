namespace ModbusStudio.Core.Models;

/// <summary>
/// Exception thrown when a Modbus slave responds with a protocol exception code or malformed frame.
/// </summary>
public sealed class ModbusProtocolException : Exception
{
    public byte FunctionCode { get; }
    public byte? ExceptionCode { get; }

    public ModbusProtocolException(string message)
        : base(message)
    {
    }

    public ModbusProtocolException(byte functionCode, byte exceptionCode)
        : base(ModbusExceptionHelper.GetTurkishDescription(exceptionCode))
    {
        FunctionCode = functionCode;
        ExceptionCode = exceptionCode;
    }

    public ModbusProtocolException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
