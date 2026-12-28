using TaskManagement.Domain.Common;

namespace TaskManagement.Domain.Projects;

public sealed class Project : Entity
{
    public const int NameMaxLength = 100;
    public const int DescriptionMaxLength = 500;

    // For EF Core.
    private Project() { }

    private Project(string name, string? description, DateTimeOffset createdAt)
    {
        SetDetails(name, description);
        CreatedAt = createdAt;
    }

    public string Name { get; private set; } = default!;
    public string? Description { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public static Project Create(string name, string? description, DateTimeOffset now) =>
        new(name, description, now);

    public void UpdateDetails(string name, string? description) => SetDetails(name, description);

    private void SetDetails(string name, string? description)
    {
        Name = Guard.Required(name, NameMaxLength, "Project name");
        Description = Guard.Optional(description, DescriptionMaxLength, "Project description");
    }
}
