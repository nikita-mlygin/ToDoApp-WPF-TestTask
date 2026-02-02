using System;
using System.Collections.Generic;
using System.Text;
using TodoApp.Features.Tasks.ListView;

namespace TodoApp.Features.Tasks.Print;


public interface IPrintService
{
    void PrintTasks(IEnumerable<TaskItem> tasks);
}
