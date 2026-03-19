using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.WaterManagementWorks.Commands.Delete;

public record DeleteWaterManagementWorkCommand(Guid Id) : IRequest<ErrorOr<Unit>>;