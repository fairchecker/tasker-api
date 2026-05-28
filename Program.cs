using TaskApi.DTOs;
using TaskApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(); 

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

var tasks = new List<TaskItem>();

app.MapGet("/api/tasks", () => 
    tasks.Select(t => new TaskResponseDto
    {
        Id = t.Id, 
        Title = t.Title, 
        Description = t.Description, 
        IsCompleted = t.IsCompleted, 
        CreatedAt = t.CreatedAt
    }));

app.MapPost("/api/tasks", (CreateTaskDto dto) =>
{
    var task = new TaskItem { Title = dto.Title, Description = dto.Description };
    tasks.Add(task);
    return Results.Created($"/api/tasks/{task.Id}", new TaskResponseDto
    {
        Id = task.Id, 
        Title = task.Title, 
        Description = task.Description, 
        IsCompleted = task.IsCompleted, 
        CreatedAt = task.CreatedAt
    });
});

app.Run();