using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.Pollutants;
using AquaMonitor.Domain.Aggregates.PollutantAggregate;
using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.Pollutants.Commands.Create;

public class CreatePollutantHandler : IRequestHandler<CreatePollutantCommand, ErrorOr<PollutantIdResponse>>
{
    private readonly IApplicationDbContext _context;

    public CreatePollutantHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<PollutantIdResponse>> Handle(CreatePollutantCommand request, CancellationToken cancellationToken)
    {
        bool exists = await _context.Pollutants
            .AnyAsync(p => 
                    p.CasNumber.Value == request.CasNumber || 
                    p.StateCode.Value == request.StateCode ||
                    p.Name == request.Name ||
                    (request.EuNumber != null && p.EuNumber.Value == request.EuNumber), 
                cancellationToken);

        if (exists)
        {
            return Error.Conflict(
                code: "Pollutant.Duplicate",
                description: "Pollutant with the specified CAS number, State code, Name, or EU number already exists.");
        }

        var stateCodeResult = StatePollutantCode.Create(request.StateCode);
        if (stateCodeResult.IsError)
        {
            return stateCodeResult.Errors;
        }

        var stateCode = stateCodeResult.Value;

        var casNumberResult = CasNumber.Create(request.CasNumber);
        if (casNumberResult.IsError)
        {
            return casNumberResult.Errors;
        }

        var casNumber = casNumberResult.Value;
        
        var euNumberResult = EuNumber.Create(request.CasNumber);
        if (euNumberResult.IsError)
        {
            return euNumberResult.Errors;
        }

        var euNumber = euNumberResult.Value;
        
        var pollutantResult = Pollutant.Create(
            stateCode,
            request.Name,
            request.Description,
            casNumber,
            euNumber,
            request.IsPriorityHazardous
        );

        if (pollutantResult.IsError)
        {
            return pollutantResult.Errors;
        }

        var pollutant = pollutantResult.Value;

        await _context.Pollutants.AddAsync(pollutant, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new PollutantIdResponse(pollutant.Id.Value);
    }
}