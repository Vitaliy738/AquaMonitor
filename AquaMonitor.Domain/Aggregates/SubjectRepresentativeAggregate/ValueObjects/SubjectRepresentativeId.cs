using AquaMonitor.Domain.Models;

namespace AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.ValueObjects;

public class SubjectRepresentativeId : ValueObject
{
    public Guid Value { get; }

#pragma warning disable CS8618
    private SubjectRepresentativeId()
    {
    }
#pragma warning restore CS8618

    private SubjectRepresentativeId(Guid value)
    {
        Value = value;
    }

    public static SubjectRepresentativeId CreateUnique()
    {
        return new(Guid.NewGuid());
    }

    public static SubjectRepresentativeId Create(Guid value)
    {
        return new(value);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}