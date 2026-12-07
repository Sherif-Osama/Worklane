using MediatR;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.ProjectExceptions;

namespace Worklane.Application.Features.Projects.Project.Commands.ChangeProjectStatus
{
    public sealed class ChangeProjectStatusCommandHandler(IProjectRepository projectRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<ChangeProjectStatusCommand>
    {
        public async Task Handle(ChangeProjectStatusCommand request, CancellationToken cancellationToken)
        {
            var project = await projectRepository.GetByIdAsync(request.ProjectId, cancellationToken);

            if (project is null)
                throw new ProjectNotFoundException(request.ProjectId);

            project.ChangeStatus(request.Status);

            await unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}