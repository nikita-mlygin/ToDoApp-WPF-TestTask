using Mapster;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TodoApp.Features.Tasks.ListView;
using TodoApp.Infrastructure;

namespace TodoApp.Features.Tasks.Dashboard;

public sealed class DashboardStatsService(TodoAppDbContext db) : IDashboardStatsService
{
    public async Task<DashboardStatsDto> GetAsync()
    {
        var now = DateTime.UtcNow;
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var afterTomorrow = today.AddDays(2);
        var urgentLimit = now.AddHours(24);

        var total = await db.Tasks.CountAsync();

        var inProgress = await db.Tasks
            .CountAsync(t => t.Status == Domain.TaskStatus.InProgress);

        var completed = await db.Tasks
            .CountAsync(t => t.Status == Domain.TaskStatus.Completed);

        var dueToday = await db.Tasks
            .CountAsync(t => t.Deadline.HasValue &&
                             t.Deadline.Value.Date == today);

        var dueTomorrow = await db.Tasks
            .CountAsync(t => t.Deadline.HasValue &&
                             t.Deadline.Value.Date == tomorrow);

        var dueLater = await db.Tasks
            .CountAsync(t => t.Deadline.HasValue &&
                             t.Deadline.Value.Date >= afterTomorrow);

        var urgent = await db.Tasks
            .CountAsync(t =>
                t.Status == Domain.TaskStatus.InProgress &&
                t.Deadline.HasValue &&
                t.Deadline.Value > now &&
                t.Deadline.Value <= urgentLimit);

        var overdue = await db.Tasks
            .CountAsync(t =>
                t.Status != Domain.TaskStatus.Completed &&
                t.Deadline.HasValue &&
                t.Deadline.Value < now);

        return new DashboardStatsDto(
            total,
            inProgress,
            completed,
            dueToday,
            dueTomorrow,
            dueLater,
            urgent,
            overdue);
    }

    public async Task<List<TaskItem>> GetOverdueTasksAsync()
    {
        var now = DateTime.UtcNow;

        return (await db.Tasks
            .AsNoTracking()
            .Where(t =>
                t.Status != Domain.TaskStatus.Completed &&
                t.Deadline.HasValue &&
                t.Deadline.Value < now)
            .OrderBy(t => t.Deadline)
            .ToListAsync())
            .Adapt<List<TaskItem>>();
    }

    public async Task<List<TaskItem>> GetUrgentTasksAsync()
    {
        var now = DateTime.UtcNow;
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);
        var afterTomorrow = today.AddDays(2);
        var urgentLimit = now.AddHours(24);

        return (await db.Tasks
            .AsNoTracking()
            .Where(t =>
                t.Status == Domain.TaskStatus.InProgress &&
                t.Deadline.HasValue &&
                t.Deadline.Value > now &&
                t.Deadline.Value <= urgentLimit)
            .ToListAsync()).Adapt<List<TaskItem>>();
    }
}
