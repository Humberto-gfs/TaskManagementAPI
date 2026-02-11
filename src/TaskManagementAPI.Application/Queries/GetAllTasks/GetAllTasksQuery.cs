using MediatR;

namespace TaskManagementAPI.Application.Queries.GetAllTasks;

public record GetAllTasksQuery(Guid UserId) : IRequest<GetAllTasksResponse>;
