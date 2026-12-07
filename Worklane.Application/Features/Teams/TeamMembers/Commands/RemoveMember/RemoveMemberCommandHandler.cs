using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.TeamExceptions;

namespace Worklane.Application.Features.Teams.TeamMembers.Commands.RemoveMember
{
    public sealed class RemoveMemberCommandHandler(ITeamRepository teamRepository, ICurrentUser currentUser, IUnitOfWork unitOfWork)
        : IRequestHandler<RemoveMemberCommand>
    {
        public async Task Handle(RemoveMemberCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var team = await teamRepository.GetByIdWithMembersAsync(request.TeamId, cancellationToken);
            if (team is null)
                throw new TeamNotFoundException(request.TeamId);


            team.RemoveMember(request.MemberId, currentUser.UserId!.Value);

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}