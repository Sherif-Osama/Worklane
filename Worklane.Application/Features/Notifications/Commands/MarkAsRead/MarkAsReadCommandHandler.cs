using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.NotificationExceptions;

namespace Worklane.Application.Features.Notifications.Commands.MarkAsRead
{
    public sealed class MarkAsReadCommandHandler(INotificationRepository notificationRepository, ICurrentUser currentUser,
        IUnitOfWork unitOfWork) : IRequestHandler<MarkAsReadCommand>
    {
        public async Task Handle(MarkAsReadCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var notification = await notificationRepository.GetByIdAsync(request.NotificationId, cancellationToken);

            if (notification is null || notification.RecipientUserId != currentUser.UserId.Value)
                throw new NotificationNotFoundException(request.NotificationId);

            notification.MarkAsRead();

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}