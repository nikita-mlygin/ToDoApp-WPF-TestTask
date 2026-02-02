using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TodoApp.Features.Tasks.Filters
{
    /// <summary>
    /// Логика взаимодействия для TaskFilter.xaml
    /// </summary>
    public partial class TaskFilter : UserControl
    {
        public TaskFilter()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            this.Opacity = 0;

            var fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300));
            this.BeginAnimation(UserControl.OpacityProperty, fade);

            var scaleX = new DoubleAnimation(0.9, 1, TimeSpan.FromMilliseconds(300));
            var scaleY = new DoubleAnimation(0.9, 1, TimeSpan.FromMilliseconds(300));

            ((ScaleTransform)this.RenderTransform).BeginAnimation(ScaleTransform.ScaleXProperty, scaleX);
            ((ScaleTransform)this.RenderTransform).BeginAnimation(ScaleTransform.ScaleYProperty, scaleY);
        }
    }
}
