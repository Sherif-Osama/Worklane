using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Abstractions.Security;
using Worklane.Application.Common.Exceptions.TeamExceptions;

namespace Worklane.Application.Features.Teams.Invitations.Commands.RejectInvitation
{
    public sealed class RejectInvitationCommandHandler(ITeamRepository teamRepository, ICurrentUser currentUser,
        IInvitationTokenService invitationTokenService, IUnitOfWork unitOfWork)
        : IRequestHandler<RejectInvitationCommand>
    {
        public async Task Handle(RejectInvitationCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.UserId.HasValue || string.IsNullOrEmpty(currentUser.Email))
                throw new UnauthorizedAccessException("User is not authenticated.");

            var tokenHash = invitationTokenService.HashToken(request.Token);

            var team = await teamRepository.GetByInvitationTokenHashAsync(tokenHash, cancellationToken);

            if (team is null)
                throw new InvitationNotFoundException();

            team.RejectInvitation(tokenHash, currentUser.UserId.Value, currentUser.Email!);

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
