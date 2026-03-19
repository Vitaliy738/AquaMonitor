using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.Enums;

namespace AquaMonitor.Application.Common.Interfaces.Authentication;

public interface ICurrentUserService
{
    Guid? UserId { get; }
    MonitoringSubjectId? ActiveSubjectId { get; }
    RepresentativeRole? ActiveRole { get; }
}