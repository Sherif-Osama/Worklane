using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.TeamMembers.Commands.AddMember
{
    public sealed record AddMemberCommand(Guid TeamId, Guid UserId, TeamRole TeamRole) : IRequest<long>, ITeamScopedRequest
    {
        public TeamRole[] RequiredRoles => [TeamRole.Owner, TeamRole.Admin];
    };
}