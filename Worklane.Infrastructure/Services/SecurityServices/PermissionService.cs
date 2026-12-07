using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Abstractions.Security;
using Worklane.Application.Common.Caching;

namespace Worklane.Infrastructure.Services.SecurityServices
{
    public sealed class PermissionService(IUserRepository userRepository, ICacheService cacheService) : IPermissionService
    {
        private static readonly TimeSpan CacheExpiration = TimeSpan.FromMinutes(20);

        public async Task<bool> HasPermissionAsync(Guid userId, string permissionCode, CancellationToken cancellationToken)
        {
            var permissions = await cacheService.GetOrCreateAsync(GetCacheKey(userId),
                ct => userRepository.GetPermissionCodesAsync(userId, ct), CacheExpiration,
                [CacheTags.UserPermissions(userId), CacheTags.AllUserPermissions], cancellationToken);

            return permissions?.Contains(permissionCode, StringComparer.OrdinalIgnoreCase) == true;
        }

        public Task InvalidateUserPermissionsAsync(Guid userId, CancellationToken cancellationToken)
        {
            return cacheService.RemoveByTagAsync(CacheTags.UserPermissions(userId), cancellationToken);
        }

        private static string GetCacheKey(Guid userId) => $"worklane:permissions:user:{userId:N}:codes";
    }
}