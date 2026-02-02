namespace TodoApp.Features.Tasks.Sync;

public interface ITaskSyncService
{
    Task SyncAsync(CancellationToken ct = default);
    Task PullSingleAsync(Guid localTaskId, CancellationToken ct = default);
}
