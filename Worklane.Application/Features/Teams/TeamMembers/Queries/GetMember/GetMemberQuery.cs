using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.TeamMembers.Queries.GetMember
{
    public sealed record GetMemberQuery(Guid TeamId, long MemberId) : IRequest<GetMemberResponse>, ITeamScopedRequest
    {
        public TeamRole[] RequiredRoles => [TeamRole.Owner, TeamRole.Viewer, TeamRole.Admin];
    };
}