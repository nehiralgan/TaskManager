using TaskManager.Application.Common;
using TaskManager.Application.Constants;
using TaskManager.Application.DTOs.Tasks;
using TaskManager.Application.Extensions;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<Result<TaskDto>> CreateAsync(Guid userId, CreateTaskDto request, CancellationToken cancellationToken = default)
    {
        var task = request.ToEntity(userId);
        await _taskRepository.AddAsync(task, cancellationToken);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        return Result<TaskDto>.Success(task.ToDto(), 201);
    }

    public async Task<Result<TaskDto>> UpdateAsync(Guid userId, Guid taskId, UpdateTaskDto request, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken);

        if (task is null)
            return Result<TaskDto>.Failure(AppConstants.ErrorCodes.TaskNotFound, "Görev bulunamadı.", 404);

        if (task.UserId != userId)
            return Result<TaskDto>.Failure(AppConstants.ErrorCodes.ForbiddenAccess, "Bu görevi güncelleme yetkiniz yok.", 403);

        task.Title = request.Title.Trim();
        task.Description = request.Description.Trim();
        task.Period = request.Period;
        task.Status = request.Status;
        task.DueDate = DateTime.SpecifyKind(request.DueDate, DateTimeKind.Utc);

        _taskRepository.Update(task);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        return Result<TaskDto>.Success(task.ToDto());
    }

    public async Task<Result<bool>> DeleteAsync(Guid userId, Guid taskId, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken);

        if (task is null)
            return Result<bool>.Failure(AppConstants.ErrorCodes.TaskNotFound, "Görev bulunamadı.", 404);

        if (task.UserId != userId)
            return Result<bool>.Failure(AppConstants.ErrorCodes.ForbiddenAccess, "Bu görevi silme yetkiniz yok.", 403);

        task.IsDeleted = true;
        _taskRepository.Update(task);
        await _taskRepository.SaveChangesAsync(cancellationToken);

        return Result<bool>.Success(true);
    }

    public async Task<Result<TaskDto>> GetByIdAsync(Guid userId, Guid taskId, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken);

        if (task is null)
            return Result<TaskDto>.Failure(AppConstants.ErrorCodes.TaskNotFound, "Görev bulunamadı.", 404);

        if (task.UserId != userId)
            return Result<TaskDto>.Failure(AppConstants.ErrorCodes.ForbiddenAccess, "Bu göreve erişim yetkiniz yok.", 403);

        return Result<TaskDto>.Success(task.ToDto());
    }

    public async Task<Result<PagedResult<TaskDto>>> GetPagedAsync(Guid userId, TaskFilterDto filter, CancellationToken cancellationToken = default)
    {
        var pageNumber = filter.PageNumber < 1 ? AppConstants.DefaultPageNumber : filter.PageNumber;
        var pageSize = filter.PageSize is < 1 or > AppConstants.MaxPageSize ? AppConstants.DefaultPageSize : filter.PageSize;

        DateTime? startUtc = filter.StartDate.HasValue ? DateTime.SpecifyKind(filter.StartDate.Value, DateTimeKind.Utc) : null;
        DateTime? endUtc = filter.EndDate.HasValue ? DateTime.SpecifyKind(filter.EndDate.Value, DateTimeKind.Utc) : null;

        var (items, totalCount) = await _taskRepository.GetPagedByUserAsync(
            userId,
            filter.Period,
            filter.Status,
            startUtc,
            endUtc,
            pageNumber,
            pageSize,
            cancellationToken);

        var pagedResult = new PagedResult<TaskDto>
        {
            Items = items.Select(t => t.ToDto()).ToList(),
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };

        return Result<PagedResult<TaskDto>>.Success(pagedResult);
    }

    public async Task<Result<TaskReportDto>> GetReportAsync(Guid userId, TaskPeriod period, CancellationToken cancellationToken = default)
    {
        var tasks = await _taskRepository.GetByUserAndPeriodAsync(userId, period, cancellationToken);
        return Result<TaskReportDto>.Success(tasks.ToReportDto(period));
    }
}