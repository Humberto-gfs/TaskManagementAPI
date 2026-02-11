using TaskManagementAPI.Domain.Entities;
using TaskStatus = TaskManagementAPI.Domain.Entities.TaskStatus;

namespace TaskManagementAPI.Application.Commands.CreateTask;

public record CreateTaskResponse(
    Guid Id,
    string Title,
    string Description,
    TaskStatus Status,
    TaskPriority Priority,
    DateTime DueDate,
    DateTime CreatedAt
);
