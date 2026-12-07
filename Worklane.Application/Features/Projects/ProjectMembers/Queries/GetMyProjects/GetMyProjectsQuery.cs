using MediatR;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.ProjectMembers.Queries.GetMyProjects
{
    public sealed record GetMyProjectsQuery(string? Search, ProjectRole? Role, ProjectStatus? Status, int Page = 1,
        int PageSize = 20) : IRequest<GetMyProjectsResponse>;
}