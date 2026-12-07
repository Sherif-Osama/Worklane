using Worklane.Domain.Entities;

namespace Worklane.Application.Abstractions.Persistence
{
    public interface IPermissionRepository
    {
        Task<Permission?> GetByIdAsync(int permissionId, CancellationToken cancellationToken);
    }
}
