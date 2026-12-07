using MediatR;
using Worklane.Application.Abstractions.Scopes;

namespace Worklane.Application.Features.Teams.Team.Commands.CreateTeam
{
    public sealed record CreateTeamCommand(string Name, string? Description) : IRequest<Guid>, IRequiresConfirmedEmail;
}