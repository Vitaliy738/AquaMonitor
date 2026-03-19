using FluentValidation;

namespace AquaMonitor.Application.WaterManagementWorks.Commands.Update;

public class UpdateWaterManagementWorkValidator : AbstractValidator<UpdateWaterManagementWorkCommand>
{
    public UpdateWaterManagementWorkValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();
            
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);
            
        RuleFor(x => x.Description)
            .MaximumLength(1000);
    }
}