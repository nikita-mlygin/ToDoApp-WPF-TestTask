using TodoApp.Domain;

namespace TodoApp.Features.Tasks.ListView;

public sealed class TaskItem
{
    public Guid Id { get; init; }
    public string Title { get; set; } = string.Empty;
    public Domain.TaskStatus Status { get; set; }
    public DateTime CreatedAt { get; init; }
    public DateTime? Deadline { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateTime UpdatedAt {get;set;}
    public SyncState SyncState {get;set;}
    public DateTime? LastSyncedAt { get; set; }
}
