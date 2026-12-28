using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Projects;
using TaskManagement.Application.Tasks;
using TaskManagement.Web.Models;

namespace TaskManagement.Web.ViewComponents;

public sealed class ProjectSidebarViewComponent(IProjectService projects, ITaskService tasks) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync(Guid? selectedId)
    {
        var cancellationToken = HttpContext.RequestAborted;
        var allProjects = await projects.GetAllAsync(cancellationToken);
        var open = (await tasks.GetCountsAsync(cancellationToken)).ToDictionary(c => c.ProjectId, c => c.Open);

        var links = allProjects
            .Select(p => new ProjectLink(p.Id, p.Name, open.GetValueOrDefault(p.Id)))
            .Prepend(new ProjectLink(null, "All tasks", open.Values.Sum()))
            .ToList();
        return View(new ProjectSidebarViewModel(links, selectedId));
    }
}
