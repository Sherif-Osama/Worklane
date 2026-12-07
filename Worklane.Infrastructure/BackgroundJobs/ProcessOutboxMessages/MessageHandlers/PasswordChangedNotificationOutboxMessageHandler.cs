using System.Text.Json;
using Worklane.Application.Common.Outbox;
using Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.OutboxMessages;
using Worklane.Infrastructure.Communication;

namespace Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.MessageHandlers
{
    public sealed class PasswordChangedNotificationOutboxMessageHandler(IEmailSender emailSender) : IOutboxMessageHandler
    {
        private sealed record Payload(string To);

        public OutboxMessageType Type => OutboxMessageType.PasswordChangedNotificationEmail;

        public async Task HandleAsync(string payload, CancellationToken cancellationToken)
        {
            var data = JsonSerializer.Deserialize<Payload>(payload)
                ?? throw new InvalidOperationException("Invalid password changed payload.");

            await emailSender.SendPasswordChangedNotificationAsync(data.To, cancellationToken);
        }
    }
}