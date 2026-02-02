using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using TodoApp.Core.Abstractions;
using TodoApp.Core.Dialog;

namespace TodoApp.Features.Tasks.Filters;




public sealed partial class TaskFiltersViewModel : DialogViewModel, IDialogRequestClose<TaskFilterOptions>
{
    public IReadOnlyList<Domain.TaskStatus> AvailableStatuses { get; } =
        Enum.GetValues<Domain.TaskStatus>();

    [ObservableProperty] private Domain.TaskStatus? status;

    [ObservableProperty] private DateTime? createdFrom;
    [ObservableProperty] private DateTime? createdTo;

    [ObservableProperty] private DateTime? deadlineFrom;
    [ObservableProperty] private DateTime? deadlineTo;

    public event EventHandler<DialogCloseRequestedEventArgs<TaskFilterOptions>> CloseRequested = null!;

    public TaskFilterOptions BuildResult() =>
        new()
        {
            Status = Status,
            CreatedFrom = CreatedFrom,
            CreatedTo = CreatedTo,
            DeadlineFrom = DeadlineFrom,
            DeadlineTo = DeadlineTo
        };

    [RelayCommand]
    private void Clear()
    {
        Status = null;
        CreatedFrom = null;
        CreatedTo = null;
        DeadlineFrom = null;
        DeadlineTo = null;
    }

    [RelayCommand]
    private void Save()
    {
        CloseRequested?.Invoke(this, new DialogCloseRequestedEventArgs<TaskFilterOptions>(BuildResult()));
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseRequested?.Invoke(this, new DialogCloseRequestedEventArgs<TaskFilterOptions>(null!));
    }
}
