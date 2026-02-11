using TaskManagementAPI.Domain.Entities;
using TaskStatus = TaskManagementAPI.Domain.Entities.TaskStatus;

namespace TaskManagementAPI.Application.Queries.GetTaskById;

public record GetTaskByIdResponse(
    Guid Id,
    string Title,
    string Description,
    TaskStatus Status,
    TaskPriority Priority,
    DateTime DueDate,
    DateTime CreatedAt,
    DateTime? UpdatedAt
);
