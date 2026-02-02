using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// in-memory store
var tasks = new List<ExternalTaskDto>
{
    new()
    {
        Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
        Title = "Тестовая задача",
        Description = "Пришла с API",
        Status = TaskStatus.InProgress,
        CreatedAt = DateTime.UtcNow.AddDays(-2),
        UpdatedAt = DateTime.UtcNow.AddHours(-1),
        Deadline = DateTime.UtcNow.AddDays(1)
    }
};

// get all
app.MapGet("/api/tasks", () => tasks);

// get by id
app.MapGet("/api/tasks/{id:guid}", (Guid id) =>
{
    var task = tasks.FirstOrDefault(x => x.Id == id);
    return task is null ? Results.NotFound() : Results.Ok(task);
});

// create
app.MapPost("/api/tasks", (ExternalTaskDto dto) =>
{
    dto.Id = Guid.NewGuid();
    dto.CreatedAt = DateTime.UtcNow;
    dto.UpdatedAt = dto.CreatedAt;
    tasks.Add(dto);
    return Results.Ok(dto);
});

// update
app.MapPut("/api/tasks/{id:guid}", (Guid id, ExternalTaskDto dto) =>
{
    var task = tasks.FirstOrDefault(x => x.Id == id);
    if (task is null) return Results.NotFound();

    task.Title = dto.Title;
    task.Description = dto.Description;
    task.Status = dto.Status;
    task.Deadline = dto.Deadline;
    task.UpdatedAt = DateTime.UtcNow;
    task.IsDeleted = dto.IsDeleted;

    return Results.NoContent();
});

// delete (soft)
app.MapDelete("/api/tasks/{id:guid}", (Guid id) =>
{
    var task = tasks.FirstOrDefault(x => x.Id == id);
    if (task is null) return Results.NotFound();

    tasks.Remove(task);
    return Results.NoContent();
});

app.UseHttpsRedirection();

app.Run();

public enum TaskStatus
{
    InProgress,
    Completed
}


public sealed class ExternalTaskDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public TaskStatus Status { get; set; }
    public DateTime? Deadline { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
}