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
using System.Windows.Shapes;

namespace TodoApp.Features.Tasks.Update
{
    /// <summary>
    /// Логика взаимодействия для TaskUpdate.xaml
    /// </summary>
    public partial class TaskUpdate : UserControl
    {
        public TaskUpdate()
        {
            InitializeComponent();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            Opacity = 0;

            BeginAnimation(OpacityProperty,
                new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(300)));

            var scale = (ScaleTransform)RenderTransform;

            scale.BeginAnimation(ScaleTransform.ScaleXProperty,
                new DoubleAnimation(0.9, 1, TimeSpan.FromMilliseconds(300)));

            scale.BeginAnimation(ScaleTransform.ScaleYProperty,
                new DoubleAnimation(0.9, 1, TimeSpan.FromMilliseconds(300)));
        }

    }
}
