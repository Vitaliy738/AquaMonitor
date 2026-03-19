using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.Enum;
using FluentValidation;

namespace AquaMonitor.Application.WaterManagementWorks.Commands.Create;

public class CreateWaterManagementWorkValidator : AbstractValidator<CreateWaterManagementWorkCommand>
{
    public CreateWaterManagementWorkValidator()
    {
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Description).MaximumLength(1000);
        
        RuleFor(x => x.FlowDirection)
            .NotEmpty()
            .IsEnumName(typeof(FlowDirection), caseSensitive: true)
            .WithMessage("Provided flow direction is invalid.");

        RuleFor(x => x.SourceType)
            .NotEmpty()
            .IsEnumName(typeof(SourceType), caseSensitive: true)
            .WithMessage("Provided source type is invalid.");
    }
}