using FluentValidation;

namespace AquaMonitor.Application.MonitoringObjects.Commands.Update;

public class UpdateMonitoringObjectValidator : AbstractValidator<UpdateMonitoringObjectCommand>
{
    public UpdateMonitoringObjectValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);
            
        RuleFor(x => x.Description)
            .MaximumLength(1000);
            
        RuleFor(x => x.SurfaceAreaKm2).GreaterThan(0);
    }
}