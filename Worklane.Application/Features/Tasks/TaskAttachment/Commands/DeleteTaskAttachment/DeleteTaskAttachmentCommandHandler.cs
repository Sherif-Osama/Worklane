using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Abstractions.Storage;
using Worklane.Application.Common.Exceptions.TaskExceptions;

namespace Worklane.Application.Features.Tasks.TaskAttachment.Commands.DeleteTaskAttachment
{
    public sealed class DeleteTaskAttachmentCommandHandler(ITaskRepository taskRepository, IFileStorage fileStorage,
        IUnitOfWork unitOfWork) : IRequestHandler<DeleteTaskAttachmentCommand>
    {
        public async Task Handle(DeleteTaskAttachmentCommand request, CancellationToken cancellationToken)
        {
            var task = await taskRepository.GetByIdWithAttachmentAsync(request.TaskId, request.AttachmentId, cancellationToken);

            if (task is null)
                throw new TaskNotFoundException(request.TaskId);

            var attachment = task.RemoveAttachment(request.AttachmentId);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            await fileStorage.DeleteAsync(attachment.StorageKey, cancellationToken);
        }
    }
}