using CommunityToolkit.Mvvm.ComponentModel;
using TodoApp.Core.Abstractions;
using TodoApp.Core.Dialog;
using TodoApp.Core.Navigation;
using TodoApp.Features.Menu;
using TodoApp.Features.Tasks.ListView;
using TodoApp.Features.Tasks.TasksPage;

namespace TodoApp;

public sealed partial class MainViewModel : BasePageViewModel
{
    [ObservableProperty]
    private MenuViewModel menuVm;

    public DialogService DialogService { get; }

    public Navigator Navigator { get; }

    public MainViewModel(Navigator navigator, DialogService dialogService)
    {
        Navigator = navigator;
        DialogService = dialogService;
        navigator.Open<TasksPageViewModel>();
        menuVm = new MenuViewModel(navigator);
    }
}
