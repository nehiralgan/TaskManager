using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Interfaces;

public interface ITaskRepository
{
    Task<TaskItem?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<TaskItem> Items, int TotalCount)> GetPagedByUserAsync(
        Guid userId,
        TaskPeriod? period,
        TaskItemStatus? status,
        DateTime? startDate,
        DateTime? endDate,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TaskItem>> GetByUserAndPeriodAsync(
        Guid userId,
        TaskPeriod period,
        CancellationToken cancellationToken = default);
    Task AddAsync(TaskItem taskItem, CancellationToken cancellationToken = default);
    void Update(TaskItem taskItem);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}