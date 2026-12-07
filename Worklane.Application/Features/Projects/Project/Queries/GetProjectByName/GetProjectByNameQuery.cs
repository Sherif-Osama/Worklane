using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.DefaultValues;

namespace Worklane.Application.Features.Projects.Project.Queries.GetProjectByName
{
    public sealed record GetProjectByNameQuery(string Name) : IRequest<GetProjectByNameResponse>, IRequiresPermission
    {
        public string PermissionCode => PermissionCodes.ManageProjects;
    }
}