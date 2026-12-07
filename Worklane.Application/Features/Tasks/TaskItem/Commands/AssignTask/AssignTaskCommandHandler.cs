using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.ProjectExceptions;
using Worklane.Application.Common.Exceptions.TaskExceptions;

namespace Worklane.Application.Features.Tasks.TaskItem.Commands.AssignTask
{
    public sealed class AssignTaskCommandHandler(ITaskRepository taskRepository, IProjectRepository projectRepository,
        ICurrentUser currentUser, IUnitOfWork unitOfWork) : IRequestHandler<AssignTaskCommand>
    {
        public async Task Handle(AssignTaskCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            await unitOfWork.ExecuteInSerializableTransactionAsync(async ct =>
            {
                var task = await taskRepository.GetByIdAsync(request.TaskId, ct);

                if (task is null)
                    throw new TaskNotFoundException(request.TaskId);

                var isActiveMember = await projectRepository.IsActiveMemberAsync(task.ProjectId, request.UserId, ct);

                if (!isActiveMember)
                    throw new UserNotMemberOfProjectException(request.UserId, task.ProjectId);

                task.Assign(request.UserId, currentUser.UserId.Value);

            }, cancellationToken);
        }
    }
}