using Worklane.Domain.Enums;

namespace Worklane.Application.Abstractions.Scopes
{
    public interface ITeamScopedRequest
    {
        Guid TeamId { get; }

        TeamRole[] RequiredRoles { get; }
    }
}