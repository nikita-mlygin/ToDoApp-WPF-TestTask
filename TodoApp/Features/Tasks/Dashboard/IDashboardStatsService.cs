using System;
using System.Collections.Generic;
using System.Text;
using TodoApp.Features.Tasks.ListView;

namespace TodoApp.Features.Tasks.Dashboard;

public interface IDashboardStatsService
{
    Task<DashboardStatsDto> GetAsync();
    Task<List<TaskItem>> GetUrgentTasksAsync();
    Task<List<TaskItem>> GetOverdueTasksAsync();
}
