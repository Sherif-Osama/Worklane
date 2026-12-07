using Microsoft.EntityFrameworkCore;
using Worklane.Domain.Enums;
using Worklane.Infrastructure.Persistence;

namespace Worklane.Infrastructure.BackgroundJobs.InvitationExpiration
{
    public sealed class InvitationExpirationService(WorklaneDbContext context)
    {
        public async Task ExpireAsync(CancellationToken cancellationToken)
        {
            var invitations = await context.TeamInvitations.Where(x => x.Status == TeamInvitationStatus.Pending
            && x.ExpiresAtUtc <= DateTime.UtcNow).ToListAsync(cancellationToken);

            foreach (var invitation in invitations)
            {
                invitation.MarkExpired();
            }

            await context.SaveChangesAsync(cancellationToken);
        }
    }
}