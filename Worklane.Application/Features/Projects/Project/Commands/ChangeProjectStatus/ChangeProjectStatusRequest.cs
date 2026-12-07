using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.Project.Commands.ChangeProjectStatus
{
    public sealed record ChangeProjectStatusRequest(ProjectStatus Status);
}