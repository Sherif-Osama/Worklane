using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.AuthorizationExceptions;
using Worklane.Application.Common.Exceptions.ProjectExceptions;
using Worklane.Application.Common.Exceptions.UserExceptions;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.Project.Commands.TransferProjectOwnership
{
    public sealed class TransferProjectOwnershipCommandHandler(ICurrentUser currentUser, IProjectRepository projectRepository,
        IUserRepository userRepository, IUnitOfWork unitOfWork) : IRequestHandler<TransferProjectOwnershipCommand>
    {
        public async Task Handle(TransferProjectOwnershipCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.UserId.HasValue || !currentUser.IsAuthenticated)
                throw new UnauthorizedAccessException("User is not authenticated.");

            await unitOfWork.ExecuteInSerializableTransactionAsync(async ct =>
            {
                var newOwner = await userRepository.GetByIdAsync(request.NewOwnerUserId, ct);

                if (newOwner is null || !newOwner.IsActive)
                    throw new UserNotFoundException(request.NewOwnerUserId);

                var project = await projectRepository.GetByIdWithMembersAsync(request.ProjectId, ct);

                if (project is null)
                    throw new ProjectNotFoundException(request.ProjectId);

                var isCurrentOwner = await projectRepository.HasActiveRoleAsync(request.ProjectId,
                    currentUser.UserId.Value, [ProjectRole.Owner], ct);

                if (!isCurrentOwner)
                    throw new ForbiddenException("Only the current project owner can transfer ownership.");

                project.TransferOwnership(request.NewOwnerUserId, currentUser.UserId.Value);

            }, cancellationToken);
        }
    }
}