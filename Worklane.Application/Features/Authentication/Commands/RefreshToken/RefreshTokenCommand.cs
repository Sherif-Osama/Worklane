using MediatR;
using Worklane.Application.Features.Authentication.Commands.Login;

namespace Worklane.Application.Features.Authentication.Commands.RefreshToken
{
    public sealed record RefreshTokenCommand(string RefreshToken) : IRequest<LoginResponse>;
}