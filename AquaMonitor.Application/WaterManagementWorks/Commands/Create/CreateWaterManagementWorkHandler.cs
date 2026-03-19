using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.WaterManagementWorks;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.Enum;
using AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.WaterManagementWorks.Commands.Create;

public class CreateWaterManagementWorkHandler : IRequestHandler<CreateWaterManagementWorkCommand, ErrorOr<WaterManagementWorkIdResponse>>
{
    private readonly IApplicationDbContext _context;

    public CreateWaterManagementWorkHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<WaterManagementWorkIdResponse>> Handle(CreateWaterManagementWorkCommand request, CancellationToken cancellationToken)
    {
        bool exists = await _context.WaterManagementWorks
            .AnyAsync(w => w.Name == request.Name || w.Code.Value == request.Code, cancellationToken);

        if (exists)
        {
            return Error.Conflict(
                code: "WaterManagementWork.Duplicate",
                description: "Water management work with the specified name or code already exists.");
        }

        var flowDirection = Enum.Parse<FlowDirection>(request.FlowDirection, ignoreCase: true);
        var sourceType = Enum.Parse<SourceType>(request.SourceType, ignoreCase: true);

        var waterManagementWorkCodeResult = WaterManagementWorkCode.Create(request.Code);
        if (waterManagementWorkCodeResult.IsError)
        {
            return waterManagementWorkCodeResult.Errors;
        }

        var waterManagementWorkCode = waterManagementWorkCodeResult.Value;

        var workResult = WaterManagementWork.Create(
            waterManagementWorkCode,
            request.Name,
            request.Description,
            flowDirection,
            sourceType
        );

        if (workResult.IsError)
        {
            return workResult.Errors;
        }

        var work = workResult.Value;

        await _context.WaterManagementWorks.AddAsync(work, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new WaterManagementWorkIdResponse(work.Id.Value);
    }
}