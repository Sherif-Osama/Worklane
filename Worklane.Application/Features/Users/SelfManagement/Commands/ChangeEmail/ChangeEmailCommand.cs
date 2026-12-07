using MediatR;

namespace Worklane.Application.Features.Users.SelfManagement.Commands.ChangeEmail
{
    public sealed record ChangeEmailCommand(string CurrentPassword, string NewEmail) : IRequest;
}