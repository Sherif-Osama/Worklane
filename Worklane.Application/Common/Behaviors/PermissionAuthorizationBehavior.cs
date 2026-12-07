using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Abstractions.Security;
using Worklane.Application.Common.Exceptions.AuthorizationExceptions;

namespace Worklane.Application.Common.Behaviors
{
    public sealed class PermissionAuthorizationBehavior<TRequest, TResponse>(ICurrentUser currentUser, IPermissionService permissionService) : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequiresPermission
    {
        public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
        {
            if (!currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            var hasPermission = await permissionService.HasPermissionAsync(currentUser.UserId.Value, request.PermissionCode, cancellationToken);

            if (!hasPermission)
                throw new ForbiddenException("You do not have permission to perform this action.");

            return await next();
        }
    }
}