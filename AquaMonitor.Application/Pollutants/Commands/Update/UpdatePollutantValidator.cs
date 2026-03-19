using FluentValidation;

namespace AquaMonitor.Application.Pollutants.Commands.Update;

public class UpdatePollutantValidator : AbstractValidator<UpdatePollutantCommand>
{
    public UpdatePollutantValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(1000);
    }
}