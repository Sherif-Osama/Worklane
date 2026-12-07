using Worklane.Domain.Enums;

namespace Worklane.Application.Features.Projects.Project.Queries.GetProjectByName
{
    public sealed record GetProjectByNameResponse(Guid Id, Guid TeamId, string ProjectName, string TeamName, string? Description,
        ProjectStatus Status, DateOnly? StartDate, DateOnly? DueDate, Guid OwnerUserId, string OwnerName,
        Guid CreatedBy, string CreatorName, int MembersCount, int TasksCount, DateTime CreatedAtUtc, DateTime? UpdatedAtUtc
    );
}