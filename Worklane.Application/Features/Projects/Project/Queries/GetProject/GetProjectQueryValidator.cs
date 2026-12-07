using FluentValidation;

namespace Worklane.Application.Features.Projects.Project.Queries.GetProject
{
    public sealed class GetProjectQueryValidator : AbstractValidator<GetProjectQuery>
    {
        public GetProjectQueryValidator()
        {
            RuleFor(x => x.ProjectId)
                .NotEmpty()
                .WithMessage("Project ID is required.");
        }
    }
}
