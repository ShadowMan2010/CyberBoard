using CyberBoard.Core.Models;

namespace CyberBoard.Storage;

public class ProjectRepository
{
    private readonly DatabaseContext _database;

    public ProjectRepository(DatabaseContext database)
    {
        _database = database;
    }

    public async Task AddOrUpdateRecentProjectAsync(Project project, CancellationToken ct = default)
    {
        var sql = """
            INSERT INTO RecentProjects (Id, Name, FilePath, LastOpened, IsPinned)
            VALUES (@Id, @Name, @FilePath, @LastOpened, @IsPinned)
            ON CONFLICT(Id) DO UPDATE SET
                Name = @Name,
                FilePath = @FilePath,
                LastOpened = @LastOpened,
                IsPinned = @IsPinned
            """;

        var parameters = new Dictionary<string, object?>
        {
            ["@Id"] = project.Id.ToString(),
            ["@Name"] = project.Name,
            ["@FilePath"] = project.FilePath ?? string.Empty,
            ["@LastOpened"] = project.ModifiedAt.ToString("o"),
            ["@IsPinned"] = 0
        };

        await _database.ExecuteNonQueryAsync(sql, parameters);
    }

    public async Task<List<Project>> GetRecentProjectsAsync(int limit = 20, CancellationToken ct = default)
    {
        var sql = """
            SELECT Id, Name, FilePath, LastOpened, IsPinned
            FROM RecentProjects
            ORDER BY IsPinned DESC, LastOpened DESC
            LIMIT @Limit
            """;

        var parameters = new Dictionary<string, object?> { ["@Limit"] = limit };
        var rows = await _database.ExecuteReaderAsync(sql, parameters);

        return rows.Select(MapToProject).ToList();
    }

    public async Task RemoveRecentProjectAsync(Guid projectId, CancellationToken ct = default)
    {
        var sql = "DELETE FROM RecentProjects WHERE Id = @Id";
        var parameters = new Dictionary<string, object?> { ["@Id"] = projectId.ToString() };
        await _database.ExecuteNonQueryAsync(sql, parameters);
    }

    public async Task PinProjectAsync(Guid projectId, CancellationToken ct = default)
    {
        var sql = "UPDATE RecentProjects SET IsPinned = 1 WHERE Id = @Id";
        var parameters = new Dictionary<string, object?> { ["@Id"] = projectId.ToString() };
        await _database.ExecuteNonQueryAsync(sql, parameters);
    }

    public async Task UnpinProjectAsync(Guid projectId, CancellationToken ct = default)
    {
        var sql = "UPDATE RecentProjects SET IsPinned = 0 WHERE Id = @Id";
        var parameters = new Dictionary<string, object?> { ["@Id"] = projectId.ToString() };
        await _database.ExecuteNonQueryAsync(sql, parameters);
    }

    public async Task<List<Project>> SearchProjectsAsync(string query, CancellationToken ct = default)
    {
        var sql = """
            SELECT Id, Name, FilePath, LastOpened, IsPinned
            FROM RecentProjects
            WHERE Name LIKE @Query OR FilePath LIKE @Query
            ORDER BY IsPinned DESC, LastOpened DESC
            """;

        var parameters = new Dictionary<string, object?> { ["@Query"] = $"%{query}%" };
        var rows = await _database.ExecuteReaderAsync(sql, parameters);

        return rows.Select(MapToProject).ToList();
    }

    public async Task<List<Project>> GetPinnedProjectsAsync(CancellationToken ct = default)
    {
        var sql = """
            SELECT Id, Name, FilePath, LastOpened, IsPinned
            FROM RecentProjects
            WHERE IsPinned = 1
            ORDER BY LastOpened DESC
            """;

        var rows = await _database.ExecuteReaderAsync(sql);

        return rows.Select(MapToProject).ToList();
    }

    public async Task AddTagAsync(Guid projectId, string tagName, CancellationToken ct = default)
    {
        var tagId = Guid.NewGuid().ToString();

        var insertTagSql = """
            INSERT OR IGNORE INTO Tags (Id, Name) VALUES (@TagId, @TagName)
            """;
        await _database.ExecuteNonQueryAsync(insertTagSql, new Dictionary<string, object?>
        {
            ["@TagId"] = tagId,
            ["@TagName"] = tagName
        });

        var getTagIdSql = "SELECT Id FROM Tags WHERE Name = @TagName";
        var resolvedTagId = await _database.ExecuteScalarAsync<string>(getTagIdSql, new Dictionary<string, object?>
        {
            ["@TagName"] = tagName
        });

        if (resolvedTagId is null) return;

        var linkSql = """
            INSERT OR IGNORE INTO ProjectTags (ProjectId, TagId) VALUES (@ProjectId, @TagId)
            """;
        await _database.ExecuteNonQueryAsync(linkSql, new Dictionary<string, object?>
        {
            ["@ProjectId"] = projectId.ToString(),
            ["@TagId"] = resolvedTagId
        });
    }

    public async Task<List<string>> GetProjectTagsAsync(Guid projectId, CancellationToken ct = default)
    {
        var sql = """
            SELECT t.Name
            FROM Tags t
            INNER JOIN ProjectTags pt ON t.Id = pt.TagId
            WHERE pt.ProjectId = @ProjectId
            """;

        var parameters = new Dictionary<string, object?> { ["@ProjectId"] = projectId.ToString() };
        var rows = await _database.ExecuteReaderAsync(sql, parameters);

        return rows.Select(r => (string)r["Name"]!).ToList();
    }

    private static Project MapToProject(Dictionary<string, object?> row)
    {
        return new Project
        {
            Id = Guid.Parse((string)row["Id"]!),
            Name = (string)row["Name"]!,
            FilePath = row["FilePath"] as string,
            ModifiedAt = DateTime.TryParse(row["LastOpened"]?.ToString(), out var dt) ? dt : DateTime.MinValue
        };
    }
}
