using AquaMonitor.Application.EcologicalPermits.Commands.Create;
using FluentValidation;

namespace AquaMonitor.Application.EcologicalPermits.Commands.Update;

public class UpdateEcologicalPermitValidator : AbstractValidator<UpdateEcologicalPermitCommand>
{
    public UpdateEcologicalPermitValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.PermitNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.IssuingAuthority).NotEmpty().MaximumLength(200);

        RuleFor(x => x.ExpirationDate)
            .GreaterThan(x => x.IssueDate);

        RuleForEach(x => x.Limits).SetValidator(new CreatePermitLimitValidator());
    }
}