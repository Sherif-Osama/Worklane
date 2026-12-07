using MediatR;

namespace Worklane.Application.Features.Users.SelfManagement.Commands.ConfirmEmail
{
    public sealed record ConfirmEmailCommand(string Token) : IRequest;
}