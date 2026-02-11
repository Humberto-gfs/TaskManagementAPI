using FluentAssertions;
using Moq;
using TaskManagementAPI.Application.Commands.CreateTask;
using TaskManagementAPI.Domain.Entities;
using TaskStatus = TaskManagementAPI.Domain.Entities.TaskStatus;
using TaskManagementAPI.Domain.Interfaces;

namespace TaskManagementAPI.Tests;

public class CreateTaskHandlerTests
{
    private readonly Mock<ITaskRepository> _mockRepository;
    private readonly CreateTaskHandler _handler;

    public CreateTaskHandlerTests()
    {
        _mockRepository = new Mock<ITaskRepository>();
        _handler = new CreateTaskHandler(_mockRepository.Object);
    }

    [Fact]
    public async Task Handle_ShouldCreateTask_WhenValidCommandProvided()
    {
        var command = new CreateTaskCommand(
            "Test Task",
            "Test Description",
            TaskStatus.Pending,
            TaskPriority.High,
            DateTime.UtcNow.AddDays(1),
            Guid.NewGuid()
        );

        var createdTask = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = command.Title,
            Description = command.Description,
            Status = command.Status,
            Priority = command.Priority,
            DueDate = command.DueDate,
            UserId = command.UserId,
            CreatedAt = DateTime.UtcNow
        };

        _mockRepository
            .Setup(r => r.CreateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdTask);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.Should().NotBeNull();
        result.Title.Should().Be(command.Title);
        result.Description.Should().Be(command.Description);
        result.Status.Should().Be(command.Status);
        result.Priority.Should().Be(command.Priority);
        
        _mockRepository.Verify(r => r.CreateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldSetCreatedAt_WhenTaskIsCreated()
    {
        var command = new CreateTaskCommand(
            "Test Task",
            "Test Description",
            TaskStatus.Pending,
            TaskPriority.Medium,
            DateTime.UtcNow.AddDays(2),
            Guid.NewGuid()
        );

        var createdTask = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = command.Title,
            Description = command.Description,
            Status = command.Status,
            Priority = command.Priority,
            DueDate = command.DueDate,
            UserId = command.UserId,
            CreatedAt = DateTime.UtcNow
        };

        _mockRepository
            .Setup(r => r.CreateAsync(It.IsAny<TaskItem>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdTask);

        var result = await _handler.Handle(command, CancellationToken.None);

        result.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }
}
