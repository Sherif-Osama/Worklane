using Worklane.Domain.Enums;

namespace Worklane.Application.Abstractions.Scopes
{
    public interface IProjectScopedRequest
    {
        Guid ProjectId { get; }
        ProjectRole[] RequiredRoles { get; }
    }
}