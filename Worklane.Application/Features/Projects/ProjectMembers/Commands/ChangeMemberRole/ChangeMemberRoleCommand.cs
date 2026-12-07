using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.ProjectMembers.Commands.ChangeMemberRole
{
    public sealed record ChangeMemberRoleCommand(Guid ProjectId, long ProjectMemberId, ProjectRole Role) : IRequest,
        IProjectScopedRequest
    {
        public ProjectRole[] RequiredRoles => [ProjectRole.Owner, ProjectRole.Admin];
    }
}