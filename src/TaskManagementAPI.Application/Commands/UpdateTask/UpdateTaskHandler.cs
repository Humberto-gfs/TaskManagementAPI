using MediatR;
using TaskManagementAPI.Domain.Interfaces;

namespace TaskManagementAPI.Application.Commands.UpdateTask;

public class UpdateTaskHandler : IRequestHandler<UpdateTaskCommand, UpdateTaskResponse>
{
    private readonly ITaskRepository _taskRepository;

    public UpdateTaskHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<UpdateTaskResponse> Handle(UpdateTaskCommand request, CancellationToken cancellationToken)
    {
        var existingTask = await _taskRepository.GetByIdAsync(request.Id, cancellationToken);
        
        if (existingTask == null)
            throw new KeyNotFoundException($"Task with ID {request.Id} not found");

        if (existingTask.UserId != request.UserId)
            throw new UnauthorizedAccessException("You don't have permission to update this task");

        existingTask.Title = request.Title;
        existingTask.Description = request.Description;
        existingTask.Status = request.Status;
        existingTask.Priority = request.Priority;
        existingTask.DueDate = request.DueDate;
        existingTask.UpdatedAt = DateTime.UtcNow;

        var updatedTask = await _taskRepository.UpdateAsync(existingTask, cancellationToken);

        return new UpdateTaskResponse(
            updatedTask.Id,
            updatedTask.Title,
            updatedTask.Description,
            updatedTask.Status,
            updatedTask.Priority,
            updatedTask.DueDate,
            updatedTask.UpdatedAt!.Value
        );
    }
}
