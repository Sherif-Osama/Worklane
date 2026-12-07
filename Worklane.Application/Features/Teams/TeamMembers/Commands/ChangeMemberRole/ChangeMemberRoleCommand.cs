using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;
namespace Worklane.Application.Features.Teams.TeamMembers.Commands.ChangeMemberRole
{
    public sealed record ChangeMemberRoleCommand(Guid TeamId, long MemberId, TeamRole Role) : IRequest, ITeamScopedRequest
    {
        public TeamRole[] RequiredRoles => [TeamRole.Owner, TeamRole.Admin];
    }
}
