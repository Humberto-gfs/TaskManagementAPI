using TaskManagementAPI.Domain.Entities;
using TaskStatus = TaskManagementAPI.Domain.Entities.TaskStatus;

namespace TaskManagementAPI.Application.Queries.GetAllTasks;

public record GetAllTasksResponse(IEnumerable<TaskDto> Tasks);

public record TaskDto(
    Guid Id,
    string Title,
    string Description,
    TaskStatus Status,
    TaskPriority Priority,
    DateTime DueDate,
    DateTime CreatedAt
);
