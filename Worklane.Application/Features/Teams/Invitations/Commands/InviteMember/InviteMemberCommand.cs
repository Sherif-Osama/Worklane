using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Invitations.Commands.InviteMember
{
    public sealed record InviteMemberCommand(Guid TeamId, string Email, TeamRole TeamRole) : IRequest<Guid>,
        ITeamScopedRequest, IRequiresConfirmedEmail
    {
        public TeamRole[] RequiredRoles => [TeamRole.Owner, TeamRole.Admin];
    }
}