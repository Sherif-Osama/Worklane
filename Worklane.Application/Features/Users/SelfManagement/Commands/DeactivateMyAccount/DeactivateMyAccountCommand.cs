using MediatR;

namespace Worklane.Application.Features.Users.SelfManagement.Commands.DeactivateMyAccount
{
    public sealed record DeactivateMyAccountCommand(string CurrentPassword) : IRequest;
}