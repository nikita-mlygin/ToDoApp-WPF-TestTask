using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.VisualBasic;
using TodoApp.Core.Abstractions;
using TodoApp.Features.Tasks.ListView;

namespace TodoApp.Features.Tasks.Dashboard;

public sealed partial class DashboardViewModel : BasePageViewModel
{
    private readonly IDashboardStatsService stats;

    public DashboardViewModel(IDashboardStatsService stats)
    {
        this.stats = stats;
        _ = LoadAsync();
    }

    [ObservableProperty] private int total;
    [ObservableProperty] private int inProgress;
    [ObservableProperty] private int completed;
    [ObservableProperty] private int dueToday;
    [ObservableProperty] private int dueTomorrow;
    [ObservableProperty] private int dueLater;
    [ObservableProperty] private int urgent;
    [ObservableProperty] private TaskItem[] urgentTasks = [];
    [ObservableProperty] private int overdue;
    [ObservableProperty] private TaskItem[] overdueTasks = [];

    [RelayCommand]
    private async Task LoadAsync()
    {
        var dto = await stats.GetAsync();
        UrgentTasks = [.. (await stats.GetUrgentTasksAsync())];
        OverdueTasks = [.. (await stats.GetOverdueTasksAsync())];

        Total = dto.Total;
        InProgress = dto.InProgress;
        Completed = dto.Completed;
        DueToday = dto.DueToday;
        DueTomorrow = dto.DueTomorrow;
        DueLater = dto.DueLater;
        Urgent = dto.Urgent;
        Overdue = dto.Overdue;
    }
}
