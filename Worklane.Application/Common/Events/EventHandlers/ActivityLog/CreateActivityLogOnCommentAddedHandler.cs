using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Common.ActivityLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Comments;

namespace Worklane.Application.Common.Events.EventHandlers.ActivityLog
{
    public sealed class CreateActivityLogOnCommentAddedHandler(IActivityLogWriter activityLogWriter)
        : INotificationHandler<DomainEventNotification<CommentAddedDomainEvent>>
    {
        public async Task Handle(DomainEventNotification<CommentAddedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            var task = domainEvent.Task;
            var comment = domainEvent.Comment;

            var metadata = JsonSerializer.Serialize(new
            {
                taskId = task.Id,
                commentId = comment.Id
            });

            await activityLogWriter.WriteProjectActivityAsync(task.ProjectId, domainEvent.AuthorUserId, ActivityTypes.CommentAdded,
                EntityType.TaskComment, comment.Id.ToString(), metadata, cancellationToken);
        }
    }
}