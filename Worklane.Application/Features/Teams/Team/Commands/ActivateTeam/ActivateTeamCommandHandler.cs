using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.TeamExceptions;

namespace Worklane.Application.Features.Teams.Team.Commands.ActivateTeam
{
    public sealed class ActivateTeamCommandHandler(ITeamRepository teamRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<ActivateTeamCommand>
    {
        public async Task Handle(ActivateTeamCommand request, CancellationToken cancellationToken)
        {
            var team = await teamRepository.GetByIdAsync(request.TeamId, cancellationToken);

            if (team is null)
                throw new TeamNotFoundException(request.TeamId);

            team.Activate();

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}