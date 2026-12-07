using Worklane.Application.Features.Notifications.Realtime;

namespace Worklane.Application.Abstractions.Realtime
{
    public interface IRealtimeNotifier
    {
        Task NotifyUserAsync(Guid userId, NotificationRealtimePayload payload, CancellationToken cancellationToken);
    }
}