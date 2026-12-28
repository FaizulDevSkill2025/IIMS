using Microsoft.AspNetCore.Mvc.ModelBinding;
using TaskManagement.Application.Projects;

namespace TaskManagement.Web.Models;

public sealed class ProjectFormViewModel
{
    /// <summary>Null when creating a new project.</summary>
    [BindNever]
    public Guid? Id { get; set; }

    public string? Name { get; set; }
    public string? Description { get; set; }

    public SaveProjectRequest ToRequest() => new(Name ?? "", Description);

    public static ProjectFormViewModel From(ProjectResponse project) => new()
    {
        Id = project.Id,
        Name = project.Name,
        Description = project.Description
    };
}
