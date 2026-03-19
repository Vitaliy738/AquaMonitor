using AquaMonitor.Contracts.WaterManagementWorks;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.WaterManagementWorks.Queries.GetById;

public record GetWaterManagementWorkByIdQuery(Guid Id) : IRequest<ErrorOr<WaterManagementWorkResponse>>;