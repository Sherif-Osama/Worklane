using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Invitations.Commands.InviteMember
{
    public sealed record InviteMemberRequest(string Email, TeamRole TeamRole);
}