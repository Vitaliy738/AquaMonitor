using AquaMonitor.Contracts.WaterQualityProtocols;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.WaterQualityProtocols.Queries.GetAllHeaders;

public record GetAllWaterQualityProtocolHeadersQuery() : IRequest<ErrorOr<IReadOnlyList<WaterQualityProtocolHeadersResponse>>>;