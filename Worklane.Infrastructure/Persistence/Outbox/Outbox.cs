using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Outbox;

namespace Worklane.Infrastructure.Persistence.Outbox
{
    public sealed class Outbox(WorklaneDbContext context) : IOutbox
    {
        public async Task Add(OutboxMessageType type, string payload)
        {
            await context.OutboxMessages.AddAsync(new OutboxMessage
            {
                Type = type.ToString(),
                Payload = payload,
                OccurredOnUtc = DateTime.UtcNow,
                RetryCount = 0,
                NextAttemptOnUtc = DateTime.UtcNow
            });
        }
    }
}