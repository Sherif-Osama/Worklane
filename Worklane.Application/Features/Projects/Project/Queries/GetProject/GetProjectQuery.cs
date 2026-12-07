using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.Project.Queries.GetProject
{
    public sealed record GetProjectQuery(Guid ProjectId) : IRequest<GetProjectResponse>, IProjectScopedRequest
    {
        public ProjectRole[] RequiredRoles => [ProjectRole.Owner, ProjectRole.Admin, ProjectRole.Viewer, ProjectRole.Member];
    }
}