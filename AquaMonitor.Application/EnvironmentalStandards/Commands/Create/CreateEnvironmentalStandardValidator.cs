using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Enum;
using FluentValidation;

namespace AquaMonitor.Application.EnvironmentalStandards.Commands.Create;

public class CreateEnvironmentalStandardValidator : AbstractValidator<CreateEnvironmentalStandardCommand>
{
    public CreateEnvironmentalStandardValidator()
    {
        RuleFor(x => x.PollutantId).NotEmpty();
        
        RuleFor(x => x.WaterMacroCategory)
            .IsInEnum()
            .IsEnumName(typeof(WaterMacroCategory), caseSensitive: true)
            .WithMessage("Provided water macro category is invalid.");
        
        RuleFor(x => x.RegulatoryDocument).NotEmpty().MaximumLength(500);
        
        RuleFor(x => x.ValidFrom).NotEmpty();
        
        RuleFor(x => x.ValidTo)
            .GreaterThan(x => x.ValidFrom)
            .When(x => x.ValidTo.HasValue)
            .WithMessage("End date must be greater than start date.");

        RuleFor(x => x.PnecLimit)
            .GreaterThanOrEqualTo(0)
            .When(x => x.PnecLimit.HasValue);

        RuleFor(x => x.AnnualAverageLimit)
            .GreaterThanOrEqualTo(0)
            .When(x => x.AnnualAverageLimit.HasValue);
            
        RuleFor(x => x.MaxAllowableConcentration)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MaxAllowableConcentration.HasValue);

        RuleFor(x => x.BiotaLimit)
            .GreaterThanOrEqualTo(0)
            .When(x => x.BiotaLimit.HasValue);
    }
}