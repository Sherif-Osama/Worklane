using MediatR;

namespace Worklane.Application.Features.Notifications.Queries.GetMyNotificationPreferences
{
    public sealed record GetMyNotificationPreferencesQuery : IRequest<GetMyNotificationPreferencesResponse>;
}