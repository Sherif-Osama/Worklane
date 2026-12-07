using MediatR;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskItem.Queries.GetMyTasks
{
    public sealed record GetMyTasksQuery(string? Search, Guid? ProjectId, TaskItemStatus? Status, TaskPriority? Priority,
        int Page = 1, int PageSize = 20) : IRequest<GetMyTasksResponse>;
}