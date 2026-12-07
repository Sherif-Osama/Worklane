using MediatR;

namespace Worklane.Application.Features.Users.SelfManagement.Queries.GetMyProfile
{
    public sealed record GetMyProfileQuery : IRequest<GetMyProfileResponse>;
}