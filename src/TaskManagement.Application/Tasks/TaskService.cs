using Microsoft.EntityFrameworkCore;
using TaskManagement.Application.Common;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tasks;

internal sealed class TaskService(IApplicationDbContext db, TimeProvider clock) : ITaskService
{
    private DateOnly Today => DateOnly.FromDateTime(clock.GetLocalNow().DateTime);

    public async Task<IReadOnlyList<TaskResponse>> GetAllAsync(TaskFilter filter, CancellationToken cancellationToken)
    {
        var today = Today;
        var query = db.Tasks.AsNoTracking();

        if (filter.ProjectId is { } projectId)
        {
            query = query.Where(t => t.ProjectId == projectId);
        }

        if (filter.Priority is { } priority)
        {
            query = query.Where(t => t.Priority == priority);
        }

        if (filter.OverdueOnly)
        {
            query = query.Where(t => t.Status != TaskItemStatus.Done && t.DueDate < today);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var search = filter.Search.Trim();
            query = query.Where(t =>
                t.Title.Contains(search) ||
                (t.Description != null && t.Description.Contains(search)) ||
                (t.Assignee != null && t.Assignee.Contains(search)));
        }

        // Priority is stored as text, so the database cannot sort it by importance.
        var tasks = await query.ToListAsync(cancellationToken);
        return tasks
            .OrderByDescending(t => t.Priority)
            .ThenBy(t => t.DueDate ?? DateOnly.MaxValue)
            .ThenBy(t => t.CreatedAt)
            .Select(t => t.ToResponse(today))
            .ToList();
    }

    public async Task<IReadOnlyList<ProjectTaskCounts>> GetCountsAsync(CancellationToken cancellationToken)
    {
        var today = Today;
        return await db.Tasks
            .GroupBy(t => t.ProjectId)
            .Select(g => new ProjectTaskCounts(
                g.Key,
                g.Count(t => t.Status != TaskItemStatus.Done),
                g.Count(t => t.Status != TaskItemStatus.Done && t.DueDate < today),
                g.Count(t => t.Status == TaskItemStatus.Done)))
            .ToListAsync(cancellationToken);
    }

    public async Task<TaskResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var task = await db.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        return task?.ToResponse(Today);
    }

    public async Task<TaskResponse> CreateAsync(SaveTaskRequest request, CancellationToken cancellationToken)
    {
        await EnsureProjectExistsAsync(request.ProjectId, cancellationToken);

        var task = TaskItem.Create(
            request.ProjectId, request.Title, request.Description, request.Assignee,
            request.Priority, request.DueDate, clock.GetUtcNow());
        db.Tasks.Add(task);
        await db.SaveChangesAsync(cancellationToken);
        return task.ToResponse(Today);
    }

    public async Task<bool> UpdateAsync(Guid id, SaveTaskRequest request, CancellationToken cancellationToken)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (task is null)
        {
            return false;
        }

        await EnsureProjectExistsAsync(request.ProjectId, cancellationToken);
        task.UpdateDetails(
            request.ProjectId, request.Title, request.Description, request.Assignee,
            request.Priority, request.DueDate);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> ChangeStatusAsync(Guid id, TaskItemStatus status, CancellationToken cancellationToken)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (task is null)
        {
            return false;
        }

        task.ChangeStatus(status, clock.GetUtcNow());
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
        if (task is null)
        {
            return false;
        }

        db.Tasks.Remove(task);
        await db.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task EnsureProjectExistsAsync(Guid projectId, CancellationToken cancellationToken)
    {
        if (!await db.Projects.AnyAsync(p => p.Id == projectId, cancellationToken))
        {
            throw new DomainException("The selected project does not exist.");
        }
    }
}
