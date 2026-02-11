using MediatR;
using TaskManagementAPI.Domain.Entities;
using TaskStatus = TaskManagementAPI.Domain.Entities.TaskStatus;

namespace TaskManagementAPI.Application.Commands.CreateTask;

public record CreateTaskCommand(
    string Title,
    string Description,
    TaskStatus Status,
    TaskPriority Priority,
    DateTime DueDate,
    Guid UserId
) : IRequest<CreateTaskResponse>;
