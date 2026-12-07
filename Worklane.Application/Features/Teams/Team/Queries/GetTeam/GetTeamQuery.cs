using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Team.Queries.GetTeam
{
    public sealed record GetTeamQuery(Guid TeamId) : IRequest<GetTeamResponse>, ITeamScopedRequest
    {
        public TeamRole[] RequiredRoles => [TeamRole.Member, TeamRole.Admin, TeamRole.Owner, TeamRole.Viewer];
    }
}