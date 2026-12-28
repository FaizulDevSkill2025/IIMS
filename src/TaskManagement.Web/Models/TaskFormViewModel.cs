using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskManagement.Application.Tasks;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Web.Models;

public sealed class TaskFormViewModel
{
    /// <summary>Null when creating a new task.</summary>
    [BindNever]
    public Guid? Id { get; set; }

    [Display(Name = "Project")]
    public Guid ProjectId { get; set; }

    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Assignee { get; set; }
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    [Display(Name = "Due date")]
    public DateOnly? DueDate { get; set; }

    [BindNever]
    public IReadOnlyList<SelectListItem> Projects { get; set; } = [];

    public SaveTaskRequest ToRequest() =>
        new(ProjectId, Title ?? "", Description, Assignee, Priority, DueDate);

    public static TaskFormViewModel From(TaskResponse task) => new()
    {
        Id = task.Id,
        ProjectId = task.ProjectId,
        Title = task.Title,
        Description = task.Description,
        Assignee = task.Assignee,
        Priority = task.Priority,
        DueDate = task.DueDate
    };
}
