using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Invitations.Queries.GetInvitations
{
    public sealed record GetInvitationsRequest(string? Search, TeamInvitationStatus? Status,
        TeamRole? Role, int Page = 1, int PageSize = 20);
}