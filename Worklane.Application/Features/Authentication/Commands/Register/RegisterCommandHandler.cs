using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Abstractions.Security;
using Worklane.Application.Common.DefaultValues;
using Worklane.Application.Common.Exceptions.AuthorizationExceptions;
using Worklane.Application.Common.Exceptions.UserExceptions;
using Worklane.Application.Common.Outbox;
using Worklane.Domain.Entities;

namespace Worklane.Application.Features.Authentication.Commands.Register
{
    public sealed class RegisterCommandHandler(IUserRepository userRepository, IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork, ITeamRepository teamRepository, IEmailConfirmationTokenService tokenService,
        IRoleRepository roleRepository, IOutbox outbox) : IRequestHandler<RegisterCommand, Guid>
    {
        public async Task<Guid> Handle(RegisterCommand request, CancellationToken cancellationToken)
        {
            var exists = await userRepository.ExistsByEmailAsync(request.Email, cancellationToken);

            if (exists)
                throw new EmailAlreadyExistsException(request.Email);

            var passwordHash = passwordHasher.Hash(request.Password);

            var role = await roleRepository.GetByNameAsync(DefaultRoles.User, cancellationToken);

            if (role is null)
                throw new DefaultRoleNotFoundException("The default User role is not seeded.");

            var user = new User(Guid.NewGuid(), request.Email, request.DisplayName, passwordHash, role.Id);

            var token = tokenService.GenerateToken();

            var tokenHash = tokenService.HashToken(token);

            user.RequestEmailConfirmation(tokenHash, DateTime.UtcNow.AddHours(1));

            await unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                await userRepository.AddAsync(user, ct);

                await unitOfWork.SaveChangesAsync(ct);

                await teamRepository.LinkPendingInvitationsToUserAsync(request.Email, user.Id, ct);

                var payload = JsonSerializer.Serialize(new { To = request.Email, Token = token });

                await outbox.Add(OutboxMessageType.EmailConfirmationEmail, payload);
            }, cancellationToken);

            return user.Id;
        }
    }
}