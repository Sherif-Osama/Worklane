using Worklane.Domain.Entities;

namespace Worklane.Domain.Common.Events.Comments
{
    public sealed record CommentAddedDomainEvent(TaskItem Task, TaskComment Comment, Guid? AssigneeUserId, Guid AuthorUserId) : IDomainEvent;
}