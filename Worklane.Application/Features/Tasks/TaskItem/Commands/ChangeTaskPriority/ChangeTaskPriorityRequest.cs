using Worklane.Domain.Enums;
namespace Worklane.Application.Features.Tasks.TaskItem.Commands.ChangeTaskPriority
{
    public sealed record ChangeTaskPriorityRequest(TaskPriority Priority);
}