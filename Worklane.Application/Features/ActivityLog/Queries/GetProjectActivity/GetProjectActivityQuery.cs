using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.ActivityLog.Queries.GetProjectActivity
{
    public sealed record GetProjectActivityQuery(Guid ProjectId, int Page = 1, int PageSize = 20) : IRequest<GetProjectActivityResponse>, IProjectScopedRequest
    {
        public ProjectRole[] RequiredRoles => [ProjectRole.Owner, ProjectRole.Admin, ProjectRole.Viewer, ProjectRole.Member];
    }
}