using AquaMonitor.Contracts.WaterQualityProtocols;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.WaterQualityProtocols.Queries.GetById;

public record GetWaterQualityProtocolByIdQuery(Guid Id) : IRequest<ErrorOr<WaterQualityProtocolResponse>>;