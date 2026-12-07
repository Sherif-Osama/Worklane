using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Worklane.Api.Hubs
{
    [Authorize]
    public sealed class NotificationsHub : Hub { }
}