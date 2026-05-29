using TaskApi.DTOs;
using TaskApi.Models;
using TaskApi.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(); 

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

var tasks = new List<TaskItem>();

app.MapGet("/api/tasks", async (AppDbContext db) =>
{
    var tasks = await db.Tasks.ToListAsync();
    return tasks.Select(t => new TaskResponseDto
    {
        Id = t.Id, Title = t.Title, Description = t.Description, IsCompleted = t.IsCompleted, CreatedAt = t.CreatedAt
    });
});

app.MapPost("/api/tasks", async (CreateTaskDto dto, AppDbContext db) =>
{
    var task = new TaskItem { Title = dto.Title, Description = dto.Description };
    db.Tasks.Add(task);
    await db.SaveChangesAsync();
    
    return Results.Created($"/api/tasks/{task.Id}", new TaskResponseDto
    {
        Id = task.Id, Title = task.Title, Description = task.Description, IsCompleted = task.IsCompleted, CreatedAt = task.CreatedAt
    });
});

app.Run();