using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.WaterManagementWorks;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.WaterManagementWorks.Queries.GetAll;

public class GetAllWaterManagementWorkQueryHandler
    : IRequestHandler<GetAllWaterManagementWorkQuery, ErrorOr<IReadOnlyList<WaterManagementWorkResponse>>>
{
    private readonly IApplicationDbContext _context;

    public GetAllWaterManagementWorkQueryHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<IReadOnlyList<WaterManagementWorkResponse>>> Handle(GetAllWaterManagementWorkQuery request, CancellationToken cancellationToken)
    {
        var response = await _context.WaterManagementWorks
            .AsNoTracking()
            .Select(w => new WaterManagementWorkResponse(
                w.Id.Value,
                w.Code.Value,
                w.Name,
                w.Description,
                w.FlowDirection.ToString(),
                w.SourceType.ToString()
            ))
            .ToListAsync(cancellationToken);

        return response;
    }
}