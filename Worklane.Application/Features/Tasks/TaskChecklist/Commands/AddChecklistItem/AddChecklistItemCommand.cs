using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;
namespace Worklane.Application.Features.Tasks.TaskChecklist.Commands.AddChecklistItem
{
    public sealed record AddChecklistItemCommand(long TaskId, string Content) : IRequest<long>, ITaskScopedRequest
    {
        public ProjectRole[] RequiredProjectRoles => [ProjectRole.Owner, ProjectRole.Admin, ProjectRole.Member];
    }
}