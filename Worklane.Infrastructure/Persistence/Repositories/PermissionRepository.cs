using Microsoft.EntityFrameworkCore;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Domain.Entities;

namespace Worklane.Infrastructure.Persistence.Repositories
{
    public sealed class PermissionRepository(WorklaneDbContext context) : IPermissionRepository
    {
        public async Task<Permission?> GetByIdAsync(int permissionId, CancellationToken cancellationToken)
        {
            return await context.Permissions.FindAsync([permissionId], cancellationToken);
        }
    }
}
