using MediatR;

namespace Worklane.Application.Features.Teams.Invitations.Commands.RejectInvitation
{
    public sealed record RejectInvitationCommand(string Token) : IRequest;

}
