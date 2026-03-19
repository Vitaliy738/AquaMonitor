using System.Text.RegularExpressions;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.WaterManagementWorkAggregate.ValueObject;

public sealed class WaterManagementWorkCode : Models.ValueObject
{
    private static readonly Regex ValidationRegex = new(@"^[A-Z0-9\-]{5,20}$", RegexOptions.Compiled);

    public string Value { get; }

#pragma warning disable CS8618
    private WaterManagementWorkCode() { }
#pragma warning restore CS8618

    private WaterManagementWorkCode(string value)
    {
        Value = value;
    }

    public static ErrorOr<WaterManagementWorkCode> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !ValidationRegex.IsMatch(value))
        {
            return Error.Validation(
                code: "WaterManagementWorkCode.InvalidFormat",
                description: "Код водогосподарської ділянки не відповідає встановленому формату.");
        }

        return new WaterManagementWorkCode(value);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}