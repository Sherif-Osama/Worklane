using MediatR;
using System.Text.Json;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Outbox;
using Worklane.Domain.Common.Events.Users;

namespace Worklane.Application.Common.Events.EventHandlers.Emails
{
    public sealed class SendAccountActivationEmailOnUserReactivatedHandler(IOutbox outbox, ICurrentUser currentUser)
        : INotificationHandler<DomainEventNotification<UserReactivatedDomainEvent>>
    {
        public Task Handle(DomainEventNotification<UserReactivatedDomainEvent> notification, CancellationToken cancellationToken)
        {
            var payload = JsonSerializer.Serialize(new
            {
                To = notification.DomainEvent.Email,
                ActivatedAtUtc = DateTime.UtcNow,
                DeviceInfo = currentUser.DeviceInfo
            });

            return outbox.Add(OutboxMessageType.AccountActivationEmail, payload); ;
        }
    }
}