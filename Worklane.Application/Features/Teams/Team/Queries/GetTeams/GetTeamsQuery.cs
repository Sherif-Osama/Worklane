using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.DefaultValues;

namespace Worklane.Application.Features.Teams.Team.Queries.GetTeams
{
    public sealed record GetTeamsQuery(string? Search, bool? IsActive, int Page = 1, int PageSize = 20) : IRequest<GetTeamsResponse>
        , IRequiresPermission
    {
        public string PermissionCode => PermissionCodes.ManageTeams;
    }
}