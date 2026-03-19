using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;

using System.Text.RegularExpressions;

public sealed class EmailAddress : Models.ValueObject
{
    private static readonly Regex ValidationRegex = new(
        @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$", 
        RegexOptions.Compiled);

    public string Value { get; }
    
#pragma warning disable CS8618
    private EmailAddress() { }
#pragma warning restore CS8618

    private EmailAddress(string value)
    {
        Value = value;
    }

    public static ErrorOr<EmailAddress> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || !ValidationRegex.IsMatch(value))
        {
            return Error.Validation(
                code: "EmailAddress.InvalidFormat",
                description: "Некоректний формат Email.");
        }
        
        return new EmailAddress(value);
    }
    
    public static EmailAddress LoadFromDb(string value)
    {
        return new EmailAddress(value);
    }
    
    public override IEnumerable<object> GetEqualityComponents() 
    { 
        yield return Value; 
    }
}