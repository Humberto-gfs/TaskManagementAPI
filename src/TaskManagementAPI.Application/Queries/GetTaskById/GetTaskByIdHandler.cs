using MediatR;
using TaskManagementAPI.Domain.Interfaces;

namespace TaskManagementAPI.Application.Queries.GetTaskById;

public class GetTaskByIdHandler : IRequestHandler<GetTaskByIdQuery, GetTaskByIdResponse>
{
    private readonly ITaskRepository _taskRepository;

    public GetTaskByIdHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<GetTaskByIdResponse> Handle(GetTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (task == null)
            throw new KeyNotFoundException($"Task with ID {request.Id} not found");

        if (task.UserId != request.UserId)
            throw new UnauthorizedAccessException("You don't have permission to view this task");

        return new GetTaskByIdResponse(
            task.Id,
            task.Title,
            task.Description,
            task.Status,
            task.Priority,
            task.DueDate,
            task.CreatedAt,
            task.UpdatedAt
        );
    }
}
