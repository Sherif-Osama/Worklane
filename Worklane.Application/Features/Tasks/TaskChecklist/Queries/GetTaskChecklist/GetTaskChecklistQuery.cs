using MediatR;
using Worklane.Application.Abstractions.Caching;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Application.Common.Caching;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskChecklist.Queries.GetTaskChecklist
{
    public sealed record GetTaskChecklistQuery(long TaskId, string? Search = null, bool? IsCompleted = null)
        : IRequest<IReadOnlyCollection<GetTaskChecklistResponse>>, ITaskScopedRequest, ICacheableQuery
    {
        public ProjectRole[] RequiredProjectRoles => [ProjectRole.Owner, ProjectRole.Admin, ProjectRole.Member, ProjectRole.Viewer];

        public string CacheKey => $"worklane:tasks:checklist:{TaskId}:search:{Search?.Trim() ?? string.Empty}:" +
            $"isCompleted:{IsCompleted}";

        public TimeSpan CacheExpiration => TimeSpan.FromMinutes(10);

        public IReadOnlyCollection<string>? Tags => [CacheTags.TaskChecklist(TaskId)];
    }
}