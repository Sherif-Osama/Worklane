using Microsoft.AspNetCore.SignalR;
using Worklane.Application.Abstractions.Realtime;
using Worklane.Application.Features.Notifications.Realtime;

namespace Worklane.Api.Hubs
{
    public sealed class SignalRRealtimeNotifier(IHubContext<NotificationsHub> hubContext) : IRealtimeNotifier
    {
        public async Task NotifyUserAsync(Guid userId, NotificationRealtimePayload payload, CancellationToken cancellationToken)
        {
            await hubContext.Clients.User(userId.ToString()).SendAsync("ReceiveNotification", payload, cancellationToken);
        }
    }
}