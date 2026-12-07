using System.Text.Json;
using Worklane.Application.Common.Outbox;
using Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.OutboxMessages;
using Worklane.Infrastructure.Communication;

namespace Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.MessageHandlers
{
    public sealed class EmailConfirmationOutboxMessageHandler(IEmailSender emailSender) : IOutboxMessageHandler
    {
        private sealed record Payload(string To, string Token);

        public OutboxMessageType Type => OutboxMessageType.EmailConfirmationEmail;

        public async Task HandleAsync(string payload, CancellationToken cancellationToken)
        {
            var data = JsonSerializer.Deserialize<Payload>(payload)
                ?? throw new InvalidOperationException("Invalid email confirmation payload.");

            await emailSender.SendEmailConfirmationAsync(data.To, data.Token, cancellationToken);
        }
    }
}