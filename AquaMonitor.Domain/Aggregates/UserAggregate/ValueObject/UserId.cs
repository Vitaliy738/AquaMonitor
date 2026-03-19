namespace AquaMonitor.Domain.Aggregates.UserAggregate.ValueObject;

public sealed class UserId : Models.ValueObject
{
    public Guid Value { get; }
    
#pragma warning disable CS8618
    private UserId() { }
#pragma warning restore CS8618

    private UserId(Guid value)
    {
        Value = value;
    }

    public static UserId Create(Guid id)
    {
        return new(id);
    }

    public static UserId CreateUnique()
    {
        return new(Guid.NewGuid());
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}