using System.Text.RegularExpressions;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;

public sealed class KatottgCode : Models.ValueObject
{
    private static readonly Regex ValidationRegex = new(@"^UA\d{17}$", RegexOptions.Compiled);

    public string Value { get; }
    
#pragma warning disable CS8618
    private KatottgCode() { }
#pragma warning restore CS8618

    private KatottgCode(string value)
    {
        Value = value;
    }

    public static ErrorOr<KatottgCode> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !ValidationRegex.IsMatch(value))
        {
            return Error.Validation(
                code: "KatottgCode.InvalidFormat",
                description: "The KATOTTG code must begin with the prefix “UA” and contain exactly 17 digits.");
        }

        return new KatottgCode(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents() 
    { 
        yield return Value; 
    }
}