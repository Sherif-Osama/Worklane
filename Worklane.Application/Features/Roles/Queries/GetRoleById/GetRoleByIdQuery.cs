using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.DefaultValues;

namespace Worklane.Application.Features.Roles.Queries.GetRoleById
{
    public sealed record GetRoleByIdQuery(int RoleId) : IRequest<GetRoleByIdResponse>, IRequiresPermission
    {
        public string PermissionCode => PermissionCodes.ManageRoles;
    }
}
