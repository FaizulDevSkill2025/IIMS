using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tasks;

public sealed record SaveTaskRequest(
    Guid ProjectId,
    string Title,
    string? Description,
    string? Assignee,
    TaskPriority Priority,
    DateOnly? DueDate);

public sealed record TaskFilter(Guid? ProjectId, TaskPriority? Priority, string? Search, bool OverdueOnly);

public sealed record TaskResponse(
    Guid Id,
    Guid ProjectId,
    string Title,
    string? Description,
    string? Assignee,
    TaskPriority Priority,
    TaskItemStatus Status,
    DateOnly? DueDate,
    bool IsOverdue,
    DateTimeOffset CreatedAt,
    DateTimeOffset? CompletedAt);

public sealed record ProjectTaskCounts(Guid ProjectId, int Open, int Overdue, int Done);

internal static class TaskMappings
{
    public static TaskResponse ToResponse(this TaskItem task, DateOnly today) =>
        new(task.Id, task.ProjectId, task.Title, task.Description, task.Assignee, task.Priority,
            task.Status, task.DueDate, task.IsOverdue(today), task.CreatedAt, task.CompletedAt);
}
