using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;
namespace Worklane.Application.Features.Tasks.TaskItem.Commands.AssignTask
{
    public sealed record AssignTaskCommand(long TaskId, Guid UserId) : IRequest, ITaskScopedRequest
    {
        public ProjectRole[] RequiredProjectRoles => [ProjectRole.Owner, ProjectRole.Admin];
    }
}