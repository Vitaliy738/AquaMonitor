using FluentValidation;

namespace AquaMonitor.Application.EcologicalPermits.Commands.Create;

public class CreateEcologicalPermitValidator : AbstractValidator<CreateEcologicalPermitCommand>
{
    public CreateEcologicalPermitValidator()
    {
        RuleFor(x => x.PermitNumber).NotEmpty().MaximumLength(50);
        RuleFor(x => x.IssuingAuthority).NotEmpty().MaximumLength(200);
        RuleFor(x => x.MonitoringSubjectId).NotEmpty();

        RuleFor(x => x.IssueDate).NotEmpty();

        RuleFor(x => x.ExpirationDate)
            .GreaterThan(x => x.IssueDate)
            .WithMessage("Expiration date must be after issue date.");

        RuleForEach(x => x.Limits).SetValidator(new CreatePermitLimitValidator());
    }
}