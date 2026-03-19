using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.Pollutants;
using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.Pollutants.Queries.GetById;

public class GetPollutantByIdHandler
    : IRequestHandler<GetPollutantByIdQuery, ErrorOr<PollutantResponse>>
{
    private readonly IApplicationDbContext _context;

    public GetPollutantByIdHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<PollutantResponse>> Handle(GetPollutantByIdQuery request, CancellationToken cancellationToken)
    {
        var pollutantId = PollutantId.Create(request.Id);

        var response = await _context.Pollutants
            .AsNoTracking()
            .Where(p => p.Id == pollutantId)
            .Select(p => new PollutantResponse(
                p.Id.Value,
                p.StateCode.Value,
                p.Name,
                p.Description,
                p.CasNumber.Value,
                p.EuNumber.Value,
                p.IsPriorityHazardous))
            .FirstOrDefaultAsync(cancellationToken);

        if (response is null)
        {
            return Error.NotFound(
                code: "Pollutant.NotFound",
                description: "Pollutant not found.");
        }

        return response;
    }
}