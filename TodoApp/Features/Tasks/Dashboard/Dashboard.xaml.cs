using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TodoApp.Features.Tasks.Dashboard;

/// <summary>
/// Логика взаимодействия для Dashboard.xaml
/// </summary>
public partial class Dashboard : UserControl
{
    public Dashboard()
    {
        InitializeComponent();
    }

    private void UserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        Console.Write("Aboba");
        //((DashboardViewModel)this.DataContext).LoadCommand.Execute(null);
    }
}
