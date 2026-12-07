using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Abstractions.Security;
using Worklane.Application.Common.Exceptions.UserExceptions;
using Worklane.Application.Features.Users.SelfManagement.Commands.ConfirmEmail;

public sealed class ConfirmEmailCommandHandler(ICurrentUser currentUser, IUserRepository userRepository,
    IEmailConfirmationTokenService tokenService, IUnitOfWork unitOfWork) : IRequestHandler<ConfirmEmailCommand>
{
    public async Task Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
    {
        if (!currentUser.UserId.HasValue)
            throw new UnauthorizedAccessException("User is not authenticated.");

        var user = await userRepository.GetByIdAsync(currentUser.UserId.Value, cancellationToken);

        if (user is null)
            throw new UserNotFoundException(currentUser.UserId.Value);

        var tokenHash = tokenService.HashToken(request.Token);

        user.ConfirmEmail(tokenHash);

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
}