using System.Windows;
using System.Windows.Controls;

namespace TodoApp.Features.Tasks.ListView;

/// <summary>
/// Логика взаимодействия для UserControl1.xaml
/// </summary>
public sealed partial class UserControl1 : UserControl
{
    public UserControl1()
    {
        InitializeComponent();
    }

    private void OnSortButtonClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.ContextMenu != null)
        {
            // открываем контекстное меню сразу под кнопкой
            btn.ContextMenu.PlacementTarget = btn;
            btn.ContextMenu.Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom;
            btn.ContextMenu.IsOpen = true;
        }
    }
}
