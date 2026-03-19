using AquaMonitor.Contracts.WaterManagementWorks;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.WaterManagementWorks.Queries.GetAll;

public record GetAllWaterManagementWorkQuery() : IRequest<ErrorOr<IReadOnlyList<WaterManagementWorkResponse>>>;