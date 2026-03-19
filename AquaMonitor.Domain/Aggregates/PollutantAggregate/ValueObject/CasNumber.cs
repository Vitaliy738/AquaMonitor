using System.Text.RegularExpressions;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.PollutantAggregate.ValueObject;

public sealed class CasNumber : Models.ValueObject
{
    private static readonly Regex ValidationRegex = new(@"^\d{2,7}-\d{2}-\d$", RegexOptions.Compiled);

    public string Value { get; }

#pragma warning disable CS8618
    private CasNumber() { }
#pragma warning restore CS8618

    private CasNumber(string value)
    {
        Value = value;
    }

    public static ErrorOr<CasNumber> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !ValidationRegex.IsMatch(value))
        {
            return Error.Validation(
                code: "CasNumber.InvalidFormat",
                description: "Формат CAS-номера некоректний (очікується xxxxxxx-yy-z).");
        }

        return new CasNumber(value);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}