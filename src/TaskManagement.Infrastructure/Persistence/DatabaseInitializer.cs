using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Domain.Projects;
using TaskManagement.Domain.Tasks;

namespace TaskManagement.Infrastructure.Persistence;

public static class DatabaseInitializer
{
    /// <summary>
    /// Applies migrations and, on a brand new database only, adds sample data.
    /// For development: in production, run migrations as a deployment step.
    /// </summary>
    public static async Task InitializeDatabaseAsync(this IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        var isNewDatabase = !(await db.Database.GetAppliedMigrationsAsync()).Any();
        await db.Database.MigrateAsync();

        if (isNewDatabase)
        {
            Seed(db);
            await db.SaveChangesAsync();
        }
    }

    private static void Seed(ApplicationDbContext db)
    {
        var now = DateTimeOffset.UtcNow;
        var today = DateOnly.FromDateTime(DateTime.Today);

        var project = Project.Create("Sample project", "Example data. Delete it whenever you like.", now);
        db.Projects.Add(project);

        Add("Write the requirements", TaskPriority.High, today.AddDays(-2), TaskItemStatus.Done);
        Add("Design the database", TaskPriority.High, today.AddDays(1), TaskItemStatus.InProgress);
        Add("Review the API endpoints", TaskPriority.Medium, today.AddDays(3), TaskItemStatus.InReview);
        Add("Set up the deployment", TaskPriority.Low, null, TaskItemStatus.Todo);

        void Add(string title, TaskPriority priority, DateOnly? dueDate, TaskItemStatus status)
        {
            var task = TaskItem.Create(project.Id, title, null, null, priority, dueDate, now);
            task.ChangeStatus(status, now);
            db.Tasks.Add(task);
        }
    }
}
