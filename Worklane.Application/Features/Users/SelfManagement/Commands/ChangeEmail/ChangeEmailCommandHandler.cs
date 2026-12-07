using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Abstractions.Security;
using Worklane.Application.Common.Exceptions.UserExceptions;
using Worklane.Application.Common.Outbox;

namespace Worklane.Application.Features.Users.SelfManagement.Commands.ChangeEmail
{
    public sealed class ChangeEmailCommandHandler(ICurrentUser currentUser, IUserRepository userRepository, IPasswordHasher passwordHasher, IEmailConfirmationTokenService tokenService, IOutbox outbox,
        IUnitOfWork unitOfWork) : IRequestHandler<ChangeEmailCommand>
    {
        public async Task Handle(ChangeEmailCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var user = await userRepository.GetByIdAsync(currentUser.UserId.Value, cancellationToken);

            if (user is null)
                throw new UserNotFoundException(currentUser.UserId.Value);

            var isPasswordValid = passwordHasher.Verify(request.CurrentPassword, user.PasswordHash);

            if (!isPasswordValid)
                throw new UnauthorizedAccessException("Invalid password.");

            var emailTaken = await userRepository.ExistsByEmailAsync(request.NewEmail, cancellationToken);

            if (emailTaken && !string.Equals(user.Email, request.NewEmail, StringComparison.OrdinalIgnoreCase))
                throw new EmailAlreadyExistsException(request.NewEmail);

            var token = tokenService.GenerateToken();
            var tokenHash = tokenService.HashToken(token);

            user.ChangeEmail(request.NewEmail, tokenHash, DateTime.UtcNow.AddHours(1));

            var payload = JsonSerializer.Serialize(new
            {
                To = request.NewEmail,
                Token = token
            });

            await outbox.Add(OutboxMessageType.EmailConfirmationEmail, payload);

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}