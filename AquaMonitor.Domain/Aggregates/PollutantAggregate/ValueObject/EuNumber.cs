using System.Text.RegularExpressions;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;

public sealed class EuNumber : Models.ValueObject
{
    private static readonly Regex ValidationRegex = new(@"^\d{3}-\d{3}-\d$", RegexOptions.Compiled);

    public string Value { get; }

#pragma warning disable CS8618
    private EuNumber() { }
#pragma warning restore CS8618

    private EuNumber(string value)
    {
        Value = value;
    }

    public static ErrorOr<EuNumber> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !ValidationRegex.IsMatch(value))
        {
            return Error.Validation(
                code: "EuNumber.InvalidFormat",
                description: "Формат EU-номера некоректний (очікується xxx-xxx-x).");
        }

        return new EuNumber(value);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}