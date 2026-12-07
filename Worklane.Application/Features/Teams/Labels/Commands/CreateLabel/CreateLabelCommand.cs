using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Labels.Commands.CreateLabel
{

    public sealed record CreateLabelCommand(Guid TeamId, string Name, string? ColorHex = null) : IRequest<long>, ITeamScopedRequest
    {
        public TeamRole[] RequiredRoles => [TeamRole.Owner, TeamRole.Admin];
    }
}