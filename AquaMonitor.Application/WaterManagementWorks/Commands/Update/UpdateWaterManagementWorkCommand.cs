using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.Enum;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.WaterManagementWorks.Commands.Update;

public record UpdateWaterManagementWorkCommand(
    Guid Id,
    string Name,
    string Description
) : IRequest<ErrorOr<Success>>;