using System.Windows.Input;

namespace TodoApp.Features.Menu;

public struct MenuItem(string icon, string title, ICommand command)
{
    public string Icon { get; } = icon;
    public string Title { get; } = title;
    public ICommand Command { get; } = command;
}
