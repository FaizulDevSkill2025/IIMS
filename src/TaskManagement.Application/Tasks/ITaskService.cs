using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tasks;

public interface ITaskService
{
    Task<IReadOnlyList<TaskResponse>> GetAllAsync(TaskFilter filter, CancellationToken cancellationToken);

    /// <summary>Task counts per project. Projects without tasks are left out.</summary>
    Task<IReadOnlyList<ProjectTaskCounts>> GetCountsAsync(CancellationToken cancellationToken);

    Task<TaskResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<TaskResponse> CreateAsync(SaveTaskRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Guid id, SaveTaskRequest request, CancellationToken cancellationToken);
    Task<bool> ChangeStatusAsync(Guid id, TaskItemStatus status, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
