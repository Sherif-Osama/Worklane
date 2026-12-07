using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Tasks.TaskAttachment.Commands.AddTaskAttachment
{
    public sealed record AddTaskAttachmentCommand(long TaskId, string FileName, string ContentType, long SizeBytes, Stream Content)
        : IRequest<long>, ITaskScopedRequest
    {
        public ProjectRole[] RequiredProjectRoles => [ProjectRole.Owner, ProjectRole.Member, ProjectRole.Admin];
    }
}