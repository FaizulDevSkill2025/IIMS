using FluentValidation;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Application.Tasks;

internal sealed class SaveTaskRequestValidator : AbstractValidator<SaveTaskRequest>
{
    public SaveTaskRequestValidator()
    {
        RuleFor(x => x.ProjectId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(TaskItem.TitleMaxLength);
        RuleFor(x => x.Description).MaximumLength(TaskItem.DescriptionMaxLength);
        RuleFor(x => x.Assignee).MaximumLength(TaskItem.AssigneeMaxLength);
        RuleFor(x => x.Priority).IsInEnum();
    }
}
