using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.AuthorizationExceptions;
using Worklane.Application.Common.Exceptions.ProjectExceptions;
using Worklane.Application.Common.Exceptions.TeamExceptions;
using Worklane.Application.Common.Exceptions.UserExceptions;

namespace Worklane.Application.Features.Users.SelfManagement.Commands.DeleteMyAccount
{
    public sealed class DeleteMyAccountCommandHandler(ICurrentUser currentUser, IUserRepository userRepository,
        ITeamRepository teamRepository, IPasswordHasher passwordHasher, IUnitOfWork unitOfWork,
        IProjectRepository projectRepository) : IRequestHandler<DeleteMyAccountCommand>
    {
        public async Task Handle(DeleteMyAccountCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var userId = currentUser.UserId.Value;

            var user = await userRepository.GetByIdAsync(userId, cancellationToken);

            if (user is null)
                throw new UserNotFoundException(userId);

            if (!passwordHasher.Verify(request.CurrentPassword, user.PasswordHash))
                throw new ForbiddenException("Invalid password.");

            await unitOfWork.ExecuteInSerializableTransactionAsync(async ct =>
            {
                var transactionalUser = await userRepository.GetByIdAsync(userId, ct);

                if (transactionalUser is null)
                    throw new UserNotFoundException(userId);

                var hasActiveOwnedTeams = await teamRepository.HasActiveOwnedTeamsAsync(userId, ct);

                if (hasActiveOwnedTeams)
                    throw new UserOwnsActiveTeamException(userId);

                var hasActiveOwnedProject = await projectRepository.HasActiveOwnedProjectAsync(userId, ct);

                if (hasActiveOwnedProject)
                    throw new UserOwnsActiveProjectException(userId);

                var isLastSystemAdmin = await userRepository.IsLastSystemAdminAsync(transactionalUser.Id, ct);

                if (isLastSystemAdmin)
                    throw new ForbiddenException("The last system administrator cannot delete their account.");

                transactionalUser.SoftDelete();

                await userRepository.RevokeAllRefreshTokensAsync(userId, ct);
            }, cancellationToken);
        }
    }
}
