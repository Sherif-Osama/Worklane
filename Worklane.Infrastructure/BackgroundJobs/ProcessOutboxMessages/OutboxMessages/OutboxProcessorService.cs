using Microsoft.EntityFrameworkCore;
using Worklane.Application.Common.Outbox;
using Worklane.Infrastructure.Persistence;
using Worklane.Infrastructure.Persistence.Outbox;
namespace Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.OutboxMessages
{
    public sealed class OutboxProcessorService(WorklaneDbContext context, IEnumerable<IOutboxMessageHandler> handlers)
    {
        private const int MaxRetries = 5;
        private const int BatchSize = 20;
        private static readonly TimeSpan LeaseDuration = TimeSpan.FromMinutes(5);
        private readonly Dictionary<OutboxMessageType, IOutboxMessageHandler> _handlers = handlers.ToDictionary(h => h.Type);

        public async Task ProcessAsync(CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            var leaseId = Guid.NewGuid();
            var leaseExpiresAtUtc = now.Add(LeaseDuration);

            var messages = await context.OutboxMessages.FromSqlInterpolated($@" WITH MessagesToClaim AS ( SELECT TOP ({BatchSize}) * 
               FROM dbo.OutboxMessages WITH (UPDLOCK, READPAST, ROWLOCK) WHERE ProcessedOnUtc IS NULL AND FailedOnUtc IS NULL 
                AND NextAttemptOnUtc <= {now} AND (LeaseExpiresAtUtc IS NULL OR LeaseExpiresAtUtc <= {now}) ORDER BY OccurredOnUtc )
                UPDATE MessagesToClaim
                SET LeaseId = {leaseId},
                LeaseExpiresAtUtc = {leaseExpiresAtUtc}
                OUTPUT INSERTED.*;
                        ").ToListAsync(cancellationToken);

            foreach (var message in messages.OrderBy(m => m.OccurredOnUtc))
                await ProcessOneAsync(message, cancellationToken);

            await context.SaveChangesAsync(cancellationToken);
        }

        private async Task ProcessOneAsync(OutboxMessage message, CancellationToken cancellationToken)
        {
            if (!Enum.TryParse<OutboxMessageType>(message.Type, out var type) || !_handlers.TryGetValue(type, out var handler))
            {
                message.FailedOnUtc = DateTime.UtcNow;
                message.Error = $"No handler registered for outbox message type '{message.Type}'.";
                message.Payload = "{}";
                ReleaseLease(message);
                return;
            }

            try
            {
                await handler.HandleAsync(message.Payload, cancellationToken);
                message.ProcessedOnUtc = DateTime.UtcNow;
                message.Payload = "{}";
                ReleaseLease(message);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                message.RetryCount++;
                message.Error = ex.Message;

                if (message.RetryCount >= MaxRetries)
                {
                    message.FailedOnUtc = DateTime.UtcNow;
                    message.Payload = "{}";
                }
                else
                    message.NextAttemptOnUtc = DateTime.UtcNow.AddMinutes(Math.Pow(2, message.RetryCount - 1));

                ReleaseLease(message);
            }
        }

        private static void ReleaseLease(OutboxMessage message)
        {
            message.LeaseId = null;
            message.LeaseExpiresAtUtc = null;
        }
    }
}
