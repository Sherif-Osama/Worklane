using MediatR;
using Worklane.Application.Abstractions.Notifications;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Comments;
using Worklane.Domain.Enums;

namespace Worklane.Application.Common.Events.EventHandlers.Notifications
{
    public sealed class CreateNotificationOnCommentMentionedHandler(INotificationWriter notificationWriter)
        : INotificationHandler<DomainEventNotification<CommentMentionedDomainEvent>>
    {
        public async Task Handle(DomainEventNotification<CommentMentionedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            await notificationWriter.CreateIfEnabledAsync(domainEvent.MentionedUserId, NotificationType.Mention, "You were mentioned",
                "You were mentioned in a task comment.", EntityType.TaskComment, domainEvent.Comment.Id.ToString(), cancellationToken);
        }
    }
}