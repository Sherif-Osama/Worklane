using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.DefaultValues;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.Project.Queries.GetProjects
{
    public sealed record GetProjectsQuery(string? Search, ProjectStatus? Status, int Page = 1, int PageSize = 20)
        : IRequest<GetProjectsResponse>, IRequiresPermission
    {
        public string PermissionCode => PermissionCodes.ManageProjects;
    }
}