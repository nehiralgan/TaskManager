using TaskManager.Application.DTOs.Tasks;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Extensions;

public static class TaskReportExtensions
{
    public static TaskReportDto ToReportDto(this IReadOnlyList<TaskItem> tasks, TaskPeriod period)
    {
        var total = tasks.Count;
        var completed = tasks.Count(t => t.Status == TaskItemStatus.Completed);
        var pending = tasks.Count(t => t.Status == TaskItemStatus.Pending);
        var completionRate = total == 0 ? 0 : Math.Round((double)completed / total * 100, 2);

        return new TaskReportDto
        {
            Period = period,
            TotalTasks = total,
            CompletedTasks = completed,
            PendingTasks = pending,
            CompletionRate = completionRate
        };
    }
}