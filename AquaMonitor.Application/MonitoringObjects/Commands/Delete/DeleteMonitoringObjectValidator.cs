using FluentValidation;

namespace AquaMonitor.Application.MonitoringObjects.Commands.Delete;

public class DeleteMonitoringObjectValidator : AbstractValidator<DeleteMonitoringObjectCommand>
{
    public DeleteMonitoringObjectValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
    }
}