using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.TeamMembers.Commands.ChangeMemberRole
{
    public sealed record ChangeMemberRoleRequest(TeamRole Role);
}