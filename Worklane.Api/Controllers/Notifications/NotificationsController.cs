using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Worklane.Application.Features.Notifications.Commands.MarkAllAsRead;
using Worklane.Application.Features.Notifications.Commands.MarkAsRead;
using Worklane.Application.Features.Notifications.Commands.UpdateNotificationPreferences;
using Worklane.Application.Features.Notifications.Queries.GetMyNotificationPreferences;
using Worklane.Application.Features.Notifications.Queries.GetMyNotifications;
using Worklane.Application.Features.Notifications.Queries.GetUnreadCount;

namespace Worklane.Api.Controllers.Notifications
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationsController(ISender sender) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<GetMyNotificationsResponse>> GetMyNotifications([FromQuery] GetMyNotificationsQuery query,
            CancellationToken cancellationToken)
        {
            var response = await sender.Send(query, cancellationToken);

            return Ok(response);
        }

        [HttpGet("unread-count")]
        public async Task<ActionResult<int>> GetUnreadCount(CancellationToken cancellationToken)
        {
            var count = await sender.Send(new GetUnreadCountQuery(), cancellationToken);

            return Ok(count);
        }

        [HttpPut("{notificationId:long}/read")]
        [Authorize]
        public async Task<IActionResult> MarkAsRead(long notificationId, CancellationToken cancellationToken)
        {
            await sender.Send(new MarkAsReadCommand(notificationId), cancellationToken);

            return NoContent();
        }

        [HttpPut("read-all")]
        [Authorize]
        public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
        {
            await sender.Send(new MarkAllAsReadCommand(), cancellationToken);

            return NoContent();
        }

        [HttpGet("preferences")]
        [Authorize]
        public async Task<ActionResult<GetMyNotificationPreferencesResponse>> GetMyNotificationPreferences(
            CancellationToken cancellationToken)
        {
            var response = await sender.Send(new GetMyNotificationPreferencesQuery(), cancellationToken);

            return Ok(response);
        }

        [HttpPut("preferences")]
        [Authorize]
        public async Task<IActionResult> UpdateNotificationPreferences(UpdateNotificationPreferencesCommand command,
            CancellationToken cancellationToken)
        {
            await sender.Send(command, cancellationToken);

            return NoContent();
        }
    }
}