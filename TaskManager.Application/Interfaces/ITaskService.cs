using TaskManager.Application.Common;
using TaskManager.Application.DTOs.Tasks;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.Interfaces;

public interface ITaskService
{
    Task<Result<TaskDto>> CreateAsync(Guid userId, CreateTaskDto request, CancellationToken cancellationToken = default);
    Task<Result<TaskDto>> UpdateAsync(Guid userId, Guid taskId, UpdateTaskDto request, CancellationToken cancellationToken = default);
    Task<Result<bool>> DeleteAsync(Guid userId, Guid taskId, CancellationToken cancellationToken = default);
    Task<Result<TaskDto>> GetByIdAsync(Guid userId, Guid taskId, CancellationToken cancellationToken = default);
    Task<Result<PagedResult<TaskDto>>> GetPagedAsync(Guid userId, TaskFilterDto filter, CancellationToken cancellationToken = default);
    Task<Result<TaskReportDto>> GetReportAsync(Guid userId, TaskPeriod period, CancellationToken cancellationToken = default);
}