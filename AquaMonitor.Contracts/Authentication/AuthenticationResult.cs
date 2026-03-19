using AquaMonitor.Domain.Aggregates.UserAggregate;

namespace AquaMonitor.Contracts.Authentication;

public record AuthenticationResult
(
    User User,
    string Token
);