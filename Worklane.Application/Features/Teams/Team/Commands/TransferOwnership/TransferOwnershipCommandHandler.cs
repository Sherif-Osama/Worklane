using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.TeamExceptions;
using Worklane.Application.Common.Exceptions.UserExceptions;

namespace Worklane.Application.Features.Teams.Team.Commands.TransferOwnership
{
    public sealed class TransferOwnershipCommandHandler(ITeamRepository teamRepository, IUserRepository userRepository,
            ICurrentUser currentUser, IUnitOfWork unitOfWork) : IRequestHandler<TransferOwnershipCommand>
    {
        public async Task Handle(TransferOwnershipCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            await unitOfWork.ExecuteInSerializableTransactionAsync(async ct =>
            {
                var newOwner = await userRepository.GetByIdAsync(request.NewOwnerUserId, ct);
                if (newOwner is null || !newOwner.IsActive)
                    throw new UserNotFoundException(request.NewOwnerUserId);

                var team = await teamRepository.GetByIdWithMembersAsync(request.TeamId, ct);
                if (team is null)
                    throw new TeamNotFoundException(request.TeamId);

                team.TransferOwnership(request.NewOwnerUserId, currentUser.UserId.Value);
            }, cancellationToken);

        }
    }
}