using TaskManagement.Domain.Common;
using TaskManagement.Domain.Tasks;
using Xunit;

namespace TaskManagement.Domain.Tests;

public class TaskItemTests
{
    private static readonly DateTimeOffset Now = new(2026, 1, 15, 9, 0, 0, TimeSpan.Zero);

    private static TaskItem CreateTask(string title = "Write tests") =>
        TaskItem.Create(Guid.NewGuid(), title, null, null, TaskPriority.Medium, null, Now);

    [Fact]
    public void Create_starts_in_todo_and_not_completed()
    {
        var task = CreateTask();

        Assert.Equal(TaskItemStatus.Todo, task.Status);
        Assert.Equal(Now, task.CreatedAt);
        Assert.Null(task.CompletedAt);
    }

    [Fact]
    public void Create_trims_text_and_turns_blank_optional_text_into_null()
    {
        var task = TaskItem.Create(Guid.NewGuid(), "  Title  ", "   ", " Rahim ", TaskPriority.Low, null, Now);

        Assert.Equal("Title", task.Title);
        Assert.Null(task.Description);
        Assert.Equal("Rahim", task.Assignee);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_rejects_a_blank_title(string title) =>
        Assert.Throws<DomainException>(() => CreateTask(title));

    [Fact]
    public void Create_rejects_a_title_that_is_too_long() =>
        Assert.Throws<DomainException>(() => CreateTask(new string('a', TaskItem.TitleMaxLength + 1)));

    [Fact]
    public void Create_rejects_a_missing_project() =>
        Assert.Throws<DomainException>(() =>
            TaskItem.Create(Guid.Empty, "Title", null, null, TaskPriority.Low, null, Now));

    [Fact]
    public void Create_rejects_an_unknown_priority() =>
        Assert.Throws<DomainException>(() =>
            TaskItem.Create(Guid.NewGuid(), "Title", null, null, (TaskPriority)99, null, Now));

    [Fact]
    public void Moving_to_done_records_the_completion_time()
    {
        var task = CreateTask();

        task.ChangeStatus(TaskItemStatus.Done, Now.AddHours(1));

        Assert.Equal(Now.AddHours(1), task.CompletedAt);
    }

    [Fact]
    public void Setting_done_again_keeps_the_first_completion_time()
    {
        var task = CreateTask();
        task.ChangeStatus(TaskItemStatus.Done, Now.AddHours(1));

        task.ChangeStatus(TaskItemStatus.Done, Now.AddHours(5));

        Assert.Equal(Now.AddHours(1), task.CompletedAt);
    }

    [Fact]
    public void Reopening_clears_the_completion_time()
    {
        var task = CreateTask();
        task.ChangeStatus(TaskItemStatus.Done, Now);

        task.ChangeStatus(TaskItemStatus.InProgress, Now.AddHours(1));

        Assert.Null(task.CompletedAt);
    }

    [Theory]
    [InlineData(-1, TaskItemStatus.Todo, true)]
    [InlineData(0, TaskItemStatus.Todo, false)]
    [InlineData(1, TaskItemStatus.Todo, false)]
    [InlineData(-1, TaskItemStatus.Done, false)]
    public void Overdue_means_open_and_past_the_due_date(int dueInDays, TaskItemStatus status, bool expected)
    {
        var today = new DateOnly(2026, 1, 15);
        var task = TaskItem.Create(
            Guid.NewGuid(), "Title", null, null, TaskPriority.Low, today.AddDays(dueInDays), Now);
        task.ChangeStatus(status, Now);

        Assert.Equal(expected, task.IsOverdue(today));
    }

    [Fact]
    public void A_task_without_a_due_date_is_never_overdue() =>
        Assert.False(CreateTask().IsOverdue(DateOnly.MaxValue));
}
