using System.Security.Claims;
using AquaMonitor.Application.Common.Interfaces.Authentication;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.JsonWebTokens;

namespace AquaMonitor.Infrastructure.Authentication;

public class CurrentUserService : ICurrentUserService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Guid? UserId
    {
        get
        {
            var idClaim = _httpContextAccessor.HttpContext?.User?.FindFirstValue(JwtRegisteredClaimNames.Sub);
            return Guid.TryParse(idClaim, out var id) ? id : null;
        }
    }

    public MonitoringSubjectId? ActiveSubjectId => 
        _httpContextAccessor.HttpContext?.Items["ActiveSubjectId"] as MonitoringSubjectId;

    public RepresentativeRole? ActiveRole => 
        _httpContextAccessor.HttpContext?.Items["ActiveRole"] as RepresentativeRole?;
}