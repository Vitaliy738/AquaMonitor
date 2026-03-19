using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.Enum;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.WaterManagementWorks.Commands.Update;

public class UpdateWaterManagementWorkHandler : IRequestHandler<UpdateWaterManagementWorkCommand, ErrorOr<Success>>
{
    private readonly IApplicationDbContext _context;

    public UpdateWaterManagementWorkHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<Success>> Handle(UpdateWaterManagementWorkCommand request, CancellationToken cancellationToken)
    {
        var workId = WaterManagementWorkId.Create(request.Id);

        var work = await _context.WaterManagementWorks
            .FirstOrDefaultAsync(w => w.Id == workId, cancellationToken);

        if (work is null)
        {
            return Error.NotFound(
                code: "WaterManagementWork.NotFound",
                description: "Water management work not found.");
        }

        bool nameExists = await _context.WaterManagementWorks
            .AnyAsync(w => w.Name == request.Name && w.Id != workId, cancellationToken);

        if (nameExists)
        {
            return Error.Conflict(
                code: "WaterManagementWork.DuplicateName",
                description: "Water management work with the specified name already exists.");
        }

        var updateResult = work.Update(
            request.Name,
            request.Description
        );

        if (updateResult.IsError)
        {
            return updateResult.Errors;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Success;
    }
}