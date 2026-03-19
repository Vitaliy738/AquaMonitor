using AquaMonitor.Domain.Aggregates.UserAggregate;
using ErrorOr;

namespace AquaMonitor.Application.Common.Interfaces.Persistence;

public interface IUserRepository
{
    Task<User?> FindUserByEmailAsync(string email);
    Task<IReadOnlyList<string>> FindRolesByUserIdAsync(Guid userGuidId);
    void AddUserAsync(User user);
}