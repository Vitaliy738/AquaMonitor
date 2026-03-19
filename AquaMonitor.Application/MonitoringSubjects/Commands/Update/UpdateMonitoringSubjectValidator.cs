using FluentValidation;

namespace AquaMonitor.Application.MonitoringSubjects.Commands.Update;

public class UpdateMonitoringSubjectValidator : AbstractValidator<UpdateMonitoringSubjectCommand>
{
    public UpdateMonitoringSubjectValidator()
    {
        RuleFor(x => x.Id).NotEmpty();

        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.KatottgCode)
            .NotEmpty()
            .MaximumLength(20);

        RuleFor(x => x.ContactEmail).NotEmpty().EmailAddress();
        
        RuleFor(x => x.Address).NotEmpty().MaximumLength(500);
        
        RuleFor(x => x.IndustryBranchId).NotEmpty();
    }
}