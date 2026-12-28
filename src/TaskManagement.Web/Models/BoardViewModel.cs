using TaskManagement.Application.Projects;
using TaskManagement.Application.Tasks;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Web.Models;

public sealed record BoardViewModel(
    TaskFilter Filter,
    ProjectResponse? Project,
    IReadOnlyDictionary<Guid, string> ProjectNames,
    IReadOnlyList<TaskResponse> Tasks,
    int Open,
    int Overdue,
    int Done)
{
    public static readonly IReadOnlyList<(TaskItemStatus Status, string Label)> Columns =
    [
        (TaskItemStatus.Todo, "To do"),
        (TaskItemStatus.InProgress, "In progress"),
        (TaskItemStatus.InReview, "In review"),
        (TaskItemStatus.Done, "Done")
    ];
}
