using AquaMonitor.Contracts.WaterUsageReports;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.WaterUsageReports.Queries.GetMy;

public record GetMyWaterUsageReportHeadersQuery(Guid SubjectId) : IRequest<ErrorOr<IReadOnlyList<WaterUsageReportHeaderResponse>>>;