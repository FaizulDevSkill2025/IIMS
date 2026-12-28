using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TaskManagement.Application.Projects;
using TaskManagement.Application.Tasks;
using TaskManagement.Domain.Common;
using TaskManagement.Domain.Tasks;
using TaskManagement.Web.Models;

namespace TaskManagement.Web.Controllers;

public sealed class TasksController(
    ITaskService tasks, IProjectService projects, IValidator<SaveTaskRequest> validator) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(TaskFilter filter, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        var allProjects = await projects.GetAllAsync(cancellationToken);
        var project = allProjects.FirstOrDefault(p => p.Id == filter.ProjectId);
        if (filter.ProjectId is not null && project is null)
        {
            return NotFound();
        }

        var counts = (await tasks.GetCountsAsync(cancellationToken))
            .Where(c => project is null || c.ProjectId == project.Id)
            .ToList();

        return View(new BoardViewModel(
            filter,
            project,
            allProjects.ToDictionary(p => p.Id, p => p.Name),
            await tasks.GetAllAsync(filter, cancellationToken),
            counts.Sum(c => c.Open),
            counts.Sum(c => c.Overdue),
            counts.Sum(c => c.Done)));
    }

    [HttpGet]
    public async Task<IActionResult> Create(Guid? projectId, CancellationToken cancellationToken)
    {
        var allProjects = await projects.GetAllAsync(cancellationToken);
        if (allProjects.Count == 0)
        {
            TempData["Message"] = "Add a project first. Every task belongs to a project.";
            return RedirectToAction("Create", "Projects");
        }

        return await FormAsync(new TaskFormViewModel { ProjectId = projectId ?? allProjects[0].Id }, cancellationToken);
    }

    [HttpPost]
    public Task<IActionResult> Create(TaskFormViewModel form, CancellationToken cancellationToken) =>
        SaveAsync(form, async request =>
        {
            await tasks.CreateAsync(request, cancellationToken);
            return true;
        }, cancellationToken);

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken) =>
        await tasks.GetByIdAsync(id, cancellationToken) is { } task
            ? await FormAsync(TaskFormViewModel.From(task), cancellationToken)
            : NotFound();

    [HttpPost]
    public Task<IActionResult> Edit(Guid id, TaskFormViewModel form, CancellationToken cancellationToken)
    {
        form.Id = id;
        return SaveAsync(form, request => tasks.UpdateAsync(id, request, cancellationToken), cancellationToken);
    }

    [HttpPost]
    public async Task<IActionResult> ChangeStatus(
        Guid id, TaskItemStatus status, string? returnUrl, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest();
        }

        if (!await tasks.ChangeStatusAsync(id, status, cancellationToken))
        {
            return NotFound();
        }

        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken) =>
        await tasks.GetByIdAsync(id, cancellationToken) is { } task
            ? View(new DeleteViewModel(task.Id, task.ProjectId, task.Title, "You cannot undo this.", "Delete task"))
            : NotFound();

    [HttpPost, ActionName(nameof(Delete))]
    public async Task<IActionResult> DeleteConfirmed(Guid id, Guid? projectId, CancellationToken cancellationToken) =>
        await tasks.DeleteAsync(id, cancellationToken)
            ? RedirectToAction(nameof(Index), new { projectId })
            : NotFound();

    private async Task<IActionResult> SaveAsync(
        TaskFormViewModel form, Func<SaveTaskRequest, Task<bool>> save, CancellationToken cancellationToken)
    {
        var request = form.ToRequest();
        if (await ModelState.ValidateAsync(validator, request, cancellationToken))
        {
            try
            {
                return await save(request)
                    ? RedirectToAction(nameof(Index), new { projectId = form.ProjectId })
                    : NotFound();
            }
            catch (DomainException exception)
            {
                ModelState.AddModelError("", exception.Message);
            }
        }

        return await FormAsync(form, cancellationToken);
    }

    private async Task<IActionResult> FormAsync(TaskFormViewModel form, CancellationToken cancellationToken)
    {
        var allProjects = await projects.GetAllAsync(cancellationToken);
        form.Projects = allProjects.Select(p => new SelectListItem(p.Name, p.Id.ToString())).ToList();
        return View("Form", form);
    }
}
