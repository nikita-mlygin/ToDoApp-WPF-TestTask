using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TodoApp.Core.Abstractions;
using TodoApp.Core.Dialog;
using TodoApp.Infrastructure;

namespace TodoApp.Features.Tasks.Update;

public sealed partial class UpdateTaskDialogViewModel(
    Domain.Task task)
        : DialogViewModel, IDialogRequestClose<Domain.Task>
{
    public event EventHandler<DialogCloseRequestedEventArgs<Domain.Task>> CloseRequested = null!;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string title = task.Title;

    [ObservableProperty]
    private string description = task.Description;


    [ObservableProperty]
    private DateTime? deadline = task.Deadline;

    partial void OnDeadlineChanged(DateTime? value)
    {
        if (value is null)
            return;

        deadline = value;
    }


    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task Save()
    {
        task.Title = Title;
        task.Description = Description;
        task.Deadline = Deadline;

        CloseRequested?.Invoke(this,
            new DialogCloseRequestedEventArgs<Domain.Task>(task));
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseRequested?.Invoke(this,
            new DialogCloseRequestedEventArgs<Domain.Task>(null!));
    }

    private bool CanSave()
        => !string.IsNullOrWhiteSpace(Title);
}
