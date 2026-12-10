using Microsoft.AspNetCore.Mvc;
using TaskManager.API.Models;
using TaskManager.Application.Common;

namespace TaskManager.API.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    protected IActionResult HandleResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return StatusCode(result.StatusCode, result.Data);
        }

        var errorResponse = new ErrorResponse
        {
            ErrorCode = result.ErrorCode ?? "ERROR",
            Message = result.ErrorMessage ?? "İşlem başarısız."
        };

        return StatusCode(result.StatusCode, errorResponse);
    }
}