using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using TodoApp.Core.Abstractions;
using TodoApp.Core.AnimationHelpers;

namespace TodoApp.Features.Menu;

/// <summary>
/// Логика взаимодействия для MenuView.xaml
/// </summary>
public partial class MenuView : UserControl
{
    public static readonly DependencyProperty MainContentProperty =
DependencyProperty.Register(
nameof(MainContent),
typeof(BasePageViewModel),
typeof(MenuView),
new PropertyMetadata(null));

    public BasePageViewModel MainContent
    {
        get => (BasePageViewModel)GetValue(MainContentProperty);
        set => SetValue(MainContentProperty, value);
    }

    private bool isExpanded = true;

    private void BtnToggle_Click(object sender, RoutedEventArgs e)
    {
        isExpanded = !isExpanded;
        AnimateSidebar(isExpanded);
    }

    private void AnimateSidebar(bool expand)
    {
        double logoFrom = expand ? 0 : 120;
        double logoTo = expand ? 120 : 0;

        var animation = new GridLengthAnimation
        {
            From = new GridLength(expand ? 60 : 200),
            To = new GridLength(expand ? 200 : 60),
            Duration = TimeSpan.FromMilliseconds(300),
            EasingFunction = new QuadraticEase()
        };

        SidebarColumn.BeginAnimation(ColumnDefinition.WidthProperty, animation);

        var logoAnim = new DoubleAnimation
        {
            From = logoFrom,
            To = logoTo,
            Duration = new Duration(TimeSpan.FromMilliseconds(300)),
            EasingFunction = new QuadraticEase()
        };

        LogoImg.BeginAnimation(WidthProperty, logoAnim);

        BtnToggle.Content = expand ? "«" : "»";
    }

    public MenuView()
    {
        InitializeComponent();
    }
}
