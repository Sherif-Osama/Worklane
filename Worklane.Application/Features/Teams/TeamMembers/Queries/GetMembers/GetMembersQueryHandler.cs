using MediatR;
using Microsoft.EntityFrameworkCore;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.TeamExceptions;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Teams.TeamMembers.Queries.GetMembers
{
    public sealed class GetMembersQueryHandler(IApplicationDbContext context)
        : IRequestHandler<GetMembersQuery, GetMembersResponse>
    {
        public async Task<GetMembersResponse> Handle(GetMembersQuery request, CancellationToken cancellationToken)
        {
            var teamExists = await context.Teams.
                AnyAsync(x => x.Id == request.TeamId && x.DeletedAtUtc == null, cancellationToken);

            if (!teamExists)
                throw new TeamNotFoundException(request.TeamId);

            var membersQuery = context.TeamMembers.AsNoTracking().Where(x => x.TeamId == request.TeamId
            && x.Status == (request.MemberStatus ?? TeamMemberStatus.Active));

            var totalCount = await membersQuery.CountAsync(cancellationToken);

            var items = await membersQuery.OrderBy(x => x.JoinedAtUtc).Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize).Select(x => new TeamMemberItem(x.Id, x.UserId, x.User.DisplayName,
                x.User.Email, x.TeamRole, x.Status, x.JoinedAtUtc)).ToListAsync(cancellationToken);

            return new GetMembersResponse(items, request.Page, request.PageSize, totalCount);
        }
    }
}