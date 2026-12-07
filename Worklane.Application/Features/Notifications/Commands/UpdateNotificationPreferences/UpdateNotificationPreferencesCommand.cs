using MediatR;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Notifications.Commands.UpdateNotificationPreferences
{
    public sealed record UpdateNotificationPreferencesCommand(IReadOnlyCollection<NotificationPreferenceItem> Preferences)
        : IRequest;

    public sealed record NotificationPreferenceItem(NotificationType NotificationType, bool IsEnabled);
}