using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.EnvironmentalStandards.Commands.Update;

public record UpdateEnvironmentalStandardCommand(
    Guid Id,
    DateTime ValidFrom,
    DateTime? ValidTo,
    string RegulatoryDocument,
    double AnnualAverageLimit,
    double MaxAllowableConcentration
) : IRequest<ErrorOr<Unit>>;