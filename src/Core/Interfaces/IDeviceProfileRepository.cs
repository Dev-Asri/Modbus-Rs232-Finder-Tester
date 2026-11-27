using ModbusStudio.Core.Models;

namespace ModbusStudio.Core.Interfaces;

/// <summary>
/// Loads, saves, validates, and matches device profile templates.
/// </summary>
public interface IDeviceProfileRepository
{
    Task<DeviceProfile> LoadAsync(string filePath, CancellationToken cancellationToken = default);
    Task SaveAsync(DeviceProfile profile, string filePath, CancellationToken cancellationToken = default);
    IReadOnlyList<string> Validate(DeviceProfile profile);
    Task<IReadOnlyList<(string FilePath, DeviceProfile Profile)>> LoadAllFromDirectoryAsync(string directoryPath, CancellationToken cancellationToken = default);
    Task<(string FilePath, DeviceProfile Profile)?> FindMatchingProfileAsync(DeviceIdentity identity, string directoryPath, CancellationToken cancellationToken = default);
}

/// <summary>
/// Periodic telemetry logger interface (CSV / SQLite).
/// </summary>
public interface IDataLogger : IAsyncDisposable
{
    bool IsLogging { get; }
    Task LogSampleAsync(string profileId, RegisterDefinition register, PollResult result, CancellationToken cancellationToken = default);
}
