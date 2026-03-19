using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.Enums;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.ValueObjects;
using AquaMonitor.Domain.Models;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate;

public class SubjectRepresentative : AggregateRoot<SubjectRepresentativeId>
{
    public Guid UserId { get; private set; }
    public MonitoringSubjectId MonitoringSubjectId { get; private set; }
    public RepresentativeRole Role { get; private set; }

#pragma warning disable CS8618
    private SubjectRepresentative() : base()
    {
    }
#pragma warning restore CS8618

    private SubjectRepresentative(
        SubjectRepresentativeId id,
        Guid userId,
        MonitoringSubjectId subjectId,
        RepresentativeRole role) : base(id)
    {
        UserId = userId;
        MonitoringSubjectId = subjectId;
        Role = role;
    }

    public static ErrorOr<SubjectRepresentative> Create(
        Guid userId,
        MonitoringSubjectId subjectId,
        RepresentativeRole role)
    {
        if (userId == Guid.Empty)
            return Error.Validation(
                "SubjectRepresentative.InvalidUser",
                "Ідентифікатор користувача не може бути порожнім."
            );

        if (!Enum.IsDefined(typeof(RepresentativeRole), role))
            return Error.Validation(
                "SubjectRepresentative.InvalidRole",
                "Вказана невідома роль представника."
            );

        return new SubjectRepresentative(
            SubjectRepresentativeId.CreateUnique(),
            userId,
            subjectId,
            role
        );
    }

    public ErrorOr<Success> ChangeRole(RepresentativeRole newRole)
    {
        if (!Enum.IsDefined(typeof(RepresentativeRole), newRole))
            return Error.Validation("SubjectRepresentative.InvalidRole", "Вказана невідома роль.");

        Role = newRole;
        return Result.Success;
    }
}