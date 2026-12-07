using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.TeamExceptions;

namespace Worklane.Application.Features.Teams.Team.Commands.DeactivateTeam
{
    public sealed class DeactivateTeamCommandHandler(ITeamRepository teamRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<DeactivateTeamCommand>
    {

        public async Task Handle(DeactivateTeamCommand request, CancellationToken cancellationToken)
        {
            var team = await teamRepository.GetByIdAsync(request.TeamId, cancellationToken);

            if (team is null)
                throw new TeamNotFoundException(request.TeamId);

            team.Deactivate();

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}