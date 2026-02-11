using MediatR;
using TaskManagementAPI.Domain.Interfaces;

namespace TaskManagementAPI.Application.Commands.DeleteTask;

public class DeleteTaskHandler : IRequestHandler<DeleteTaskCommand, DeleteTaskResponse>
{
    private readonly ITaskRepository _taskRepository;

    public DeleteTaskHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<DeleteTaskResponse> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.TaskId);

        if (task == null)
            return new DeleteTaskResponse { Success = false, Message = "Tarefa não encontrada" };

        var taskTitle = task.Title;

        await _taskRepository.DeleteAsync(request.TaskId);

        return new DeleteTaskResponse
        {
            Success = true,
            Message = $"Tarefa '{taskTitle}' deletada com sucesso"
        };
    }
}
