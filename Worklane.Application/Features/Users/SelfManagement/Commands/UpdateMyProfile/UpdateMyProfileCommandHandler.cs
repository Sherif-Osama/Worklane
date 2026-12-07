using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.UserExceptions;

namespace Worklane.Application.Features.Users.SelfManagement.Commands.UpdateMyProfile
{
    public sealed class UpdateMyProfileCommandHandler(ICurrentUser currentUser, IUserRepository userRepository,
        IUnitOfWork unitOfWork) : IRequestHandler<UpdateMyProfileCommand>
    {
        public async Task Handle(UpdateMyProfileCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var user = await userRepository.GetByIdAsync(currentUser.UserId.Value, cancellationToken);

            if (user is null)
                throw new UserNotFoundException(currentUser.UserId.Value);

            user.ChangeDisplayName(request.DisplayName);

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}