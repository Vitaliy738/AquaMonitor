using System.Text.RegularExpressions;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;

public sealed class StatePollutantCode : Models.ValueObject
{
    private static readonly Regex ValidationRegex = new(@"^\d{1,10}$", RegexOptions.Compiled);

    public string Value { get; }

#pragma warning disable CS8618
    private StatePollutantCode() { }
#pragma warning restore CS8618

    private StatePollutantCode(string value)
    {
        Value = value;
    }

    public static ErrorOr<StatePollutantCode> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !ValidationRegex.IsMatch(value))
        {
            return Error.Validation(
                code: "StatePollutantCode.InvalidFormat",
                description: "Державний код речовини повинен містити лише цифри (від 1 до 10 символів).");
        }

        return new StatePollutantCode(value);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}