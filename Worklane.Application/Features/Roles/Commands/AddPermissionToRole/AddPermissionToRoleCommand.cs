using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.DefaultValues;

namespace Worklane.Application.Features.Roles.Commands.AddPermissionToRole
{
    public sealed record AddPermissionToRoleCommand(int RoleId, int PermissionId) : IRequest, IRequiresPermission
    {
        public string PermissionCode => PermissionCodes.ManageRoles;
    }
}
