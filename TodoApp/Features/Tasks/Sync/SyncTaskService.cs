using Microsoft.EntityFrameworkCore;
using Refit;
using TodoApp.Domain;
using TodoApp.Infrastructure;
using TodoApp.Infrastructure.Tasks;
using Task = System.Threading.Tasks.Task;

namespace TodoApp.Features.Tasks.Sync;

public sealed class TasksSyncService(
    TodoAppDbContext db,
    IExternalTasksApi api) : ITaskSyncService
{
    public async Task SyncAsync(CancellationToken ct = default)
    {
        await PushLocalChanges(ct);
        await PullRemoteChanges(ct);
    }

    public async Task PullSingleAsync(Guid localTaskId, CancellationToken ct = default)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(x => x.Id == localTaskId, ct);
        if (task is null) return;

        task.SyncState = SyncState.Syncing;

        try
        {
            await SyncSingleAsync(task, ct);
            MarkSynced(task);
        }
        catch(Exception _)
        {
            task.SyncState = SyncState.Failed;
        }

        await db.SaveChangesAsync(ct);
    }

    private async Task PushLocalChanges(CancellationToken ct)
    {
        var locals = await db.Tasks
            .Where(x => x.SyncState != SyncState.Synced)
            .ToListAsync(ct);

        foreach (var task in locals)
        {
            task.SyncState = SyncState.Syncing;

            try
            {
                await SyncSingleAsync(task, ct);
                MarkSynced(task);
            }
            catch
            {
                task.SyncState = SyncState.Failed;
            }
        }

        await db.SaveChangesAsync(ct);
    }

    private async Task SyncSingleAsync(Domain.Task task, CancellationToken ct)
    {
        if (task.ExternalId is null && !task.IsDeleted)
        {
            await CreateRemoteAsync(task, ct);
            return;
        }

        if (task.ExternalId is null)
        {
            db.Tasks.Remove(task);
            await db.SaveChangesAsync();
            return;
        }

        try
        {
            if (task.IsDeleted)
            {
                await DeleteRemoteAsync(task, ct);
                await db.SaveChangesAsync();
                return;
            }

            var remote = await api.GetBydIdAsync(task.ExternalId.Value);

            if (remote.UpdatedAt > task.UpdatedAt)
            {
                ApplyRemote(task, remote);
                return;
            }

            await UpdateRemoteAsync(task, ct);
        } catch (ApiException ex)
        {
            if (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                task.ExternalId = null;
                task.SyncState = SyncState.NotSynced;
                task.LastSyncedAt = null;

                await SyncSingleAsync(task, ct);
                return;
            }

            throw;
        } catch
        {
            throw;
        }
    }

    private async Task PullRemoteChanges(CancellationToken ct)
    {
        var remote = await api.GetAllAsync();
        var locals = await db.Tasks.ToListAsync(ct);

        foreach (var r in remote)
        {
            var local = locals.FirstOrDefault(x => x.ExternalId == r.Id);

            if (local is null)
            {
                db.Tasks.Add(new Domain.Task
                {
                    ExternalId = r.Id,
                    Title = r.Title,
                    Description = r.Description,
                    Status = r.Status,
                    Deadline = r.Deadline,
                    CreatedAt = r.CreatedAt,
                    UpdatedAt = r.UpdatedAt,
                    SyncState = SyncState.Synced,
                    LastSyncedAt = DateTime.UtcNow
                });
            }
            else if (r.UpdatedAt > local.UpdatedAt && local.SyncState != SyncState.Syncing)
            {
                ApplyRemote(local, r);
                MarkSynced(local);
            }
        }

        await db.SaveChangesAsync(ct);
    }

    private async Task CreateRemoteAsync(Domain.Task task, CancellationToken ct)
    {
        var created = await api.CreateAsync(MapToCreateDto(task));
        task.ExternalId = created.Id;
        task.UpdatedAt = created.UpdatedAt;
    }

    private async Task UpdateRemoteAsync(Domain.Task task, CancellationToken ct)
    {
        await api.UpdateAsync(task.ExternalId!.Value, MapToUpdateDto(task));
    }

    private async Task DeleteRemoteAsync(Domain.Task task, CancellationToken ct)
    {
        await api.DeleteAsync(task.ExternalId!.Value);
        db.Tasks.Remove(task);
    }

    private static void ApplyRemote(Domain.Task local, ExternalTaskDto remote)
    {
        local.Title = remote.Title;
        local.Description = remote.Description;
        local.Status = remote.Status;
        local.Deadline = remote.Deadline;
        local.UpdatedAt = remote.UpdatedAt;
    }

    private static void MarkSynced(Domain.Task task)
    {
        task.SyncState = SyncState.Synced;
        task.LastSyncedAt = DateTime.UtcNow;
    }

    private static ExternalTaskDto MapToCreateDto(Domain.Task task) => new()
    {
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        Deadline = task.Deadline,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt,
        IsDeleted = task.IsDeleted
    };

    private static ExternalTaskDto MapToUpdateDto(Domain.Task task) => new()
    {
        Id = task.ExternalId!.Value,
        Title = task.Title,
        Description = task.Description,
        Status = task.Status,
        Deadline = task.Deadline,
        CreatedAt = task.CreatedAt,
        UpdatedAt = task.UpdatedAt,
        IsDeleted = task.IsDeleted
    };
}
