using Worklane.Domain.Entities;

namespace Worklane.Application.Abstractions.Realtime
{
    public interface IPostCommitNotificationDispatcher
    {
        void Enqueue(Notification notification);

        Task DispatchAsync(CancellationToken cancellationToken);

        void Discard();
    }
}