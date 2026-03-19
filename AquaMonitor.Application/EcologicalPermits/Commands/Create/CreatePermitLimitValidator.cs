using FluentValidation;

namespace AquaMonitor.Application.EcologicalPermits.Commands.Create;

public class CreatePermitLimitValidator : AbstractValidator<CreatePermitLimitCommand>
{
    public CreatePermitLimitValidator()
    {
        RuleFor(x => x.WaterManagementWorkId).NotEmpty();
        RuleFor(x => x.MonitoringObjectId).NotEmpty();
        RuleFor(x => x.VolumeLimit).GreaterThanOrEqualTo(0);
    }
}