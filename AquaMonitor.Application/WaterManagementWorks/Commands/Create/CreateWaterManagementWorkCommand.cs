using AquaMonitor.Contracts.WaterManagementWorks;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.Enum;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.WaterManagementWorks.Commands.Create;

public record CreateWaterManagementWorkCommand(
    string Code,
    string Name,
    string Description,
    string FlowDirection,
    string SourceType
) : IRequest<ErrorOr<WaterManagementWorkIdResponse>>;