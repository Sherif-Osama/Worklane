using FluentValidation;

namespace Worklane.Application.Features.Teams.Team.Commands.DeactivateTeam
{
    public sealed class DeactivateTeamValidator : AbstractValidator<DeactivateTeamCommand>
    {
        public DeactivateTeamValidator()
        {
            RuleFor(C => C.TeamId)
                .NotEmpty()
                .WithMessage("Team ID is required.");
        }
    }
}
