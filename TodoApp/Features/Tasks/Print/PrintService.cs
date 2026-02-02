using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using TodoApp.Features.Tasks.ListView;

namespace TodoApp.Features.Tasks.Print;

public sealed class PrintService : IPrintService
{
    public void PrintTasks(IEnumerable<TaskItem> tasks)
    {
        var dlg = new PrintDialog();
        if (dlg.ShowDialog() != true) return;

        var doc = new FlowDocument
        {
            PagePadding = new Thickness(20),
            ColumnWidth = dlg.PrintableAreaWidth
        };

        // заголовок
        doc.Blocks.Add(new Paragraph(new Run("Список задач"))
        {
            FontSize = 18,
            FontWeight = FontWeights.Bold,
            TextAlignment = TextAlignment.Center
        });

        doc.Blocks.Add(new Paragraph(new Run($"Дата печати: {DateTime.UtcNow:G}"))
        {
            FontSize = 12,
            TextAlignment = TextAlignment.Right
        });

        // создаем таблицу
        var table = new Table();
        doc.Blocks.Add(table);

        // колонки: Title | Status | CreatedAt | Deadline
        var columns = new[] { "Задача", "Статус", "Создано", "Дедлайн" };
        foreach (var _ in columns)
            table.Columns.Add(new TableColumn { Width = new GridLength(200) });

        // шапка
        var headerRow = new TableRow();
        foreach (var c in columns)
            headerRow.Cells.Add(new TableCell(new Paragraph(new Run(c)))
            { FontWeight = FontWeights.Bold, TextAlignment = TextAlignment.Center });
        var headerGroup = new TableRowGroup();
        headerGroup.Rows.Add(headerRow);
        table.RowGroups.Add(headerGroup);

        // данные
        var bodyGroup = new TableRowGroup();
        foreach (var task in tasks)
        {
            var row = new TableRow();
            row.Cells.Add(new TableCell(new Paragraph(new Run(task.Title))));
            row.Cells.Add(new TableCell(new Paragraph(new Run(task.Status.ToString()))));
            row.Cells.Add(new TableCell(new Paragraph(new Run(task.CreatedAt.ToString("G")))));
            row.Cells.Add(new TableCell(new Paragraph(new Run(task.Deadline?.ToString("G") ?? "-"))));
            bodyGroup.Rows.Add(row);
        }
        table.RowGroups.Add(bodyGroup);

        // печать
        dlg.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, "Печать задач");
    }
}
