using FluentValidation;

namespace AquaMonitor.Application.RiverBasins.Commands.Update;

public class UpdateRiverBasinValidator : AbstractValidator<UpdateRiverBasinCommand>
{
    public UpdateRiverBasinValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);
        
        RuleFor(x => x.Description)
            .MaximumLength(500);
    }
}