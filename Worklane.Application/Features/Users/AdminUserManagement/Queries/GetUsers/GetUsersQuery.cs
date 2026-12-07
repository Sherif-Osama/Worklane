using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.DefaultValues;

namespace Worklane.Application.Features.Users.AdminUserManagement.Queries.GetUsers
{
    public sealed record GetUsersQuery(string? Search, bool? IsActive, bool? IsEmailConfirmed, int Page = 1, int PageSize = 20)
        : IRequest<GetUsersResponse>, IRequiresPermission
    {
        public string PermissionCode => PermissionCodes.ManageUsers;
    }
}