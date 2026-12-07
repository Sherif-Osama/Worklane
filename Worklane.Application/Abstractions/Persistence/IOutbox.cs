using Worklane.Application.Common.Outbox;

namespace Worklane.Application.Abstractions.Persistence
{
    public interface IOutbox
    {
        Task Add(OutboxMessageType type, string payload);
    }
}