using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Team.Commands.TransferOwnership
{
    public sealed record TransferOwnershipCommand(Guid TeamId, Guid NewOwnerUserId) : IRequest, ITeamScopedRequest
    {
        public TeamRole[] RequiredRoles => [TeamRole.Owner];
    };
}