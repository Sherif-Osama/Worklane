using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskItem.Commands.CreateTask
{
    public sealed record CreateTaskCommand(Guid ProjectId, string Title, string? Description = null, Guid? AssigneeUserId = null,
        DateOnly? StartDate = null, DateOnly? DueDate = null, TaskPriority Priority = TaskPriority.Medium) : IRequest<long>, IProjectScopedRequest
    {
        public ProjectRole[] RequiredRoles => [ProjectRole.Owner, ProjectRole.Admin];
    }
}