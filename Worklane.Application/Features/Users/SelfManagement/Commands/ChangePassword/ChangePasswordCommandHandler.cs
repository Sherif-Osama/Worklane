using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.UserExceptions;
using Worklane.Application.Common.Outbox;

namespace Worklane.Application.Features.Users.SelfManagement.Commands.ChangePassword
{
    public sealed class ChangePasswordCommandHandler(ICurrentUser currentUser, IUserRepository userRepository,
        IPasswordHasher passwordHasher, IOutbox outbox, IUnitOfWork unitOfWork) : IRequestHandler<ChangePasswordCommand>
    {
        public async Task Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var user = await userRepository.GetByIdAsync(currentUser.UserId.Value, cancellationToken);

            if (user is null)
                throw new UserNotFoundException(currentUser.UserId.Value);

            var isPasswordValid = passwordHasher.Verify(request.CurrentPassword, user.PasswordHash);

            if (!isPasswordValid)
                throw new UnauthorizedAccessException("Invalid password.");

            var newPasswordHash = passwordHasher.Hash(request.NewPassword);

            user.ChangePasswordHash(newPasswordHash);

            await userRepository.RevokeAllRefreshTokensAsync(user.Id, cancellationToken);

            var payload = JsonSerializer.Serialize(new { To = user.Email });

            await outbox.Add(OutboxMessageType.PasswordChangedNotificationEmail, payload);

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}