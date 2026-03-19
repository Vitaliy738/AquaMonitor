using FluentValidation;

namespace AquaMonitor.Application.MonitoringObjects.Commands.Create;

public class CreateMonitoringObjectValidator : AbstractValidator<CreateMonitoringObjectCommand>
{
    public CreateMonitoringObjectValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(200);
        
        RuleFor(x => x.Description)
            .MaximumLength(1000);

        RuleFor(x => x.StationCode)
            .NotEmpty()
            .MaximumLength(50);        
        
        RuleFor(x => x.KatottgCode)
            .NotEmpty()
            .MaximumLength(20);
            
        RuleFor(x => x.RiverBasinId)
            .NotEmpty();

        RuleFor(x => x.WaterObjectType)
            .IsInEnum();

        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        
        RuleFor(x => x.SurfaceAreaKm2).GreaterThan(0);
    }
}