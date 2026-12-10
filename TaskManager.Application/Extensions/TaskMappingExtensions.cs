using TaskManager.Application.DTOs.Tasks;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.Extensions;

public static class TaskMappingExtensions
{
    public static TaskDto ToDto(this TaskItem task)
    {
        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Period = task.Period,
            Status = task.Status,
            DueDate = task.DueDate,
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }

    public static TaskItem ToEntity(this CreateTaskDto dto, Guid userId)
    {
        return new TaskItem
        {
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Period = dto.Period,
            DueDate = DateTime.SpecifyKind(dto.DueDate, DateTimeKind.Utc),
            UserId = userId
        };
    }
}