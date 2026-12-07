using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.ProjectMembers.Commands.RemoveMember
{
    public sealed record RemoveMemberCommand(Guid ProjectId, long MemberId) : IRequest, IProjectScopedRequest
    {
        public ProjectRole[] RequiredRoles => [ProjectRole.Owner, ProjectRole.Admin];
    }
}