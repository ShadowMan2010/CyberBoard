using Microsoft.Data.Sqlite;

namespace CyberBoard.Storage;

public class DatabaseContext : IDisposable
{
    private readonly string _connectionString;
    private readonly string _dbPath;
    private SqliteConnection? _connection;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private bool _initialized;
    private bool _disposed;

    public DatabaseContext()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        var directory = Path.Combine(appData, "CyberBoard");
        Directory.CreateDirectory(directory);

        _dbPath = Path.Combine(directory, "cyberboard.db");
        _connectionString = $"Data Source={_dbPath}";
    }

    public DatabaseContext(string dbPath)
    {
        _dbPath = dbPath;
        var directory = Path.GetDirectoryName(dbPath);
        if (directory is not null)
            Directory.CreateDirectory(directory);

        _connectionString = $"Data Source={_dbPath}";
    }

    public async Task<SqliteConnection> GetConnectionAsync()
    {
        if (_connection is not null && _connection.State == System.Data.ConnectionState.Open)
            return _connection;

        _connection = new SqliteConnection(_connectionString);
        await _connection.OpenAsync();

        if (!_initialized)
        {
            await InitializeAsync(_connection);
            _initialized = true;
        }

        return _connection;
    }

    public async Task<int> ExecuteNonQueryAsync(string commandText, Dictionary<string, object?>? parameters = null)
    {
        await _semaphore.WaitAsync();
        try
        {
            var connection = await GetConnectionAsync();
            using var command = connection.CreateCommand();
            command.CommandText = commandText;
            AddParameters(command, parameters);
            return await command.ExecuteNonQueryAsync();
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<T?> ExecuteScalarAsync<T>(string commandText, Dictionary<string, object?>? parameters = null)
    {
        await _semaphore.WaitAsync();
        try
        {
            var connection = await GetConnectionAsync();
            using var command = connection.CreateCommand();
            command.CommandText = commandText;
            AddParameters(command, parameters);
            var result = await command.ExecuteScalarAsync();
            if (result is null or DBNull)
                return default;
            return (T)Convert.ChangeType(result, typeof(T));
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<List<Dictionary<string, object?>>> ExecuteReaderAsync(
        string commandText,
        Dictionary<string, object?>? parameters = null)
    {
        await _semaphore.WaitAsync();
        try
        {
            var connection = await GetConnectionAsync();
            using var command = connection.CreateCommand();
            command.CommandText = commandText;
            AddParameters(command, parameters);

            var results = new List<Dictionary<string, object?>>();
            using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var row = new Dictionary<string, object?>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    var name = reader.GetName(i);
                    row[name] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                }
                results.Add(row);
            }
            return results;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<SqliteTransaction> BeginTransactionAsync()
    {
        var connection = await GetConnectionAsync();
        var transaction = await connection.BeginTransactionAsync();
        return (SqliteTransaction)transaction;
    }

    private static void AddParameters(SqliteCommand command, Dictionary<string, object?>? parameters)
    {
        if (parameters is null) return;
        foreach (var (key, value) in parameters)
        {
            var parameter = command.CreateParameter();
            parameter.ParameterName = key;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
    }

    private async Task InitializeAsync(SqliteConnection connection)
    {
        using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE TABLE IF NOT EXISTS RecentProjects (
                Id TEXT PRIMARY KEY,
                Name TEXT NOT NULL,
                FilePath TEXT NOT NULL,
                LastOpened DATETIME NOT NULL,
                IsPinned INTEGER NOT NULL DEFAULT 0,
                Thumbnail BLOB
            );

            CREATE TABLE IF NOT EXISTS Tags (
                Id TEXT PRIMARY KEY,
                Name TEXT NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS ProjectTags (
                ProjectId TEXT NOT NULL,
                TagId TEXT NOT NULL,
                PRIMARY KEY (ProjectId, TagId),
                FOREIGN KEY (ProjectId) REFERENCES RecentProjects(Id) ON DELETE CASCADE,
                FOREIGN KEY (TagId) REFERENCES Tags(Id) ON DELETE CASCADE
            );

            CREATE TABLE IF NOT EXISTS Settings (
                Key TEXT PRIMARY KEY,
                Value TEXT NOT NULL
            );

            CREATE TABLE IF NOT EXISTS Shortcuts (
                Id TEXT PRIMARY KEY,
                KeyCombination TEXT NOT NULL,
                Action TEXT NOT NULL,
                Description TEXT NOT NULL
            );
            """;
        await command.ExecuteNonQueryAsync();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _connection?.Close();
        _connection?.Dispose();
        _semaphore.Dispose();
        GC.SuppressFinalize(this);
    }
}
