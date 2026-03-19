using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.EnvironmentalStandards;
using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate;
using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Enum;
using AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;
using ErrorOr;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Application.EnvironmentalStandards.Commands.Create;

public class CreateEnvironmentalStandardHandler : IRequestHandler<CreateEnvironmentalStandardCommand, ErrorOr<EnvironmentalStandardIdResponse>>
{
    private readonly IApplicationDbContext _context;

    public CreateEnvironmentalStandardHandler(IApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ErrorOr<EnvironmentalStandardIdResponse>> Handle(CreateEnvironmentalStandardCommand request, CancellationToken cancellationToken)
    {
        if (!Enum.TryParse<WaterMacroCategory>(request.WaterMacroCategory, true, out var macroCategory))
        {
            return Error.Validation(
                code: "EnvironmentalStandard.InvalidMacroCategory",
                description: "Provided water macro category is invalid.");
        }

        var pollutantId = PollutantId.Create(request.PollutantId);

        bool pollutantExists = await _context.Pollutants
            .AnyAsync(p => p.Id == pollutantId, cancellationToken);

        if (!pollutantExists)
        {
            return Error.NotFound(
                code: "Pollutant.NotFound",
                description: "Specified Pollutant does not exist.");
        }

        bool standardExists = await _context.EnvironmentalQualityStandards
            .AnyAsync(s => s.PollutantId == pollutantId && 
                           s.WaterMacroCategory == macroCategory && 
                           s.ValidFrom == request.ValidFrom, cancellationToken);

        if (standardExists)
        {
            return Error.Conflict(
                code: "EnvironmentalStandard.Duplicate",
                description: "A standard for this pollutant, category, and start date already exists.");
        }

        var regulatoryDocumentReferenceResult = RegulatoryDocumentReference.Create(request.RegulatoryDocument);
        if (regulatoryDocumentReferenceResult.IsError)
        {
            return regulatoryDocumentReferenceResult.Errors;
        }

        var regulatoryDocumentReference = regulatoryDocumentReferenceResult.Value;

        Concentration? pnecLimit = null;
        
        if (request.PnecLimit.HasValue)
        {
            var pnecLimitResult = Concentration.FromMicrograms(request.PnecLimit.Value);
            if (pnecLimitResult.IsError)
            {
                return pnecLimitResult.Errors;
            }

            pnecLimit = pnecLimitResult.Value;
        }
        
        Concentration? annualLimit = null;
        
        if (request.AnnualAverageLimit.HasValue)
        {
            var annualLimitResult = Concentration.FromMicrograms(request.AnnualAverageLimit.Value);
            if (annualLimitResult.IsError)
            {
                return annualLimitResult.Errors;
            }

            annualLimit = annualLimitResult.Value;
        }
        
        Concentration? maxConcentration = null;

        if (request.MaxAllowableConcentration.HasValue)
        {
            var maxConcentrationResult = Concentration.FromMicrograms(request.MaxAllowableConcentration.Value);
            if (maxConcentrationResult.IsError)
            {
                return maxConcentrationResult.Errors;
            }

            maxConcentration = maxConcentrationResult.Value;
        }
        
        Concentration? biotaLimit = null;
        
        if (request.BiotaLimit.HasValue)
        {
            var biotaLimitResult = Concentration.FromMicrograms(request.BiotaLimit.Value);
            if (biotaLimitResult.IsError)
            {
                return biotaLimitResult.Errors;
            }

            biotaLimit = biotaLimitResult.Value;
        }
        
        var standardResult = EnvironmentalQualityStandard.Create(
            pollutantId,
            macroCategory,
            request.ValidFrom,
            request.ValidTo,
            regulatoryDocumentReference,
            pnecLimit,
            annualLimit,
            maxConcentration,
            biotaLimit
        );

        if (standardResult.IsError)
        {
            return standardResult.Errors;
        }

        var standard = standardResult.Value;
        
        await _context.EnvironmentalQualityStandards.AddAsync(standard, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        return new EnvironmentalStandardIdResponse(standard.Id.Value);
    }
}