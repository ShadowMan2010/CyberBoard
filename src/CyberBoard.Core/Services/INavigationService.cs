using CyberBoard.Core.Models;

namespace CyberBoard.Core.Services;

public interface INavigationService
{
    Page? CurrentPage { get; }
    Notebook? CurrentNotebook { get; }
    Project? CurrentProject { get; }

    void NavigateToPage(Guid pageId);
    void NavigateToNotebook(Guid notebookId);
    void NavigateToProject(Guid projectId);
    void GoBack();
    void GoForward();
    bool CanGoBack { get; }
    bool CanGoForward { get; }

    event EventHandler<Page>? PageChanged;
    event EventHandler<Notebook>? NotebookChanged;
}
