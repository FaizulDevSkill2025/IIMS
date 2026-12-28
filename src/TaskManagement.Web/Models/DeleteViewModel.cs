namespace TaskManagement.Web.Models;

public sealed record DeleteViewModel(Guid Id, Guid ProjectId, string Name, string Consequence, string ButtonText);
