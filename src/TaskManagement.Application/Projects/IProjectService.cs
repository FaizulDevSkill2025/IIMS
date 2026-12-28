namespace TaskManagement.Application.Projects;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ProjectResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<ProjectResponse> CreateAsync(SaveProjectRequest request, CancellationToken cancellationToken);
    Task<bool> UpdateAsync(Guid id, SaveProjectRequest request, CancellationToken cancellationToken);

    /// <summary>Deletes the project together with all of its tasks.</summary>
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken);
}
