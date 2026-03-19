using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EcologicalPermits.Commands.Update;

public class UpdateEcologicalPermitHandler
    : IRequestHandler<UpdateEcologicalPermitCommand, ErrorOr<Unit>>
{
    private readonly IApplicationDbContext _context;

    public UpdateEcologicalPermitHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Unit>> Handle(UpdateEcologicalPermitCommand request, CancellationToken cancellationToken)
    {
        var permitId = EcologicalPermitId.Create(request.Id);

        var permit = await _context.EcologicalPermits
            .Include(p => p.Limits)
            .FirstOrDefaultAsync(p => p.Id == permitId, cancellationToken);

        if (permit is null)
        {
            return Error.NotFound(
                code: "EcologicalPermit.NotFound",
                description: "Ecological permit not found.");
        }

        bool permitExists = await _context.EcologicalPermits
            .AnyAsync(p => p.PermitNumber.Value == request.PermitNumber && p.Id != permitId, cancellationToken);

        if (permitExists)
        {
            return Error.Conflict(
                code: "EcologicalPermit.DuplicateNumber",
                description: "Permit with the specified number already exists.");
        }

        // permit.Update(
        //     request.PermitNumber,
        //     permit.MonitoringSubjectId, 
        //     request.IssueDate,
        //     request.ExpirationDate,
        //     request.IssuingAuthority
        // );

        // Оновлення лімітів неможливе через відсутність відповідних методів у доменній моделі

        // await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}