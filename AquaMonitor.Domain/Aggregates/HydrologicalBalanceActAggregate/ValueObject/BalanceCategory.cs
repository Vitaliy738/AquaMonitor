namespace AquaMonitor.Domain.Aggregates.HydrologicalBalanceActAggregate.ValueObject;

public class BalanceCategory : Models.ValueObject
{
    public string Name { get; }
    public bool IsAnthropogenic { get; }
    
#pragma warning disable CS8618
    private BalanceCategory() { }
#pragma warning restore CS8618

    private BalanceCategory(string name, bool isAnthropogenic)
    {
        Name = name;
        IsAnthropogenic = isAnthropogenic;
    }

    public static BalanceCategory Create(string name, bool isAnthropogenic) 
    {
        return new(name, isAnthropogenic);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Name;
        yield return IsAnthropogenic;
    }
}