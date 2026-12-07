using MediatR;

namespace Worklane.Application.Features.Authentication.Commands.Login
{
    public sealed record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;
}