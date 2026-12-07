using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.Project.Commands.ScheduleProject
{
    public sealed record ScheduleProjectCommand(Guid ProjectId, DateOnly? StartDate, DateOnly? DueDate)
        : IRequest, IProjectScopedRequest
    {
        public ProjectRole[] RequiredRoles => [ProjectRole.Owner];
    }
}