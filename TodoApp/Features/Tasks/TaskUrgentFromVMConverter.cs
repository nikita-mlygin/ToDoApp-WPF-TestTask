using System.Globalization;
using System.Windows.Data;
using TodoApp.Features.Tasks.ListView;

namespace TodoApp.Features.Tasks;

public class TaskUrgentFromVMConverter : IMultiValueConverter
{
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
    {
        if (values.Length != 2) return false;
        if (values[0] is TaskItem task && values[1] is TaskListViewModel vm)
        {
            return vm.IsTaskUrgent(task);
        }
        return false;
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
