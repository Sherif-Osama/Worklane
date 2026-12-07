namespace Worklane.Application.Common.Caching
{
    public static class CacheTags
    {
        public static string UserPermissions(Guid userId) => $"worklane:permissions:user:{userId:N}";
        public static string TaskChecklist(long taskId) => $"worklane:tasks:checklist:{taskId}";
        public static string AllUserPermissions => "worklane:permissions:all";
        public static string TeamLabels(Guid teamId) => $"worklane:labels:team:{teamId:N}";
        public static string TeamAuthorization(Guid teamId) => $"worklane:auth:team:{teamId:N}";
        public static string ProjectAuthorization(Guid projectId) => $"worklane:auth:project:{projectId:N}";
        public static string UserAuthorization(Guid userId) => $"worklane:auth:user:{userId:N}";
    }
}