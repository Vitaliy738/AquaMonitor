using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.Enums;
using AquaMonitor.Domain.Aggregates.UserAggregate;
using AquaMonitor.Domain.Aggregates.UserAggregate.ValueObject;
using ErrorOr;
using Microsoft.EntityFrameworkCore;

namespace AquaMonitor.Infrastructure.Persistence.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AquaMonitorDbContext _dbContext;

    public UserRepository(AquaMonitorDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<User?> FindUserByEmailAsync(string email)
    {
        var emailResult = EmailAddress.Create(email);
        if (emailResult.IsError)
        {
            return null;
        }

        var emailVo = emailResult.Value;
        
        return await _dbContext.Users
            .SingleOrDefaultAsync(u => u.Email == emailVo);
    }

    public async Task<IReadOnlyList<string>> FindRolesByUserIdAsync(Guid userGuidId)
    {
        var userId = UserId.Create(userGuidId);

        var roles = await _dbContext.SubjectRepresentatives
            .AsNoTracking()
            .Where(r => r.UserId == userId.Value)
            .Select(r => r.Role.ToString())
            .ToListAsync();

        return roles;
    }

    public async void AddUserAsync(User user)
    {
        await _dbContext.Users.AddAsync(user);
        await _dbContext.SaveChangesAsync();
    }
}