# IIMS

Task management web app built with ASP.NET Core 8 MVC and Clean Architecture. Tasks are grouped into projects and move across a board: To do, In progress, In review, Done.

## Run it

You need the .NET 8 SDK and SQL Server Express (instance name `SQLEXPRESS`).

```
dotnet run --project src/TaskManagement.Web
```

- App: http://localhost:5080

In Development, the app creates the `TaskManagementDb` database on first start and adds a sample project. To use another SQL Server, change the connection string in `src/TaskManagement.Web/appsettings.Development.json`.

Outside Development, the app does not touch the schema. Set `ConnectionStrings__TaskManagementDb` and apply migrations as a deployment step.

## Structure

Dependencies point inward: Web → Infrastructure → Application → Domain.

| Project | Contains |
| --- | --- |
| `src/TaskManagement.Domain` | `Project` and `TaskItem` entities with their business rules. No packages. |
| `src/TaskManagement.Application` | Services, request and response records, validators, `IApplicationDbContext` |
| `src/TaskManagement.Infrastructure` | EF Core `DbContext`, table configuration, migrations |
| `src/TaskManagement.Web` | MVC controllers, view models, Razor views, CSS and JavaScript in `wwwroot` |
| `tests/TaskManagement.Domain.Tests` | Unit tests for the business rules |

## Common commands

```
dotnet test
dotnet ef migrations add <Name> -p src/TaskManagement.Infrastructure -s src/TaskManagement.Web -o Persistence/Migrations
```
