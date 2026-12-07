using Worklane.Domain.Entities;

namespace Worklane.Domain.Common.Events.Comments
{
    public sealed record CommentMentionedDomainEvent(TaskComment Comment, Guid AuthorUserId, Guid MentionedUserId)
        : IDomainEvent;
}