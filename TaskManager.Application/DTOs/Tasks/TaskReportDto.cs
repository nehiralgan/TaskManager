using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs.Tasks;

public class TaskReportDto
{
    public TaskPeriod Period { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int PendingTasks { get; set; }
    public double CompletionRate { get; set; }
}