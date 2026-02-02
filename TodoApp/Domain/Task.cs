namespace TodoApp.Domain;

public sealed class Task
{
    public Guid Id { get; init; } = Guid.NewGuid();

    public Guid? ExternalId { get; set; } = null;

    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public TaskStatus Status { get; set; } = TaskStatus.InProgress;
    public DateTime? Deadline { get; set; }

    public DateTime CreatedAt { get; init; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; }

    public SyncState SyncState { get; set; } = SyncState.NotSynced;
    public DateTime? LastSyncedAt { get; set; }

    public bool IsDeleted { get; set; } = false;
}

public enum SyncState
{
    NotSynced,
    Syncing,
    Synced,
    Failed
}

public enum TaskStatus
{
    InProgress,
    Completed
}
