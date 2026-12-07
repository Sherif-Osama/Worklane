using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Outbox;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.Emails
{
    public sealed class SendAccountDeactivatedEmailOnUserDeactivatedHandler(IOutbox outbox, ICurrentUser currentUser)
        : INotificationHandler<DomainEventNotification<UserDeactivatedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserDeactivatedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var payload = JsonSerializer.Serialize(new
            {
                To = notification.DomainEvent.Email,
                DeactivatedAtUtc = DateTime.UtcNow,
                DeviceInfo = currentUser.DeviceInfo
            });

            return outbox.Add(OutboxMessageType.AccountDeactivatedEmail, payload);
        }
    }
}