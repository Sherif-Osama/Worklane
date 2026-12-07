using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskDependency.Commands.DeleteTaskDependency
{
    public sealed record DeleteTaskDependencyCommand(long TaskId, long DependencyId) : IRequest, ITaskScopedRequest
    {
        public ProjectRole[] RequiredProjectRoles => [ProjectRole.Owner, ProjectRole.Admin];
    }
}