using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate.ValueObject;

public sealed class RegulatoryDocumentReference : Models.ValueObject
{
    public string Value { get; }

#pragma warning disable CS8618
    private RegulatoryDocumentReference() { }
#pragma warning restore CS8618

    private RegulatoryDocumentReference(string value)
    {
        Value = value;
    }

    public static ErrorOr<RegulatoryDocumentReference> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Error.Validation(
                code: "RegulatoryDocumentReference.Empty",
                description: "A reference to a regulatory document cannot be empty.");
        }

        var trimmedValue = value.Trim();

        if (trimmedValue.Length > 500)
        {
            return Error.Validation(
                code: "RegulatoryDocumentReference.TooLong",
                description: "References to regulatory documents may not exceed 500 characters.");
        }

        return new RegulatoryDocumentReference(trimmedValue);
    }

    public override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}