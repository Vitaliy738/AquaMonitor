using AquaMonitor.Application.IndustryBranches.Create;
using FluentValidation;

namespace AquaMonitor.Application.IndustryBranches.Commands.Create;

public class CreateIndustryBranchValidator : AbstractValidator<CreateIndustryBranchCommand>
{
    public CreateIndustryBranchValidator()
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