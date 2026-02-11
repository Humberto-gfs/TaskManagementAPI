using MediatR;

namespace TaskManagementAPI.Application.Commands.DeleteTask;

public class DeleteTaskCommand : IRequest<DeleteTaskResponse>
{
    public Guid TaskId { get; set; }
}
