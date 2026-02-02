namespace TodoApp.Core.Dialog;

public class DialogCloseRequestedEventArgs<T> : EventArgs
{
    public T Result { get; }
    public DialogCloseRequestedEventArgs(T result) => Result = result;
}
