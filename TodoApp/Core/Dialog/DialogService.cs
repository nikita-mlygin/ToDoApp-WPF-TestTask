using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using TodoApp.Core.Abstractions;

namespace TodoApp.Core.Dialog;

public sealed partial class DialogService() : ObservableObject
{
    [ObservableProperty]
    private DialogViewModel? currentDialog;

    [ObservableProperty]
    private bool isDialogOpen;

    public Task<TRes> ShowDialogAsync<TRes, TDialog>(TDialog dialogVm)
        where TDialog : DialogViewModel, IDialogRequestClose<TRes>
    {
        var tcs = new TaskCompletionSource<TRes>();

        CurrentDialog = dialogVm;
        IsDialogOpen = true;

        void CloseHandler(object? sender, DialogCloseRequestedEventArgs<TRes> e)
        {
            IsDialogOpen = false;
            CurrentDialog = null;

            dialogVm.CloseRequested -= CloseHandler;
            tcs.SetResult(e.Result);
        }

        dialogVm.CloseRequested += CloseHandler;

        return tcs.Task;
    }

    public Task ShowDialogAsync<TDialog>(TDialog dialogVm)
            where TDialog : DialogViewModel, IDialogRequestClose
    {
        var tcs = new TaskCompletionSource();

        CurrentDialog = dialogVm;
        IsDialogOpen = true;

        void CloseHandler(object? sender, EventArgs e)
        {
            IsDialogOpen = false;
            CurrentDialog = null;
            dialogVm.CloseRequested -= CloseHandler;
            tcs.SetResult();
        }

        dialogVm.CloseRequested += CloseHandler;

        return tcs.Task;
    }
}
