using TaskManager.Application.Constants;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.DTOs.Tasks;

public class TaskFilterDto
{
    public TaskPeriod? Period { get; set; }
    public TaskItemStatus? Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int PageNumber { get; set; } = AppConstants.DefaultPageNumber;
    public int PageSize { get; set; } = AppConstants.DefaultPageSize;
}