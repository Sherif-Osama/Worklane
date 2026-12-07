using System.Text.Json;
using Worklane.Application.Common.Outbox;
using Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.OutboxMessages;
using Worklane.Infrastructure.Communication;

namespace Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.MessageHandlers
{
    public sealed class AccountDeletedEmailHandler(IEmailSender emailSender) : IOutboxMessageHandler
    {
        private sealed record Payload(string To, DateTime DeletedAtUtc, string? DeviceInfo);

        public OutboxMessageType Type => OutboxMessageType.AccountDeletedEmail;

        public Task HandleAsync(string payload, CancellationToken cancellationToken)
        {
            var email = JsonSerializer.Deserialize<Payload>(payload)
                ?? throw new InvalidOperationException("Invalid account deleted email payload");

            return emailSender.SendAccountDeletedAsync(email.To, email.DeletedAtUtc, email.DeviceInfo, cancellationToken);
        }
    }
}