using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mapster;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using TodoApp.Core.Abstractions;
using TodoApp.Core.Dialog;
using TodoApp.Features.Tasks.Add;
using TodoApp.Features.Tasks.Filters;
using TodoApp.Features.Tasks.ListView;
using TodoApp.Features.Tasks.Print;
using TodoApp.Features.Tasks.Sync;
using TodoApp.Infrastructure;

namespace TodoApp.Features.Tasks.TasksPage;

public sealed partial class TasksPageViewModel : BasePageViewModel
{
    public TaskListViewModel TaskList { get; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(
        nameof(LoadTasksCommand),
        nameof(AddTaskCommand),
        nameof(DeleteTaskCommand),
        nameof(PrintTasksCommand),
        nameof(ChangeFilersCommand),
        nameof(ChangeSortCommand)
    )]
    private bool isBusy = false;
    private readonly TodoAppDbContext db;
    private readonly ITaskSyncService syncService;
    private readonly IPrintService printService;
    private readonly DialogService dialogService;

    public TasksPageViewModel(
        TodoAppDbContext db,
        DialogService dialogService,
        ITaskSyncService syncService,
        IPrintService printService)
    {
        this.db = db;
        this.dialogService = dialogService;
        this.syncService = syncService;
        this.printService = printService;

        TaskList = new(db, syncService, dialogService);

        _ = LoadTasksAsync();
    }

    [ObservableProperty]
    private bool isFilterApplied;

    [ObservableProperty]
    private TaskSortOption currentSort = TaskSortOption.CreatedDesc;

    [RelayCommand]
    private async Task LoadTasksAsync()
    {
        IsBusy = true;

        try
        {
            await syncService.SyncAsync();

            var tasks = await
                db.Tasks
                    .AsNoTracking()
                    .Where(t => !t.IsDeleted)
                    .OrderByDescending(t => t.CreatedAt)
                    .Select(t => new TaskItem
                    {
                        Id = t.Id,
                        Title = t.Title,
                        Description = t.Description,
                        Status = t.Status,
                        CreatedAt = t.CreatedAt,
                        Deadline = t.Deadline,
                        LastSyncedAt = t.LastSyncedAt,
                        SyncState = t.SyncState,
                        UpdatedAt = t.UpdatedAt
                    })
                    .ToListAsync();

            TaskList.Tasks.Clear();
            foreach (var task in tasks)
                TaskList.Tasks.Add(task);

            TaskList.TasksView.Refresh();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private async Task AddTaskAsync()
    {
        IsBusy = true;
        try
        {
            var newTask = await dialogService
                .ShowDialogAsync<Domain.Task, AddTaskDialogViewModel>(
                    new AddTaskDialogViewModel(db)
                );

            if (newTask is null) return;

            TaskList.Tasks.Add(newTask.Adapt<TaskItem>());
            TaskList.TasksView.Refresh();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private async Task ChangeFilers()
    {
        IsBusy = true;
        try
        {
            var filters = await dialogService
                .ShowDialogAsync<TaskFilterOptions, TaskFiltersViewModel>(
                    new TaskFiltersViewModel()
                );

            if (filters is null) return;

            TaskList.ApplyFilters(filters);
            IsFilterApplied = filters.IsNotEmpty();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private void ResetFilters()
    {
        TaskList.ResetFilters();
        IsFilterApplied = false;
    }

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private async Task DeleteTaskAsync(TaskItem taskItem)
    {
        IsBusy = true;
        try
        {
            var entity = await db.Tasks.FindAsync(taskItem.Id);
            if (entity == null) return;

            db.Tasks.Remove(entity);
            await db.SaveChangesAsync();

            TaskList.Tasks.Remove(taskItem);
            TaskList.TasksView.Refresh();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private void PrintTasks()
    {
        var filteredTasks = TaskList.TasksView.Cast<TaskItem>().ToList();
        if (!filteredTasks.Any())
            return;

        printService.PrintTasks(filteredTasks);
    }

    [RelayCommand(CanExecute = nameof(CanExecuteActions))]
    private void ChangeSort(string sort)
    {
        if (!Enum.TryParse<TaskSortOption>(sort, out var option))
            return;

        CurrentSort = option;
        TaskList.ApplySort(option);
    }

    private bool CanExecuteActions() => !IsBusy;
}
