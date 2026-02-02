using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
using TodoApp.Core.Abstractions;
using TodoApp.Core.Dialog;
using TodoApp.Infrastructure;

namespace TodoApp.Features.Tasks.Add;

public sealed partial class AddTaskDialogViewModel(TodoAppDbContext ctx) : DialogViewModel, IDialogRequestClose<Domain.Task>
{
    public event EventHandler<DialogCloseRequestedEventArgs<Domain.Task>> CloseRequested = null!;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveCommand))]
    private string title = string.Empty;

    [ObservableProperty]
    private string description = string.Empty;

    [ObservableProperty]
    private DateTime? deadline = null;

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task Save()
    {
        var task = new Domain.Task
        {
            Title = Title,
            Description = Description,
            Status = Domain.TaskStatus.InProgress,
            CreatedAt = DateTime.UtcNow,
            Deadline = Deadline ?? DateTime.UtcNow.AddDays(1),
        };

        await ctx.Tasks.AddAsync(task);
        await ctx.SaveChangesAsync();

        CloseRequested?.Invoke(this, new DialogCloseRequestedEventArgs<Domain.Task>(task));
    }

    [RelayCommand]
    private void Cancel()
    {
        CloseRequested?.Invoke(this, new DialogCloseRequestedEventArgs<Domain.Task>(null!));
    }

    private bool CanSave() => !string.IsNullOrWhiteSpace(Title);
}
