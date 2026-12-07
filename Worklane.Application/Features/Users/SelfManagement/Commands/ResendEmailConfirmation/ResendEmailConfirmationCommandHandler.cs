using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Abstractions.Security;
using Worklane.Application.Common.Exceptions.UserExceptions;
using Worklane.Application.Common.Outbox;

namespace Worklane.Application.Features.Users.SelfManagement.Commands.ResendEmailConfirmation
{
    public sealed class ResendEmailConfirmationCommandHandler(ICurrentUser currentUser,
        IUserRepository userRepository, IEmailConfirmationTokenService tokenService,
        IOutbox outbox, IUnitOfWork unitOfWork) : IRequestHandler<ResendEmailConfirmationCommand>
    {
        public async Task Handle(ResendEmailConfirmationCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var user = await userRepository.GetByIdAsync(currentUser.UserId.Value, cancellationToken);

            if (user is null)
                throw new UserNotFoundException(currentUser.UserId.Value);

            var token = tokenService.GenerateToken();

            var tokenHash = tokenService.HashToken(token);

            user.RequestEmailConfirmation(tokenHash, DateTime.UtcNow.AddHours(24));

            var targetEmail = user.PendingEmail ?? user.Email;

            var payload = JsonSerializer.Serialize(new { To = targetEmail, Token = token });

            await outbox.Add(OutboxMessageType.EmailConfirmationEmail, payload);

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}