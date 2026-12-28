using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Tasks;

public sealed class TaskItem : Entity
{
    public const int TitleMaxLength = 200;
    public const int DescriptionMaxLength = 2000;
    public const int AssigneeMaxLength = 100;

    // For EF Core.
    private TaskItem() { }

    public Guid ProjectId { get; private set; }
    public string Title { get; private set; } = default!;
    public string? Description { get; private set; }
    public string? Assignee { get; private set; }
    public TaskPriority Priority { get; private set; }
    public TaskItemStatus Status { get; private set; }
    public DateOnly? DueDate { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    /// <summary>Set only while the task is <see cref="TaskItemStatus.Done"/>.</summary>
    public DateTimeOffset? CompletedAt { get; private set; }

    public static TaskItem Create(
        Guid projectId,
        string title,
        string? description,
        string? assignee,
        TaskPriority priority,
        DateOnly? dueDate,
        DateTimeOffset now)
    {
        var task = new TaskItem { Status = TaskItemStatus.Todo, CreatedAt = now };
        task.UpdateDetails(projectId, title, description, assignee, priority, dueDate);
        return task;
    }

    public void UpdateDetails(
        Guid projectId,
        string title,
        string? description,
        string? assignee,
        TaskPriority priority,
        DateOnly? dueDate)
    {
        if (projectId == Guid.Empty)
        {
            throw new DomainException("A task must belong to a project.");
        }

        ProjectId = projectId;
        Title = Guard.Required(title, TitleMaxLength, "Task title");
        Description = Guard.Optional(description, DescriptionMaxLength, "Task description");
        Assignee = Guard.Optional(assignee, AssigneeMaxLength, "Assignee");
        Priority = Guard.Defined(priority, "Priority");
        DueDate = dueDate;
    }

    public bool IsOverdue(DateOnly today) => Status != TaskItemStatus.Done && DueDate < today;

    public void ChangeStatus(TaskItemStatus status, DateTimeOffset now)
    {
        Guard.Defined(status, "Status");
        if (status == Status)
        {
            return;
        }

        Status = status;
        CompletedAt = status == TaskItemStatus.Done ? now : null;
    }
}
