using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.Exceptions.AuthorizationExceptions;
using Worklane.Application.Common.Exceptions.TaskExceptions;

namespace Worklane.Application.Common.Behaviors
{
    public sealed class TaskAuthorizationBehavior<TRequest, TResponse>(ITaskRepository taskRepository, ICurrentUser currentUser)
        : IPipelineBehavior<TRequest, TResponse> where TRequest : ITaskScopedRequest
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var authInfo = await taskRepository.GetAuthorizationInfoAsync(request.TaskId, currentUser.UserId.Value,
                request.RequiredProjectRoles, cancellationToken);

            if (authInfo is null)
                throw new TaskNotFoundException(request.TaskId);

            if (!authInfo.HasProjectRole && !authInfo.IsTeamOwner)
                throw new ForbiddenException("You do not have permission to perform this action on this project.");

            return await next();
        }
    }
}