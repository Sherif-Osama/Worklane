using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskItem.Queries.GetTask
{
    public sealed record GetTaskResponse(long Id, Guid ProjectId, string ProjectName, string Title, string? Description,
        TaskItemStatus Status, TaskPriority Priority, Guid CreatedBy, string CreatorName, Guid? AssigneeUserId, string? AssigneeName,
        DateOnly? StartDate, DateOnly? DueDate, DateTime? CompletedAtUtc, DateTime CreatedAtUtc, DateTime? UpdatedAtUtc,
        int DependenciesCount, int LabelsCount, int ChecklistItemsCount, int AttachmentsCount, int CommentsCount);
}