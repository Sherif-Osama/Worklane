using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.TeamMembers.Commands.AddMember
{
    public sealed record AddMemberRequest(Guid UserId, TeamRole TeamRole);
}