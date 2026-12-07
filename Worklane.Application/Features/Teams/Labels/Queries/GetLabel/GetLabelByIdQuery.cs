using MediatR;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.Caching;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Labels.Queries.GetLabel
{
    public sealed record GetLabelByIdQuery(Guid TeamId, long LabelId) : IRequest<GetLabelByIdResponse>, ITeamScopedRequest,
        ICacheableQuery
    {
        public TeamRole[] RequiredRoles => [TeamRole.Owner, TeamRole.Admin, TeamRole.Member, TeamRole.Viewer];

        public string CacheKey => $"worklane:labels:team:{TeamId:N}:label:{LabelId}";

        public TimeSpan CacheExpiration => TimeSpan.FromMinutes(30);

        public IReadOnlyCollection<string>? Tags => [CacheTags.TeamLabels(TeamId)];
    }
}