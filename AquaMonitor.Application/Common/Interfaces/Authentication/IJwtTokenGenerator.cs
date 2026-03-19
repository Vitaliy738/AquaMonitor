using AquaMonitor.Domain.Aggregates.UserAggregate;

namespace AquaMonitor.Application.Common.Interfaces.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user, IReadOnlyList<string> roles);
}