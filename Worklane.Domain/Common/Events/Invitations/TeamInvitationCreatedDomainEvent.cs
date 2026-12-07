using Worklane.Domain.Entities;

namespace Worklane.Domain.Common.Events.Invitations
{

    public sealed record TeamInvitationCreatedDomainEvent(TeamInvitation Invitation) : IDomainEvent;
}