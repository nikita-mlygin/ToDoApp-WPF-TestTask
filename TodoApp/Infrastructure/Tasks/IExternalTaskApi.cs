using Refit;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace TodoApp.Infrastructure.Tasks;

public sealed class ExternalTaskDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Domain.TaskStatus Status { get; set; }
    public DateTime? Deadline { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
}

public interface IExternalTasksApi
{
    [Get("/api/tasks")]
    Task<IReadOnlyList<ExternalTaskDto>> GetAllAsync();

    [Get("/api/tasks/{id}")]
    Task<ExternalTaskDto> GetBydIdAsync(Guid id);

    [Put("/api/tasks/{id}")]
    Task UpdateAsync(Guid id, ExternalTaskDto dto);

    [Post("/api/tasks")]
    Task<ExternalTaskDto> CreateAsync(ExternalTaskDto dto);

    [Delete("/api/tasks/{id}")]
    Task DeleteAsync(Guid id);
}
