using CyberBoard.Core.Models;

namespace CyberBoard.Core.Services;

public interface IProjectService
{
    Task<Project> CreateProjectAsync(string name, string? description = null);
    Task<Project?> GetProjectAsync(Guid projectId);
    Task<IReadOnlyList<Project>> GetAllProjectsAsync();
    Task UpdateProjectAsync(Project project);
    Task DeleteProjectAsync(Guid projectId);

    Task<Notebook> CreateNotebookAsync(Guid projectId, string name);
    Task<Notebook?> GetNotebookAsync(Guid notebookId);
    Task UpdateNotebookAsync(Notebook notebook);
    Task DeleteNotebookAsync(Guid notebookId);

    Task<Page> CreatePageAsync(Guid notebookId, string? name = null);
    Task<Page?> GetPageAsync(Guid pageId);
    Task UpdatePageAsync(Page page);
    Task DeletePageAsync(Guid pageId);
    Task ReorderPagesAsync(Guid notebookId, IReadOnlyList<Guid> pageIds);

    Task SaveProjectAsync(Guid projectId, string filePath);
    Task<Project?> LoadProjectAsync(string filePath);
}
