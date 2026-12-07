using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Labels.Commands.UpdateLabel
{
    public sealed record UpdateLabelCommand(Guid TeamId, long LabelId, string Name, string? ColorHex = null) : IRequest,
        ITeamScopedRequest
    {
        public TeamRole[] RequiredRoles => [TeamRole.Owner, TeamRole.Admin];
    }
}