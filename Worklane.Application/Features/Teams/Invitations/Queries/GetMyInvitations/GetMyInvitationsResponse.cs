using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Invitations.Queries.GetMyInvitations
{
    public sealed record GetMyInvitationsResponse(IReadOnlyCollection<MyInvitationItem> Items, int Page,
        int PageSize, int TotalCount);

    public sealed record MyInvitationItem(Guid Id, Guid TeamId, string TeamName, string InvitedEmail, Guid? InvitedUserId,
        TeamRole TeamRole, TeamInvitationStatus Status, DateTime ExpiresAtUtc, DateTime? AcceptedAtUtc, DateTime? RejectedAtUtc,
        DateTime? CancelledAtUtc, DateTime CreatedAtUtc);
}