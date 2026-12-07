using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.TeamExceptions;

namespace Worklane.Application.Features.Teams.Team.Commands.SoftDeleteTeam
{
    public sealed class SoftDeleteTeamCommandHandler(ITeamRepository teamRepository, IUnitOfWork unitOfWork,
        IProjectRepository projectRepository) : IRequestHandler<SoftDeleteTeamCommand>
    {
        public async Task Handle(SoftDeleteTeamCommand request, CancellationToken cancellationToken)
        {
            var team = await teamRepository.GetByIdAsync(request.TeamId, cancellationToken);

            if (team is null)
                throw new TeamNotFoundException(request.TeamId);

            var hasActiveProjects = await projectRepository.HasActiveProjectsInTeamAsync(request.TeamId, cancellationToken);

            if (hasActiveProjects)
                throw new TeamHasActiveProjectsException(request.TeamId);

            team.SoftDelete();

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
