using TaskManager.Application.Common;
using TaskManager.Application.DTOs.Tasks;
using TaskManager.Application.Validators;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.UnitTests.Services;

public class BasicTaskTests
{
    [Fact]
    public void TaskItem_WhenCreated_ShouldHavePendingStatusByDefault()
    {
        // Hazırlık (Arrange) & İşlem (Act)
        var task = new TaskItem
        {
            Title = "Örnek Görev"
        };

        // Doğrulama (Assert)
        Assert.Equal(TaskItemStatus.Pending, task.Status);
        Assert.False(task.IsDeleted);
    }

    [Fact]
    public void CreateTaskValidator_WhenTitleIsEmpty_ShouldFailValidation()
    {
        // Hazırlık (Arrange)
        var validator = new CreateTaskValidator();
        var dto = new CreateTaskDto
        {
            Title = "",
            Description = "Açıklama",
            Period = TaskPeriod.Daily,
            DueDate = DateTime.UtcNow.AddDays(1)
        };

        // İşlem (Act)
        var result = validator.Validate(dto);

        // Doğrulama (Assert)
        Assert.False(result.IsValid);
    }

    [Fact]
    public void ResultPattern_WhenFailureReturned_ShouldContainErrorMessage()
    {
        // İşlem (Act)
        var result = Result<string>.Failure("NOT_FOUND", "Görev bulunamadı.", 404);

        // Doğrulama (Assert)
        Assert.False(result.IsSuccess);
        Assert.Equal(404, result.StatusCode);
        Assert.Equal("Görev bulunamadı.", result.ErrorMessage);
    }
}