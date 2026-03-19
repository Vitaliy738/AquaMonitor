using FluentValidation;

namespace AquaMonitor.Application.EnvironmentalStandards.Commands.Update;

public class UpdateEnvironmentalStandardValidator : AbstractValidator<UpdateEnvironmentalStandardCommand>
{
    public UpdateEnvironmentalStandardValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.RegulatoryDocument).NotEmpty();
        RuleFor(x => x.ValidFrom).NotEmpty();

        RuleFor(x => x.ValidTo)
            .GreaterThan(x => x.ValidFrom)
            .When(x => x.ValidTo.HasValue);

        RuleFor(x => x.AnnualAverageLimit).GreaterThanOrEqualTo(0);
        RuleFor(x => x.MaxAllowableConcentration).GreaterThanOrEqualTo(0);
    }
}