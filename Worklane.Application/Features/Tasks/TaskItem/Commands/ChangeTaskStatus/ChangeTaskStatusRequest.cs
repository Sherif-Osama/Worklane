using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskItem.Commands.ChangeTaskStatus
{
    public sealed record ChangeTaskStatusRequest(TaskItemStatus Status);
}