using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.RiverBasins;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin;
using AquaMonitor.Domain.Aggregates.RiverBasinAggregate;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.RiverBasins.Commands.Create;

public class CreateRiverBasinCommandHandler : 
    IRequestHandler<CreateRiverBasinCommand, ErrorOr<RiverBasinIdResponse>>
{
    private readonly IApplicationDbContext _context;

    public CreateRiverBasinCommandHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<RiverBasinIdResponse>> Handle(CreateRiverBasinCommand request, CancellationToken cancellationToken)
    {
        bool exists = await _context.RiverBasins
            .AnyAsync(r => r.Name == request.Name || r.Code == request.Code, cancellationToken);

        if (exists)
        {
            return Domain.Common.Errors.Error.RiverBasin.Duplicate;
        }

        var riverBasinResult = RiverBasin.Create(request.Code, request.Name, request.Description);
        
        if (riverBasinResult.IsError)
        {
            return riverBasinResult.Errors;
        }

        var riverBasin = riverBasinResult.Value;

        await _context.RiverBasins.AddAsync(riverBasin, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new RiverBasinIdResponse(riverBasin.Id.Value);
    }
}