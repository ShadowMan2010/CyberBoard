using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CyberBoard.UI.ViewModels;

public partial class PagePanelViewModel : ViewModelBase
{
    [ObservableProperty]
    private int _currentPageIndex;

    public ObservableCollection<PageViewModel> Pages { get; set; } = [];

    [RelayCommand]
    private void AddPage()
    {
        var page = new PageViewModel
        {
            Name = $"Page {Pages.Count + 1}",
            PageIndex = Pages.Count
        };
        Pages.Add(page);
        CurrentPageIndex = Pages.Count - 1;
    }

    [RelayCommand]
    private void DeletePage()
    {
        if (Pages.Count <= 1) return;
        var idx = CurrentPageIndex;
        Pages.RemoveAt(idx);
        for (int i = 0; i < Pages.Count; i++)
            Pages[i].PageIndex = i;
        CurrentPageIndex = Math.Min(idx, Pages.Count - 1);
    }

    [RelayCommand]
    private void NavigateToPage(int pageIndex)
    {
        if (pageIndex >= 0 && pageIndex < Pages.Count)
            CurrentPageIndex = pageIndex;
    }

    [RelayCommand]
    private void MovePageUp()
    {
        if (CurrentPageIndex <= 0) return;
        var page = Pages[CurrentPageIndex];
        Pages.Move(CurrentPageIndex, CurrentPageIndex - 1);
        CurrentPageIndex--;
    }

    [RelayCommand]
    private void MovePageDown()
    {
        if (CurrentPageIndex >= Pages.Count - 1) return;
        var page = Pages[CurrentPageIndex];
        Pages.Move(CurrentPageIndex, CurrentPageIndex + 1);
        CurrentPageIndex++;
    }

    [RelayCommand]
    private void DuplicatePage()
    {
        if (Pages.Count == 0) return;
        var source = Pages[CurrentPageIndex];
        var dup = new PageViewModel
        {
            Name = source.Name + " (Copy)",
            PageIndex = Pages.Count
        };
        Pages.Insert(CurrentPageIndex + 1, dup);
        for (int i = 0; i < Pages.Count; i++)
            Pages[i].PageIndex = i;
        CurrentPageIndex = CurrentPageIndex + 1;
    }
}
