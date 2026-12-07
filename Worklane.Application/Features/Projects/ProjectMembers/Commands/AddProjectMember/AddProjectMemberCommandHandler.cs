using MediatR;
using Worklane.Application.Abstractions.Authentication;
using Worklane.Application.Abstractions.Persistence;
using Worklane.Application.Common.Exceptions.AuthorizationExceptions;
using Worklane.Application.Common.Exceptions.ProjectExceptions;
using Worklane.Application.Common.Exceptions.UserExceptions;
using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.ProjectMembers.Commands.AddProjectMember
{
    public sealed class AddProjectMemberCommandHandler(ICurrentUser currentUser, IProjectRepository projectRepository,
        IUserRepository userRepository, ITeamRepository teamRepository, IUnitOfWork unitOfWork)
        : IRequestHandler<AddProjectMemberCommand, long>
    {
        public async Task<long> Handle(AddProjectMemberCommand request, CancellationToken cancellationToken)
        {
            if (!currentUser.IsAuthenticated || !currentUser.UserId.HasValue)
                throw new UnauthorizedAccessException("User is not authenticated.");

            Domain.Entities.ProjectMember? member = null;

            await unitOfWork.ExecuteInSerializableTransactionAsync(async ct =>
             {
                 var project = await projectRepository.GetByIdWithMembersAsync(request.ProjectId, cancellationToken);

                 if (project is null)
                     throw new ProjectNotFoundException(request.ProjectId);

                 var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);

                 if (user is null || !user.IsActive)
                     throw new UserNotFoundException(request.UserId);

                 var isActiveTeamMember = await teamRepository.HasActiveRoleAsync(project.TeamId, request.UserId,
                     [TeamRole.Owner, TeamRole.Admin, TeamRole.Member, TeamRole.Viewer], cancellationToken);

                 if (!isActiveTeamMember)
                     throw new ForbiddenException("Only active team members can be added to a project.");

                 member = project.AddMember(request.UserId, request.ProjectRole, currentUser.UserId!.Value);

             }, cancellationToken);

            return member?.Id ?? default;
        }
    }
}