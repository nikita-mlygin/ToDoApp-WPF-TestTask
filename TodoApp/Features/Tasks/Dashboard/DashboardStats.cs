namespace TodoApp.Features.Tasks.Dashboard;

public sealed record DashboardStatsDto(
    int Total,
    int InProgress,
    int Completed,
    int DueToday,
    int DueTomorrow,
    int DueLater,
    int Urgent,
    int Overdue
);
