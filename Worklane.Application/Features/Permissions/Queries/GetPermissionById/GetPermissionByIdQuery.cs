using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.DefaultValues;

namespace Worklane.Application.Features.Permissions.Queries.GetPermissionById
{
    public sealed record GetPermissionByIdQuery(int PermissionId) : IRequest<GetPermissionByIdResponse>, IRequiresPermission
    {
        public string PermissionCode => PermissionCodes.ManageRoles;
    }
}
