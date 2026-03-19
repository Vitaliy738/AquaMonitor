using System.Security.Claims;
using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;

namespace AquaMonitor.API.Middlewares;

public class SubjectContextMiddleware
{
    private readonly RequestDelegate _next;

    public SubjectContextMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, IApplicationDbContext dbContext)
    {
        var userIdClaim = context.User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                          ?? context.User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out var userIdGuid))
        {
            await _next(context);
            return;
        }

        var userRepresentatives = await dbContext.SubjectRepresentatives
            .AsNoTracking()
            .Where(x => x.UserId == userIdGuid)
            .ToListAsync();

        context.Items["AllUserRoles"] = userRepresentatives
            .ToDictionary(x => x.MonitoringSubjectId, x => x.Role.ToString());

        if (context.Request.Headers.TryGetValue("X-Subject-Id", out var subjectIdStr) &&
            Guid.TryParse(subjectIdStr, out var subjectGuid))
        {
            var subjectId = MonitoringSubjectId.Create(subjectGuid);

            var currentSubjectRole = userRepresentatives
                .FirstOrDefault(x => x.MonitoringSubjectId == subjectId);

            if (currentSubjectRole != null)
            {
                context.Items["ActiveSubjectId"] = subjectId;
                context.Items["ActiveRole"] = currentSubjectRole.Role.ToString();
            }
        }

        await _next(context);
    }
}