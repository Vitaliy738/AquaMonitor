using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.WaterManagementWorks;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.WaterManagementWorks.Queries.GetById;

public class GetWaterManagementWorkByIdHandler
    : IRequestHandler<GetWaterManagementWorkByIdQuery, ErrorOr<WaterManagementWorkResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetWaterManagementWorkByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<WaterManagementWorkResponse>> Handle(GetWaterManagementWorkByIdQuery request, CancellationToken cancellationToken)
    {
        var workId = WaterManagementWorkId.Create(request.Id);

        var response = await _context.WaterManagementWorks
            .AsNoTracking()
            .Where(w => w.Id == workId)
            .Select(w => new WaterManagementWorkResponse(
                w.Id.Value,
                w.Code.Value,
                w.Name,
                w.Description,
                w.FlowDirection.ToString(),
                w.SourceType.ToString()
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (response is null)
        {
            return Error.NotFound(
                code: "WaterManagementWork.NotFound",
                description: "Water management work not found.");
        }

        return response;
    }
}