using MediatR;

namespace Worklane.Application.Features.Authentication.Commands.Register
{
    public sealed record RegisterCommand(string Email, string DisplayName, string Password) : IRequest<Guid>;
}