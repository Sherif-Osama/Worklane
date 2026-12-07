using MediatR;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.Caching;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Labels.Queries.GetLabels
{
    public sealed record GetLabelsQuery(Guid TeamId, string? Search, int Page = 1, int PageSize = 20)
        : IRequest<GetLabelsResponse>, ITeamScopedRequest, ICacheableQuery
    {
        public TeamRole[] RequiredRoles => [TeamRole.Owner, TeamRole.Admin, TeamRole.Member, TeamRole.Viewer];

        public string CacheKey => $"worklane:labels:team:{TeamId:N}:search:{Search?.Trim() ?? string.Empty}:" +
            $"page:{Page}:pageSize:{PageSize}";

        public TimeSpan CacheExpiration => TimeSpan.FromMinutes(30);

        public IReadOnlyCollection<string>? Tags => [CacheTags.TeamLabels(TeamId)];
    }
}
