using System;
using System.Collections.Generic;
using System.Text;

namespace TodoApp.Features.Tasks.Filters;

public sealed record TaskFilterOptions
{
    public Domain.TaskStatus? Status { get; init; }

    public DateTime? CreatedFrom { get; init; }
    public DateTime? CreatedTo { get; init; }

    public DateTime? DeadlineFrom { get; init; }
    public DateTime? DeadlineTo { get; init; }

    public bool IsNotEmpty()
    {
        return this != Empty;
    }

    public static TaskFilterOptions Empty { get; } = new()
    {
        DeadlineTo = null,
        DeadlineFrom = null,
        CreatedFrom = null,
        CreatedTo = null,
        Status = null
    };
}
