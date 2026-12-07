using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskItem.Commands.RescheduleTask
{
    public sealed record RescheduleTaskCommand(long TaskId, DateOnly? StartDate, DateOnly? DueDate) : IRequest, ITaskScopedRequest
    {
        public ProjectRole[] RequiredProjectRoles => [ProjectRole.Owner, ProjectRole.Admin];
    }
}