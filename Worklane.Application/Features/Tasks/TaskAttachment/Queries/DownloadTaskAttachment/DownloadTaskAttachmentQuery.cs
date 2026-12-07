using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskAttachment.Queries.DownloadTaskAttachment
{
    public sealed record DownloadTaskAttachmentQuery(long TaskId, long AttachmentId)
        : IRequest<DownloadTaskAttachmentResponse>, ITaskScopedRequest
    {
        public ProjectRole[] RequiredProjectRoles => [ProjectRole.Owner, ProjectRole.Admin, ProjectRole.Member, ProjectRole.Viewer];
    }
}