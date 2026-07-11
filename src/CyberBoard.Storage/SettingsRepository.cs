namespace CyberBoard.Storage;

public class SettingsRepository
{
    private readonly DatabaseContext _database;

    public SettingsRepository(DatabaseContext database)
    {
        _database = database;
    }

    public async Task<string?> GetAsync(string key, CancellationToken ct = default)
    {
        var sql = "SELECT Value FROM Settings WHERE Key = @Key";
        var parameters = new Dictionary<string, object?> { ["@Key"] = key };
        return await _database.ExecuteScalarAsync<string>(sql, parameters);
    }

    public async Task SetAsync(string key, string value, CancellationToken ct = default)
    {
        var sql = """
            INSERT INTO Settings (Key, Value) VALUES (@Key, @Value)
            ON CONFLICT(Key) DO UPDATE SET Value = @Value
            """;

        var parameters = new Dictionary<string, object?>
        {
            ["@Key"] = key,
            ["@Value"] = value
        };

        await _database.ExecuteNonQueryAsync(sql, parameters);
    }

    public async Task<string> GetOrDefaultAsync(string key, string defaultValue, CancellationToken ct = default)
    {
        var value = await GetAsync(key, ct);
        return value ?? defaultValue;
    }

    public async Task<bool> GetBoolAsync(string key, bool defaultValue = false, CancellationToken ct = default)
    {
        var value = await GetAsync(key, ct);
        if (value is null) return defaultValue;
        return bool.TryParse(value, out var result) ? result : defaultValue;
    }

    public async Task<int> GetIntAsync(string key, int defaultValue = 0, CancellationToken ct = default)
    {
        var value = await GetAsync(key, ct);
        if (value is null) return defaultValue;
        return int.TryParse(value, out var result) ? result : defaultValue;
    }

    public async Task<float> GetFloatAsync(string key, float defaultValue = 0f, CancellationToken ct = default)
    {
        var value = await GetAsync(key, ct);
        if (value is null) return defaultValue;
        return float.TryParse(value, out var result) ? result : defaultValue;
    }

    public async Task RemoveAsync(string key, CancellationToken ct = default)
    {
        var sql = "DELETE FROM Settings WHERE Key = @Key";
        var parameters = new Dictionary<string, object?> { ["@Key"] = key };
        await _database.ExecuteNonQueryAsync(sql, parameters);
    }

    public async Task<Dictionary<string, string>> GetAllAsync(CancellationToken ct = default)
    {
        var sql = "SELECT Key, Value FROM Settings";
        var rows = await _database.ExecuteReaderAsync(sql);

        var result = new Dictionary<string, string>();
        foreach (var row in rows)
        {
            var key = (string)row["Key"]!;
            var value = (string)row["Value"]!;
            result[key] = value;
        }
        return result;
    }
}
