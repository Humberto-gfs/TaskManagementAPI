using MediatR;

namespace TaskManagementAPI.Application.Queries.GetTaskById;

public record GetTaskByIdQuery(Guid Id, Guid UserId) : IRequest<GetTaskByIdResponse>;
