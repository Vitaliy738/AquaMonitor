using AquaMonitor.Contracts.EnvironmentalStandards;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EnvironmentalStandards.Commands.Create;

public record CreateEnvironmentalStandardCommand(
    Guid PollutantId,
    string WaterMacroCategory,
    DateTime ValidFrom,
    DateTime? ValidTo,
    string RegulatoryDocument,
    double? PnecLimit,
    double? AnnualAverageLimit,
    double? MaxAllowableConcentration,
    double? BiotaLimit
) : IRequest<ErrorOr<EnvironmentalStandardIdResponse>>;