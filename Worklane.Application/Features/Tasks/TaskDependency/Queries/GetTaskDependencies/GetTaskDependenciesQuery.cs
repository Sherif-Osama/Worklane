using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskDependency.Queries.GetTaskDependencies
{
    public sealed record GetTaskDependenciesQuery(long TaskId, int Page = 1, int PageSize = 20)
        : IRequest<GetTaskDependenciesResponse>, ITaskScopedRequest
    {
        public ProjectRole[] RequiredProjectRoles => [ProjectRole.Owner, ProjectRole.Admin, ProjectRole.Member, ProjectRole.Viewer];
    }
}