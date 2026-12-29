using Kyrsach.Models;
using Kyrsach.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddSingleton<IRepository<TaskItem>>(services =>
{
    var environment = services.GetRequiredService<IWebHostEnvironment>();
    var filePath = Path.Combine(environment.ContentRootPath, "data", "tasks.json");

    return new JsonFileRepository<TaskItem>(filePath);
});

var app = builder.Build();

app.UseStaticFiles();
app.MapRazorPages();

app.Run();
