namespace TaskManagement.Web.Models;

public sealed record ProjectSidebarViewModel(IReadOnlyList<ProjectLink> Links, Guid? SelectedId);

/// <summary>A sidebar entry. The "All tasks" entry has no id.</summary>
public sealed record ProjectLink(Guid? Id, string Name, int OpenTasks);
