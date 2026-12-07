using MediatR;
using Worklane.Application.Abstractions.Scopes;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.Project.Commands.CreateProject
{
    public sealed record CreateProjectCommand(Guid TeamId, string Name, string? Description = null,
        DateOnly? StartDate = null, DateOnly? DueDate = null) : IRequest<Guid>, ITeamScopedRequest
    {
        public TeamRole[] RequiredRoles => [TeamRole.Owner];
    }
}