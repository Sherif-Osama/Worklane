using MediatR;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Invitations.Queries.GetMyInvitations
{
    public sealed record GetMyInvitationsQuery(TeamInvitationStatus? Status = null, int Page = 1, int PageSize = 20)
        : IRequest<GetMyInvitationsResponse>;
}