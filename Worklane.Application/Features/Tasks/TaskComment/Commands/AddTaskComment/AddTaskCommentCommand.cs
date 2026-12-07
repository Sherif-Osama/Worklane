using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;
namespace Worklane.Application.Features.Tasks.TaskComment.Commands.AddTaskComment
{
    public sealed record AddTaskCommentCommand(long TaskId, string Content, IReadOnlyCollection<Guid>? MentionedUserIds = null)
        : IRequest<long>, ITaskScopedRequest
    {
        public ProjectRole[] RequiredProjectRoles => [ProjectRole.Owner, ProjectRole.Admin, ProjectRole.Member];
    }
}