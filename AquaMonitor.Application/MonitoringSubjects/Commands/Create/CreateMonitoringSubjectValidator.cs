using FluentValidation;

namespace AquaMonitor.Application.MonitoringSubjects.Commands.Create;

public class CreateMonitoringSubjectValidator : AbstractValidator<CreateMonitoringSubjectCommand>
{
    public CreateMonitoringSubjectValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.EdrpouCode)
            .NotEmpty()
            .Matches(@"^\d{8}$|^\d{10}$").WithMessage("EDRPOU must be 8 or 10 digits.");
        
        RuleFor(x => x.KatottgCode)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.ContactEmail)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.IndustryBranchId).NotEmpty();
    }
}