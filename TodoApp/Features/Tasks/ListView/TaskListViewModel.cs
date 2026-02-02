using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows.Data;
using TodoApp.Core.Dialog;
using TodoApp.Features.Tasks.Add;
using TodoApp.Features.Tasks.Filters;
using TodoApp.Features.Tasks.Sync;
using TodoApp.Features.Tasks.TasksPage;
using TodoApp.Features.Tasks.Update;
using TodoApp.Infrastructure;

namespace TodoApp.Features.Tasks.ListView;

public sealed partial class TaskListViewModel(
    TodoAppDbContext db,
    ITaskSyncService syncService, DialogService dialogService) : ObservableObject
{
    public ObservableCollection<TaskItem> Tasks { get; } = [];
    public IReadOnlyList<Domain.TaskStatus> AvailableStatuses { get; } =
    Enum.GetValues<Domain.TaskStatus>();

    public void ApplySort(TaskSortOption sort)
    {
        TasksView.SortDescriptions.Clear();
        switch (sort)
        {
            case TaskSortOption.CreatedDesc:
                TasksView.SortDescriptions.Add(new SortDescription(nameof(TaskItem.CreatedAt), ListSortDirection.Descending));
                break;
            case TaskSortOption.CreatedAsc:
                TasksView.SortDescriptions.Add(new SortDescription(nameof(TaskItem.CreatedAt), ListSortDirection.Ascending));
                break;
            case TaskSortOption.Deadline:
                TasksView.SortDescriptions.Add(new SortDescription(nameof(TaskItem.Deadline), ListSortDirection.Ascending));
                break;
            case TaskSortOption.Status:
                TasksView.SortDescriptions.Add(new SortDescription(nameof(TaskItem.Status), ListSortDirection.Ascending));
                break;
        }
        TasksView.Refresh();
    }



    private ICollectionView? tasksView;
    public ICollectionView TasksView
    {
        get
        {
            tasksView ??= CollectionViewSource.GetDefaultView(Tasks);
            tasksView.Filter = FilterTasks;
            return tasksView;
        }
    }

    [ObservableProperty]
    private double urgentHoursThreshold = 24;

    partial void OnUrgentHoursThresholdChanged(double value) => TasksView.Refresh();

    [ObservableProperty]
    private Domain.TaskStatus? statusFilter;

    partial void OnStatusFilterChanged(Domain.TaskStatus? value) => TasksView.Refresh();

    [ObservableProperty]
    private DateTime? createdFrom;

    partial void OnCreatedFromChanged(DateTime? value) => TasksView.Refresh();

    [ObservableProperty]
    private DateTime? createdTo;

    partial void OnCreatedToChanged(DateTime? value) => TasksView.Refresh();

    [ObservableProperty]
    private DateTime? deadlineFrom;

    partial void OnDeadlineFromChanged(DateTime? value) => TasksView.Refresh();

    [ObservableProperty]
    private DateTime? deadlineTo;

    partial void OnDeadlineToChanged(DateTime? value) => TasksView.Refresh();

    private bool FilterTasks(object obj)
    {
        if (obj is not TaskItem task)
            return false;

        if (StatusFilter.HasValue && task.Status != StatusFilter.Value)
            return false;

        if (CreatedFrom.HasValue && task.CreatedAt < CreatedFrom.Value)
            return false;

        if (CreatedTo.HasValue && task.CreatedAt > CreatedTo.Value)
            return false;

        if (DeadlineFrom.HasValue)
        {
            if (!task.Deadline.HasValue || task.Deadline.Value < DeadlineFrom.Value)
                return false;
        }

        if (DeadlineTo.HasValue)
        {
            if (!task.Deadline.HasValue || task.Deadline.Value > DeadlineTo.Value)
                return false;
        }

        return true;
    }


    [RelayCommand]
    private async Task Load()
    {
        await LoadAllFromDb();
    }

    [RelayCommand]
    private async Task SyncSingle(TaskItem task)
    {
        if (task is null)
            return;

        await UpdateFromDb(task.Id);

        await syncService.PullSingleAsync(task.Id);

        await UpdateFromDb(task.Id);
    }

    [RelayCommand]
    private async Task ToggleTaskStatus(TaskItem task)
    {
        if (task is null)
            return;

        task.Status = task.Status switch
        {
            Domain.TaskStatus.InProgress => Domain.TaskStatus.Completed,
            Domain.TaskStatus.Completed => Domain.TaskStatus.InProgress,
            _ => task.Status
        };

        TasksView.Refresh();

        var entity = await db.Tasks.FirstAsync(x => x.Id == task.Id);
        entity.Status = task.Status;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.SyncState = Domain.SyncState.NotSynced;

        await db.SaveChangesAsync();

        await SyncSingle(task);
    }

    [RelayCommand]
    private async Task DeleteTask(TaskItem task)
    {
        if (task is null)
            return;

        var entity = await db.Tasks.FindAsync(task.Id);
        if (entity == null)
            return;

        entity.IsDeleted = true;
        await db.SaveChangesAsync();

        await syncService.PullSingleAsync(entity.Id);

        Tasks.Remove(task);
        TasksView.Refresh();
    }

    [RelayCommand]
    private async Task EditTask(TaskItem task)
    {
        if (task is null)
            return;

        var entity = await db.Tasks.FirstAsync(t => t.Id == task.Id);

        var updatedTask = await dialogService
                .ShowDialogAsync<Domain.Task, UpdateTaskDialogViewModel>(
                    new UpdateTaskDialogViewModel(entity)
                );

        if (updatedTask is null) return;

        entity.Deadline = updatedTask.Deadline;
        entity.Title = updatedTask.Title;
        entity.Description = updatedTask.Description;
        entity.Status = updatedTask.Status;
        entity.UpdatedAt = DateTime.UtcNow;
        entity.SyncState = Domain.SyncState.NotSynced;

        await db.SaveChangesAsync();

        task.Title = entity.Title;
        task.Description = entity.Description;
        task.Status = entity.Status;
        task.UpdatedAt = DateTime.UtcNow;
        task.Deadline = updatedTask.Deadline;

        TasksView.Refresh();

        await SyncSingle(task);
    }

    private async Task LoadAllFromDb()
    {
        Tasks.Clear();

        var items = await db.Tasks
            .AsNoTracking()
            .Where(t => !t.IsDeleted)
            .Select(t => new TaskItem
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                Deadline = t.Deadline,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                SyncState = t.SyncState,
                LastSyncedAt = t.LastSyncedAt
            })
            .ToListAsync();

        foreach (var item in items)
            Tasks.Add(item);

        TasksView.Refresh();
    }

    private async Task UpdateFromDb(Guid taskId)
    {
        var entity = await db.Tasks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == taskId);

        if (entity is null)
            return;

        var vm = Tasks.FirstOrDefault(x => x.Id == taskId);

        if (vm is null)
        {
            Tasks.Add(Map(entity));
        }
        else
        {
            vm.Title = entity.Title;
            vm.Description = entity.Description;
            vm.Status = entity.Status;
            vm.Deadline = entity.Deadline;
            vm.UpdatedAt = entity.UpdatedAt;
            vm.SyncState = entity.SyncState;
            vm.LastSyncedAt = entity.LastSyncedAt;
        }

        TasksView.Refresh();
    }

    private static TaskItem Map(Domain.Task t) =>
        new()
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status,
            Deadline = t.Deadline,
            CreatedAt = t.CreatedAt,
            UpdatedAt = t.UpdatedAt,
            SyncState = t.SyncState,
            LastSyncedAt = t.LastSyncedAt
        };

    public bool IsTaskUrgent(TaskItem task)
    {
        if (!task.Deadline.HasValue)
            return false;

        return (task.Deadline.Value - DateTime.UtcNow).TotalHours <= UrgentHoursThreshold
               && task.Status == Domain.TaskStatus.InProgress;
    }
    public void ApplyFilters(TaskFilterOptions options)
    {
        StatusFilter = options.Status;
        CreatedFrom = options.CreatedFrom;
        CreatedTo = options.CreatedTo;
        DeadlineFrom = options.DeadlineFrom;
        DeadlineTo = options.DeadlineTo;
    }

    public void ResetFilters()
    {
        ApplyFilters(TaskFilterOptions.Empty);
    }
}
