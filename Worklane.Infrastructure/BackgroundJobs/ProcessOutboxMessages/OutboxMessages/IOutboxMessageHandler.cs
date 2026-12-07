using Worklane.Application.Common.Outbox;

namespace Worklane.Infrastructure.BackgroundJobs.ProcessOutboxMessages.OutboxMessages
{
    public interface IOutboxMessageHandler
    {
        OutboxMessageType Type { get; }
        Task HandleAsync(string payload, CancellationToken cancellationToken);
    }
};