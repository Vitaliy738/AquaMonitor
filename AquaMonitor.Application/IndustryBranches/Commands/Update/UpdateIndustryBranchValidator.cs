using FluentValidation;

namespace AquaMonitor.Application.IndustryBranches.Update;

public class UpdateIndustryBranchValidator : AbstractValidator<UpdateIndustryBranchCommand>
{
    public UpdateIndustryBranchValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(150);
            
        RuleFor(x => x.Description)
            .MaximumLength(500);
    }
}