using AquaMonitor.Contracts.WaterUsageReports;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.WaterUsageReports.Queries.GetById;

public record GetWaterUsageReportByIdQuery(Guid? ActiveSubjectId, Guid Id) : IRequest<ErrorOr<WaterUsageReportResponse>>;