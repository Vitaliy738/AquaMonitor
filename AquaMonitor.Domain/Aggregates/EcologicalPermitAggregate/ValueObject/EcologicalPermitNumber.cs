using System.Text.RegularExpressions;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.ValueObject;

public sealed class EcologicalPermitNumber : Models.ValueObject
{
    private static readonly Regex ValidationRegex = new(@"^[a-zA-Zа-яА-Я0-9\-\.\/]{3,50}$", RegexOptions.Compiled);

    public string Value { get; }

#pragma warning disable CS8618
    private EcologicalPermitNumber() { }
#pragma warning restore CS8618

    private EcologicalPermitNumber(string value)
    {
        Value = value;
    }

    public static ErrorOr<EcologicalPermitNumber> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !ValidationRegex.IsMatch(value))
        {
            return Error.Validation(
                code: "EcologicalPermitNumber.InvalidFormat",
                description: "The permit number does not match the specified format or is of unacceptable length.");
        }

        return new EcologicalPermitNumber(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}