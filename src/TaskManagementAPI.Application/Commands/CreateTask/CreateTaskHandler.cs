using MediatR;
using TaskManagementAPI.Domain.Entities;
using TaskManagementAPI.Domain.Interfaces;

namespace TaskManagementAPI.Application.Commands.CreateTask;

public class CreateTaskHandler : IRequestHandler<CreateTaskCommand, CreateTaskResponse>
{
    private readonly ITaskRepository _taskRepository;

    public CreateTaskHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<CreateTaskResponse> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
    {
        var task = new TaskItem
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Status = request.Status,
            Priority = request.Priority,
            DueDate = request.DueDate,
            UserId = request.UserId,
            CreatedAt = DateTime.UtcNow
        };

        var createdTask = await _taskRepository.CreateAsync(task, cancellationToken);

        return new CreateTaskResponse(
            createdTask.Id,
            createdTask.Title,
            createdTask.Description,
            createdTask.Status,
            createdTask.Priority,
            createdTask.DueDate,
            createdTask.CreatedAt
        );
    }
}
