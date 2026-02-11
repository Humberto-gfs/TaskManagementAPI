using MediatR;
using TaskManagementAPI.Domain.Entities;
using TaskStatus = TaskManagementAPI.Domain.Entities.TaskStatus;

namespace TaskManagementAPI.Application.Commands.UpdateTask;

public record UpdateTaskCommand(
    Guid Id,
    string Title,
    string Description,
    TaskStatus Status,
    TaskPriority Priority,
    DateTime DueDate,
    Guid UserId
) : IRequest<UpdateTaskResponse>;
