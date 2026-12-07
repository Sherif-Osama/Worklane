using MediatR;

namespace Worklane.Application.Features.Users.SelfManagement.Commands.UpdateMyProfile
{
    public sealed record UpdateMyProfileCommand(string DisplayName) : IRequest;
}