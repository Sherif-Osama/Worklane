using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskItem.Queries.GetTask
{
    public sealed record GetTaskQuery(long TaskId) : IRequest<GetTaskResponse>, ITaskScopedRequest
    {
        public ProjectRole[] RequiredProjectRoles => [ProjectRole.Owner, ProjectRole.Admin, ProjectRole.Member, ProjectRole.Viewer];
    }
}