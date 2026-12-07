using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.DefaultValues;

namespace Worklane.Application.Features.Teams.Team.Queries.GetTeamByName
{
    public sealed record GetTeamByNameQuery(string Name) : IRequest<GetTeamByNameResponse>, IRequiresPermission
    {
        public string PermissionCode => PermissionCodes.ManageTeams;
    }
}