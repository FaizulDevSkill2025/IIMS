using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application.Projects;
using TaskManagement.Application.Tasks;
using TaskManagement.Web.Models;

namespace TaskManagement.Web.Controllers;

public sealed class ProjectsController(
    IProjectService projects, ITaskService tasks, IValidator<SaveProjectRequest> validator) : Controller
{
    [HttpGet]
    public IActionResult Create() => View("Form", new ProjectFormViewModel());

    [HttpPost]
    public async Task<IActionResult> Create(ProjectFormViewModel form, CancellationToken cancellationToken)
    {
        var request = form.ToRequest();
        if (!await ModelState.ValidateAsync(validator, request, cancellationToken))
        {
            return View("Form", form);
        }

        var project = await projects.CreateAsync(request, cancellationToken);
        return RedirectToBoard(project.Id);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken) =>
        await projects.GetByIdAsync(id, cancellationToken) is { } project
            ? View("Form", ProjectFormViewModel.From(project))
            : NotFound();

    [HttpPost]
    public async Task<IActionResult> Edit(Guid id, ProjectFormViewModel form, CancellationToken cancellationToken)
    {
        form.Id = id;
        var request = form.ToRequest();
        if (!await ModelState.ValidateAsync(validator, request, cancellationToken))
        {
            return View("Form", form);
        }

        return await projects.UpdateAsync(id, request, cancellationToken) ? RedirectToBoard(id) : NotFound();
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        if (await projects.GetByIdAsync(id, cancellationToken) is not { } project)
        {
            return NotFound();
        }

        var counts = (await tasks.GetCountsAsync(cancellationToken)).FirstOrDefault(c => c.ProjectId == id);
        var total = counts is null ? 0 : counts.Open + counts.Done;
        var consequence = total switch
        {
            0 => "This project has no tasks. You cannot undo this.",
            1 => "This also deletes its 1 task. You cannot undo this.",
            _ => $"This also deletes its {total} tasks. You cannot undo this."
        };
        return View(new DeleteViewModel(id, id, project.Name, consequence, "Delete project"));
    }

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(Guid id, CancellationToken cancellationToken) =>
        await projects.DeleteAsync(id, cancellationToken) ? RedirectToBoard(null) : NotFound();

    private RedirectToActionResult RedirectToBoard(Guid? projectId) =>
        RedirectToAction("Index", "Tasks", new { projectId });
}
