using MediatR;

namespace Worklane.Application.Features.Projects.Project.Commands.TransferProjectOwnership
{
    public sealed record TransferProjectOwnershipCommand(Guid ProjectId, Guid NewOwnerUserId) : IRequest;
}