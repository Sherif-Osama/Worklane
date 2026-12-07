using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.DefaultValues;

namespace Worklane.Application.Features.Users.AdminUserManagement.Queries.GetUserByEmail
{
    public sealed record GetUserByEmailQuery(string Email) : IRequest<GetUserByEmailResponse>, IRequiresPermission
    {
        public string PermissionCode => PermissionCodes.ManageUsers;
    }
}