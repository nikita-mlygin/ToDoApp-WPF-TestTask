using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TodoApp.Core.Navigation;
using TodoApp.Features.Tasks.Dashboard;
using TodoApp.Features.Tasks.TasksPage;

namespace TodoApp.Features.Menu;

public sealed partial class MenuViewModel : ObservableObject
{
    public ObservableCollection<MenuItem> Items { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SidebarWidth), nameof(LogoWidth), nameof(ToggleIcon))]
    private bool isExpanded = true;

    private readonly Navigator navigation;

    public double SidebarWidth => IsExpanded ? 200 : 60;
    public double LogoWidth => IsExpanded ? 120 : 0;
    public string ToggleIcon => IsExpanded ? "«" : "»";

    [RelayCommand]
    private void Toggle()
    {
        IsExpanded = !IsExpanded;
    }

    public MenuViewModel(Navigator navigationService)
    {
        Items = [
            new("🏠", "dashboard", OpenDashboardCommand),
            new("📝", "tasks", OpenTasksCommand),
            new("⚙️", "settings", OpenSettingsCommand)];
        navigation = navigationService;
    }

    [RelayCommand]
    private void OpenDashboard()
    {
        navigation.Open<DashboardViewModel>();
    }

    [RelayCommand]
    private void OpenTasks()
    {
        navigation.Open<TasksPageViewModel>();
    }

    [RelayCommand]
    private void OpenSettings()
    {

    }
}
