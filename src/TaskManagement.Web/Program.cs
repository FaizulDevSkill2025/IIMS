using Microsoft.AspNetCore.Mvc;
using TaskManagement.Application;
using TaskManagement.Infrastructure;
using TaskManagement.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("TaskManagementDb")
    ?? throw new InvalidOperationException("Connection string 'TaskManagementDb' is missing.");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);

// Every POST must carry the anti-forgery token that Razor adds to forms.
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    await app.Services.InitializeDatabaseAsync();
}
else
{
    app.UseExceptionHandler("/error/500");
}

app.UseStatusCodePagesWithReExecute("/error/{0}");
app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute("default", "{controller=Tasks}/{action=Index}/{id?}");

app.Run();
