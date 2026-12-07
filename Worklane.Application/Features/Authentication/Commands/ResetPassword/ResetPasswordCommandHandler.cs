using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Abstractions.Security;
using Worklane.Application.Common.Exceptions.AuthorizationExceptions;
using Worklane.Application.Common.Outbox;

namespace Worklane.Application.Features.Authentication.Commands.ResetPassword
{
    public sealed class ResetPasswordCommandHandler(IUserRepository userRepository, IEmailConfirmationTokenService tokenService,
        IPasswordHasher passwordHasher, IUnitOfWork unitOfWork, IOutbox outbox) : IRequestHandler<ResetPasswordCommand>
    {
        private const string InvalidTokenMessage = "The password reset token is invalid or expired.";

        public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await userRepository.GetByEmailAsync(request.Email.Trim(), cancellationToken);

            if (user is null)
                throw new InvalidTokenException(InvalidTokenMessage);

            var tokenHash = tokenService.HashToken(request.Token);

            if (!user.HasValidPasswordResetToken(tokenHash))
                throw new InvalidTokenException(InvalidTokenMessage);

            var newPasswordHash = passwordHasher.Hash(request.NewPassword);

            var payload = JsonSerializer.Serialize(new
            {
                To = user.Email
            });

            await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                user.ResetPassword(tokenHash, newPasswordHash);

                await userRepository.RevokeAllRefreshTokensAsync(user.Id, ct);

                await outbox.Add(OutboxMessageType.PasswordChangedNotificationEmail, payload);
            }, cancellationToken);
        }
    }
}