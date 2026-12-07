using FluentValidation;

namespace Worklane.Application.Features.Teams.Team.Queries.GetTeam
{
    public sealed class GetTeamQueryValidator : AbstractValidator<GetTeamQuery>
    {
        public GetTeamQueryValidator()
        {
            RuleFor(C => C.TeamId)
                .NotEmpty()
                .WithMessage("Team ID is required.");
        }
    }
}
