using FluentValidation;

namespace AquaMonitor.Application.RiverBasins.Commands.Create;

public class CreateRiverBasinValidator : AbstractValidator<CreateRiverBasinCommand>
{
    public CreateRiverBasinValidator()
    {
        RuleFor(x => x.Code)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);
        
        RuleFor(x => x.Description)
            .MaximumLength(500);
    }
}