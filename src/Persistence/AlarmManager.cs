using ModbusStudio.Core.Models;

namespace ModbusStudio.Persistence;

/// <summary>
/// Tracks alarm threshold transitions and produces timestamped alarm history events.
/// </summary>
public sealed class AlarmManager
{
    private readonly Dictionary<string, AlarmState> _previousStates = new(StringComparer.OrdinalIgnoreCase);

    public AlarmEvent? Evaluate(RegisterDefinition register, PollResult result)
    {
        if (!result.IsSuccess || !result.NumericValue.HasValue)
            return null;

        AlarmState current = result.AlarmState;
        _previousStates.TryGetValue(register.Id, out AlarmState previous);

        if (current == previous)
            return null;

        _previousStates[register.Id] = current;

        double? threshold = current switch
        {
            AlarmState.LowAlarm => register.AlarmLow,
            AlarmState.HighAlarm => register.AlarmHigh,
            _ => null
        };

        string message = current switch
        {
            AlarmState.LowAlarm => $"DÜŞÜK ALARM: {register.Name} = {result.DisplayValue} {register.Unit} (< {register.AlarmLow})",
            AlarmState.HighAlarm => $"YÜKSEK ALARM: {register.Name} = {result.DisplayValue} {register.Unit} (> {register.AlarmHigh})",
            _ => $"NORMALE DÖNDÜ: {register.Name} = {result.DisplayValue} {register.Unit}"
        };

        return new AlarmEvent
        {
            Timestamp = result.Timestamp,
            RegisterId = register.Id,
            RegisterName = register.Name,
            Value = result.NumericValue.Value,
            Threshold = threshold,
            Unit = register.Unit,
            State = current,
            Message = message
        };
    }

    public void Reset() => _previousStates.Clear();
}
