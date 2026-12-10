using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.API.Extensions;
using TaskManager.Application.DTOs.Tasks;
using TaskManager.Application.Interfaces;
using TaskManager.Domain.Enums;

namespace TaskManager.API.Controllers;

[Authorize]
[Route("api/[controller]")]
public class TasksController : BaseApiController
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskDto request, CancellationToken cancellationToken)
    {
        var result = await _taskService.CreateAsync(User.GetUserId(), request, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] TaskFilterDto filter, CancellationToken cancellationToken)
    {
        var result = await _taskService.GetPagedAsync(User.GetUserId(), filter, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _taskService.GetByIdAsync(User.GetUserId(), id, cancellationToken);
        return HandleResult(result);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskDto request, CancellationToken cancellationToken)
    {
        var result = await _taskService.UpdateAsync(User.GetUserId(), id, request, cancellationToken);
        return HandleResult(result);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var result = await _taskService.DeleteAsync(User.GetUserId(), id, cancellationToken);
        return HandleResult(result);
    }

    [HttpGet("report")]
    public async Task<IActionResult> GetReport([FromQuery] TaskPeriod period, CancellationToken cancellationToken)
    {
        var result = await _taskService.GetReportAsync(User.GetUserId(), period, cancellationToken);
        return HandleResult(result);
    }
}