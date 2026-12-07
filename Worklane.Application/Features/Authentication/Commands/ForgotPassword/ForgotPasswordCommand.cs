using MediatR;
namespace Worklane.Application.Features.Authentication.Commands.ForgotPassword
{
    public sealed record ForgotPasswordCommand(string Email) : IRequest;
}