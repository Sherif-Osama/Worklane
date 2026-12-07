using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.ProjectMembers.Commands.AddProjectMember
{
    public sealed record AddProjectMemberRequest(Guid UserId, ProjectRole ProjectRole);
}