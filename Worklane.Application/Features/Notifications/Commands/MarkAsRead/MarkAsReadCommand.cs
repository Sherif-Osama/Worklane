using MediatR;

namespace Worklane.Application.Features.Notifications.Commands.MarkAsRead
{
    public sealed record MarkAsReadCommand(long NotificationId) : IRequest;
}