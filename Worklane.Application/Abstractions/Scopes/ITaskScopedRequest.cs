using Worklane.Domain.Enums;

namespace Worklane.Application.Abstractions.Scopes
{
    public interface ITaskScopedRequest
    {
        long TaskId { get; }
        ProjectRole[] RequiredProjectRoles { get; }
    }
}