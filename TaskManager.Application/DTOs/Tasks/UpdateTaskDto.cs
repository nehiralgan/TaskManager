using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs.Tasks;

public class UpdateTaskDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPeriod Period { get; set; }
    public TaskItemStatus Status { get; set; }
    public DateTime DueDate { get; set; }
}