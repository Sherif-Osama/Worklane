using MediatR;

namespace Worklane.Application.Features.Teams.Invitations.Commands.AcceptInvitation
{
    public sealed record AcceptInvitationCommand(string Token) : IRequest;
}