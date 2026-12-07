using FluentValidation;

namespace Worklane.Application.Features.Teams.Team.Commands.ActivateTeam
{
    public sealed class ActivateTeamValidator : AbstractValidator<ActivateTeamCommand>
    {
        public ActivateTeamValidator()
        {
            RuleFor(C => C.TeamId)
                .NotEmpty()
                .WithMessage("Team ID is required.");
        }
    }
}
