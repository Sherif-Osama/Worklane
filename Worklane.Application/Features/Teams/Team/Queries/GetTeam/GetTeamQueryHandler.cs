using MediatR;
using Microsoft.EntityFrameworkCore;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.TeamExceptions;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.Team.Queries.GetTeam
{
    public sealed class GetTeamQueryHandler(IApplicationDbContext context)
        : IRequestHandler<GetTeamQuery, GetTeamResponse>
    {
        public async Task<GetTeamResponse> Handle(GetTeamQuery request, CancellationToken cancellationToken)
        {
            var team = await context.Teams.AsNoTracking().Where(x => x.Id == request.TeamId && x.DeletedAtUtc == null)
              .Select(x => new GetTeamResponse(x.Id, x.Name, x.Description, x.IsActive, x.OwnerUserId,
              x.Owner.DisplayName, x.CreatedBy, x.Creator.DisplayName,
              x.Members.Count(m => TeamMemberStatuses.Occupied.Contains(m.Status)),
              x.Projects.Count(p => p.DeletedAtUtc == null), x.CreatedAtUtc, x.UpdatedAtUtc)).FirstOrDefaultAsync(cancellationToken);

            if (team is null)
                throw new TeamNotFoundException(request.TeamId);

            return team;
        }
    }
}