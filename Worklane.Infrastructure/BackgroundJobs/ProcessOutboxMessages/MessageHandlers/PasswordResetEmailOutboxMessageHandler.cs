using System.Text.Json;
using Worklane.Application.Common.Outbox;
using Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.OutboxMessages;
using Worklane.Infrastructure.Communication;

namespace Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.MessageHandlers
{
    public sealed class PasswordResetEmailOutboxMessageHandler(IEmailSender emailSender) : IOutboxMessageHandler
    {
        private sealed record Payload(string To, string Token);

        public OutboxMessageType Type => OutboxMessageType.PasswordResetEmail;

        public async Task HandleAsync(string payload, CancellationToken cancellationToken)
        {
            var data = JsonSerializer.Deserialize<Payload>(payload)
                ?? throw new InvalidOperationException("Invalid password reset email payload.");

            await emailSender.SendPasswordResetEmailAsync(data.To, data.Token, cancellationToken);
        }
    }
}