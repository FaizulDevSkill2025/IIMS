using TaskManagement.Domain.Projects;

namespace TaskManagement.Application.Projects;

public sealed record SaveProjectRequest(string Name, string? Description);

public sealed record ProjectResponse(Guid Id, string Name, string? Description, DateTimeOffset CreatedAt);

internal static class ProjectMappings
{
    public static ProjectResponse ToResponse(this Project project) =>
        new(project.Id, project.Name, project.Description, project.CreatedAt);
}
