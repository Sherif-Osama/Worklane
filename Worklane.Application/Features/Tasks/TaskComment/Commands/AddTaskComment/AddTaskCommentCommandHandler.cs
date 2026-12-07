using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.ProjectExceptions;
using Worklane.Application.Common.Exceptions.TaskExceptions;

namespace Worklane.Application.Features.Tasks.TaskComment.Commands.AddTaskComment
{
    public sealed class AddTaskCommentCommandHandler(ITaskRepository taskRepository, ICurrentUser currentUser, IUnitOfWork unitOfWork,
        IProjectRepository projectRepository) : IRequestHandler<AddTaskCommentCommand, long>
    {
        public async Task<long> Handle(AddTaskCommentCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var task = await taskRepository.GetByIdAsync(request.TaskId, cancellationToken);

            if (task is null)
                throw new TaskNotFoundException(request.TaskId);

            var mentionedUserIds = request.MentionedUserIds?.Distinct().Where(id => id != currentUser.UserId.Value).ToArray();

            if (mentionedUserIds is not null)
            {
                foreach (var userId in mentionedUserIds)
                {
                    var isActiveMember = await projectRepository.IsActiveMemberAsync(task.ProjectId, userId, cancellationToken);

                    if (!isActiveMember)
                        throw new UserNotMemberOfProjectException(userId, task.ProjectId);
                }
            }

            var comment = task.AddComment(currentUser.UserId.Value, request.Content, request.MentionedUserIds);

            await unitOfWork.SaveChangesAsync(cancellationToken);

            return comment.Id;
        }
    }
}