using FluentValidation;

namespace AquaMonitor.Application.Pollutants.Commands.Create;

public class CreatePollutantValidator : AbstractValidator<CreatePollutantCommand>
{
    public CreatePollutantValidator()
    {
        RuleFor(x => x.StateCode)
            .NotEmpty()
            .MaximumLength(50);
        
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.CasNumber)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.EuNumber)
            .MaximumLength(20);

        RuleFor(x => x.Description)
            .MaximumLength(1000);
    }
}