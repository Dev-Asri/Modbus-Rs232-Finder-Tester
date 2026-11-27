using System.Globalization;
using System.Text;
using Microsoft.Data.Sqlite;
using ModbusStudio.Core.Interfaces;
using ModbusStudio.Core.Models;

namespace ModbusStudio.Persistence;

/// <summary>
/// Asynchronous telemetry logger writing samples to CSV and/or SQLite databases.
/// </summary>
public sealed class DataLoggerService : IDataLogger, IDisposable
{
    private readonly SemaphoreSlim _writeLock = new(1, 1);
    private StreamWriter? _csvWriter;
    private SqliteConnection? _sqliteConnection;
    private int _disposed;

    public bool IsLogging { get; private set; }
    public string? CsvPath { get; private set; }
    public string? SqlitePath { get; private set; }

    public async Task StartAsync(string? csvPath, string? sqlitePath, CancellationToken cancellationToken = default)
    {
        await StopAsync().ConfigureAwait(false);

        if (!string.IsNullOrWhiteSpace(csvPath))
        {
            string? dir = Path.GetDirectoryName(csvPath);
            if (!string.IsNullOrWhiteSpace(dir))
                Directory.CreateDirectory(dir);

            bool fileExists = File.Exists(csvPath) && new FileInfo(csvPath).Length > 0;
            _csvWriter = new StreamWriter(csvPath, append: true, new UTF8Encoding(true));
            if (!fileExists)
                await _csvWriter.WriteLineAsync("TimestampUtc;ProfileId;RegisterId;RegisterName;RawDisplay;NumericValue;DisplayValue;Unit;AlarmState").ConfigureAwait(false);
            CsvPath = csvPath;
        }

        if (!string.IsNullOrWhiteSpace(sqlitePath))
        {
            string? dir = Path.GetDirectoryName(sqlitePath);
            if (!string.IsNullOrWhiteSpace(dir))
                Directory.CreateDirectory(dir);

            _sqliteConnection = new SqliteConnection($"Data Source={sqlitePath}");
            await _sqliteConnection.OpenAsync(cancellationToken).ConfigureAwait(false);

            await using var cmd = _sqliteConnection.CreateCommand();
            cmd.CommandText = """
                CREATE TABLE IF NOT EXISTS TelemetrySamples (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    TimestampUtc TEXT NOT NULL,
                    ProfileId TEXT NOT NULL,
                    RegisterId TEXT NOT NULL,
                    RegisterName TEXT NOT NULL,
                    RawDisplay TEXT NOT NULL,
                    NumericValue REAL NULL,
                    DisplayValue TEXT NOT NULL,
                    Unit TEXT NOT NULL,
                    AlarmState TEXT NOT NULL
                );
                CREATE INDEX IF NOT EXISTS IX_TelemetrySamples_RegTime
                    ON TelemetrySamples (RegisterId, TimestampUtc);
                """;
            await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            SqlitePath = sqlitePath;
        }

        IsLogging = _csvWriter is not null || _sqliteConnection is not null;
    }

    public async Task LogSampleAsync(string profileId, RegisterDefinition register, PollResult result, CancellationToken cancellationToken = default)
    {
        if (!IsLogging || !result.IsSuccess)
            return;

        await _writeLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            string ts = result.Timestamp.UtcDateTime.ToString("O", CultureInfo.InvariantCulture);

            if (_csvWriter is not null)
            {
                string numStr = result.NumericValue?.ToString("G", CultureInfo.InvariantCulture) ?? string.Empty;
                string line = string.Join(';',
                    ts,
                    EscapeCsv(profileId),
                    EscapeCsv(register.Id),
                    EscapeCsv(register.Name),
                    EscapeCsv(result.RawDisplay),
                    numStr,
                    EscapeCsv(result.DisplayValue),
                    EscapeCsv(register.Unit),
                    result.AlarmState.ToString());
                await _csvWriter.WriteLineAsync(line.AsMemory(), cancellationToken).ConfigureAwait(false);
                await _csvWriter.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            if (_sqliteConnection is not null)
            {
                await using var cmd = _sqliteConnection.CreateCommand();
                cmd.CommandText = """
                    INSERT INTO TelemetrySamples
                        (TimestampUtc, ProfileId, RegisterId, RegisterName, RawDisplay, NumericValue, DisplayValue, Unit, AlarmState)
                    VALUES
                        ($ts, $pid, $rid, $rname, $raw, $num, $disp, $unit, $alarm);
                    """;
                cmd.Parameters.AddWithValue("$ts", ts);
                cmd.Parameters.AddWithValue("$pid", profileId);
                cmd.Parameters.AddWithValue("$rid", register.Id);
                cmd.Parameters.AddWithValue("$rname", register.Name);
                cmd.Parameters.AddWithValue("$raw", result.RawDisplay);
                cmd.Parameters.AddWithValue("$num", result.NumericValue.HasValue ? result.NumericValue.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("$disp", result.DisplayValue);
                cmd.Parameters.AddWithValue("$unit", register.Unit ?? string.Empty);
                cmd.Parameters.AddWithValue("$alarm", result.AlarmState.ToString());
                await cmd.ExecuteNonQueryAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        finally
        {
            _writeLock.Release();
        }
    }

    public async Task StopAsync()
    {
        await _writeLock.WaitAsync().ConfigureAwait(false);
        try
        {
            IsLogging = false;
            if (_csvWriter is not null)
            {
                await _csvWriter.FlushAsync().ConfigureAwait(false);
                await _csvWriter.DisposeAsync().ConfigureAwait(false);
                _csvWriter = null;
            }

            if (_sqliteConnection is not null)
            {
                await _sqliteConnection.DisposeAsync().ConfigureAwait(false);
                _sqliteConnection = null;
            }

            CsvPath = null;
            SqlitePath = null;
        }
        finally
        {
            _writeLock.Release();
        }
    }

    private static string EscapeCsv(string value)
        => value.Contains(';') || value.Contains('"')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;

    public async ValueTask DisposeAsync()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        await StopAsync().ConfigureAwait(false);
        _writeLock.Dispose();
    }

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) != 0)
            return;

        IsLogging = false;
        _csvWriter?.Dispose();
        _csvWriter = null;
        _sqliteConnection?.Dispose();
        _sqliteConnection = null;
        _writeLock.Dispose();
    }
}
