using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.AuthorizationExceptions;
using Worklane.Application.Common.Exceptions.TaskExceptions;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskComment.Commands.DeleteTaskComment
{
    public sealed class DeleteTaskCommentCommandHandler(ITaskRepository taskRepository, IUnitOfWork unitOfWork,
        ICurrentUser currentUser, IProjectRepository projectRepository) : IRequestHandler<DeleteTaskCommentCommand>
    {
        public async Task Handle(DeleteTaskCommentCommand request, CancellationToken cancellationToken)
        {
            var task = await taskRepository.GetByIdWithCommentsAndMentionsAsync(request.TaskId, cancellationToken);

            if (task is null)
                throw new TaskNotFoundException(request.TaskId);

            var comment = task.Comments.FirstOrDefault(x => x.Id == request.CommentId)
              ?? throw new CommentNotFoundException();

            var userId = currentUser.UserId!.Value;

            if (comment.AuthorUserId != userId && !await projectRepository.HasActiveRoleAsync(task.ProjectId, userId, [ProjectRole.Owner, ProjectRole.Admin], cancellationToken))
                throw new ForbiddenException("You can only delete your own comments.");

            task.DeleteComment(request.CommentId);

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}