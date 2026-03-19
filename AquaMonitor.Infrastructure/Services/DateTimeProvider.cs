using AquaMonitor.Application.Common.Interfaces.Services;

namespace AquaMonitor.Infrastructure.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
}