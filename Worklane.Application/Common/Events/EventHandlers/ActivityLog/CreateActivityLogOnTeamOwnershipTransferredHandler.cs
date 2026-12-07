using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.ActivityLog;
using Worklane.Application.Common.ActivityLog;
using Worklane.Application.Common.EntityTypes;
using Worklane.Domain.Common.Events.Teams;

namespace Worklane.Application.Common.Events.EventHandlers.ActivityLog
{
    public sealed class CreateActivityLogOnTeamOwnershipTransferredHandler(IActivityLogWriter activityLogWriter)
        : INotificationHandler<DomainEventNotification<TeamOwnershipTransferredDomainEvent>>
    {
        public Task Handle(DomainEventNotification<TeamOwnershipTransferredDomainEvent> notification, CancellationToken cancellationToken)
        {
            var domainEvent = notification.DomainEvent;

            var metadata = JsonSerializer.Serialize(new
            {
                previousOwnerUserId = domainEvent.PreviousOwnerUserId,
                newOwnerUserId = domainEvent.NewOwnerUserId
            });

            return activityLogWriter.WriteTeamActivityAsync(domainEvent.TeamId, domainEvent.ActorUserId,
                ActivityTypes.TeamOwnershipTransferred, EntityType.Team, domainEvent.TeamId.ToString(), metadata, cancellationToken);
        }
    }
}