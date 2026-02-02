namespace TodoApp.Core.Dialog;

public interface IDialogRequestClose<T>
{
    event EventHandler<DialogCloseRequestedEventArgs<T>> CloseRequested;
}

public interface IDialogRequestClose
{
    event EventHandler CloseRequested;
}
