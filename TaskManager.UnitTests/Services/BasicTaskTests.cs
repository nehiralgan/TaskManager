using Moq;
using TaskManager.Application.Common;
using TaskManager.Application.DTOs.Tasks;
using TaskManager.Application.Services;
using TaskManager.Application.Validators;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.UnitTests.Services;

public class BasicTaskTests
{
    [Fact]
    public void TaskItem_WhenCreated_ShouldHavePendingStatusByDefault()
    {
        var task = new TaskItem { Title = "Örnek Görev" };

        Assert.Equal(TaskItemStatus.Pending, task.Status);
        Assert.False(task.IsDeleted);
    }

    [Fact]
    public void CreateTaskValidator_WhenTitleIsEmpty_ShouldFailValidation()
    {
        var validator = new CreateTaskValidator();
        var dto = new CreateTaskDto
        {
            Title = "",
            Description = "Açıklama",
            Period = TaskPeriod.Daily,
            DueDate = DateTime.UtcNow.AddDays(1)
        };

        var result = validator.Validate(dto);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void ResultPattern_WhenFailureReturned_ShouldContainErrorMessage()
    {
        var result = Result<string>.Failure("NOT_FOUND", "Görev bulunamadı.", 404);

        Assert.False(result.IsSuccess);
        Assert.Equal(404, result.StatusCode);
        Assert.Equal("Görev bulunamadı.", result.ErrorMessage);
    }

    [Fact]
    public async Task CreateAsync_WhenValidRequest_ShouldCallRepositoryAndReturnSuccess()
    {
        // Sahte (Mock) veritabanı deposu oluşturuyoruz
        var mockRepo = new Mock<ITaskRepository>();
        var service = new TaskService(mockRepo.Object);
        var userId = Guid.NewGuid();
        var dto = new CreateTaskDto
        {
            Title = "Yeni Görev",
            Description = "Test açıklaması",
            Period = TaskPeriod.Daily,
            DueDate = DateTime.UtcNow.AddDays(1)
        };

        var result = await service.CreateAsync(userId, dto);

        Assert.True(result.IsSuccess);
        Assert.Equal("Yeni Görev", result.Data!.Title);
        mockRepo.Verify(x => x.AddAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Once);
        mockRepo.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetByIdAsync_WhenTaskBelongsToAnotherUser_ShouldReturnForbidden()
    {
        var mockRepo = new Mock<ITaskRepository>();
        var ownerId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();
        var task = new TaskItem { Id = Guid.NewGuid(), UserId = ownerId, Title = "Gizli Görev" };

        // Sahte depoya: "Bu ID sorulursa bu görevi dön" diyoruz
        mockRepo.Setup(x => x.GetByIdAsync(task.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(task);

        var service = new TaskService(mockRepo.Object);
        var result = await service.GetByIdAsync(otherUserId, task.Id);

        Assert.False(result.IsSuccess);
        Assert.Equal(403, result.StatusCode);
    }
}