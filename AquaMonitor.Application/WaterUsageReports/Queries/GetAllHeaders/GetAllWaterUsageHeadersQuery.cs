using AquaMonitor.Contracts.WaterUsageReports;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.WaterUsageReports.Queries.GetAllHeaders;

public record GetAllWaterUsageHeadersQuery() : IRequest<ErrorOr<IReadOnlyList<WaterUsageReportHeaderResponse>>>;