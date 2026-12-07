using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskComment.Commands.EditTaskComment
{
    public sealed record EditTaskCommentCommand(long TaskId, long CommentId, string Content, IReadOnlyCollection<Guid>? MentionedUserIds = null) : IRequest, ITaskScopedRequest
    {
        public ProjectRole[] RequiredProjectRoles => [ProjectRole.Owner, ProjectRole.Admin, ProjectRole.Member];
    }
}