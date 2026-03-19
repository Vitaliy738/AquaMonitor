using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.UserAggregate.ValueObject;
using AquaMonitor.Domain.Models;

namespace AquaMonitor.Domain.Aggregates.UserAggregate;

public class User : AggregateRoot<UserId>
{
    public string FirstName { get; }
    public string LastName { get; }
    public EmailAddress Email { get; }
    public string PasswordHash { get; }

#pragma warning disable CS8618
    private User() : base()
    {
        
    }
#pragma warning restore CS8618

    private User(UserId id, string firstName, string lastName, EmailAddress email, string passwordHash) : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        PasswordHash = passwordHash;
    }

    public static User Create(string firstName, string lastName, EmailAddress email, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
            throw new Exception("First and last names are required.");
            
        if (string.IsNullOrWhiteSpace(passwordHash))
            throw new Exception("The password cannot be empty.");

        return new(UserId.CreateUnique(), firstName, lastName, email, passwordHash);
    }
}