using AquaMonitor.Domain.Aggregates.UserAggregate.ValueObject;

namespace AquaMonitor.Contracts.Authentication;

public record AuthenticationResponse
(
    UserId Id,
    string FirstName,
    string LastName,
    string Email,
    string Token
);