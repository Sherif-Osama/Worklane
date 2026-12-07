using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Labels.Commands.DeleteLabel
{
    public sealed record DeleteLabelCommand(Guid TeamId, long LabelId) : IRequest, ITeamScopedRequest
    {
        public TeamRole[] RequiredRoles => [TeamRole.Owner, TeamRole.Admin];
    }
}