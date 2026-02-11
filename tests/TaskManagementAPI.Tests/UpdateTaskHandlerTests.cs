using FluentAssertions;
using Moq;
using TaskManagementAPI.Application.Commands.UpdateTask;
using TaskManagementAPI.Domain.Entities;
using TaskStatus = TaskManagementAPI.Domain.Entities.TaskStatus;
using TaskManagementAPI.Domain.Interfaces;

namespace TaskManagementAPI.Tests;

public class UpdateTaskHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepository;
    private readonly UpdateTaskHandler _handler;

    public UpdateTaskHandlerTests()
    {
        _mockRepository = new Mock<ITaskRepository>();
        _handler = new UpdateTaskHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_ShouldUpdateTask_WhenValidCommandProvided()
    {
        var userId = Guid.NewGuid();
        var taskId = Guid.NewGuid();
        
        var existingTask = new TaskItem
        {
            Id = taskId,
            Title = "Old Title",
            Description = "Old Description",
            Status = TaskStatus.Pending,
            Priority = TaskPriority.Low,
            DueDate = DateTime.UtcNow.AddDays(1),
            UserId = userId,
            CreatedAt = DateTime.UtcNow.AddDays(-1)
        };

        var command = new UpdateTaskCommand(
            taskId,
            "New Title",
            "New Description",
            TaskStatus.InProgress,
            TaskPriority.High,
            DateTime.UtcNow.AddDays(2),
            userId
        );

        _mockRepository
            .Setup(r => r.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);

        _mockRepository
            .Setup(r => r.UpdateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem t, CancellationToken _) => t);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Title.Should().Be(command.Title);
        result.Description.Should().Be(command.Description);
        result.Status.Should().Be(command.Status);
        result.Priority.Should().Be(command.Priority);
        
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenTaskNotFound()
    {
        var command = new UpdateTaskCommand(
            Guid.NewGuid(),
            "Title",
            "Description",
            TaskStatus.Pending,
            TaskPriority.Medium,
            DateTime.UtcNow.AddDays(1),
            Guid.NewGuid()
        );

        _mockRepository
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((TaskItem?)null);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
    }

    [Fact]
    public async Task Handle_ShouldThrowException_WhenUserNotAuthorized()
    {
        var taskId = Guid.NewGuid();
        var ownerId = Guid.NewGuid();
        var unauthorizedUserId = Guid.NewGuid();

        var existingTask = new TaskItem
        {
            Id = taskId,
            Title = "Title",
            Description = "Description",
            Status = TaskStatus.Pending,
            Priority = TaskPriority.Medium,
            DueDate = DateTime.UtcNow.AddDays(1),
            UserId = ownerId,
            CreatedAt = DateTime.UtcNow
        };

        var command = new UpdateTaskCommand(
            taskId,
            "New Title",
            "New Description",
            TaskStatus.InProgress,
            TaskPriority.High,
            DateTime.UtcNow.AddDays(2),
            unauthorizedUserId
        );

        _mockRepository
            .Setup(r => r.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);

        var act = async () => await _handler.Handle(command, CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedAccessException>();
    }
}
