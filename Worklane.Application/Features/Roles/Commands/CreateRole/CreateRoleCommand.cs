using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.DefaultValues;

namespace Worklane.Application.Features.Roles.Commands.CreateRole
{
    public sealed record CreateRoleCommand(string Name, string? Description = null) : IRequest<int>, IRequiresPermission
    {
        public string PermissionCode => PermissionCodes.ManageRoles;
    }
}