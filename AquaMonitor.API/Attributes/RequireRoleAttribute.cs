using System.Security.Claims;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.Enums;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace AquaMonitor.API.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public class RequireRoleAttribute : Attribute, IAsyncActionFilter
{
    private readonly string[] _allowedSubjectRoles;
    private readonly bool _requireStrictSubjectContext;
    
    // Глобальні ролі, які ігнорують будь-які перевірки контексту підприємства
    private static readonly string[] GlobalRoles = { "NationalInspector", "SystemAdmin", "BasinWaterManager", "StateLaboratoryEcologist" };

    public RequireRoleAttribute(bool requireStrictSubjectContext, params RepresentativeRole[] allowedSubjectRoles)
    {
        _requireStrictSubjectContext = requireStrictSubjectContext;
        _allowedSubjectRoles = allowedSubjectRoles.Select(r => r.ToString()).ToArray();
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var user = context.HttpContext.User;

        // 1. Перевірка глобальних ролей (JWT). Якщо є - безумовний дозвіл.
        if (GlobalRoles.Any(role => user.IsInRole(role) || user.HasClaim(ClaimTypes.Role, role)))
        {
            await next();
            return;
        }

        // 2. Строгий режим (наприклад, GetById, CreateReport) - вимагає X-Subject-Id
        if (_requireStrictSubjectContext)
        {
            if (!context.HttpContext.Items.TryGetValue("ActiveRole", out var roleObj) || roleObj is not string activeRole)
            {
                Forbid(context, "Strict subject context is missing. Missing or invalid X-Subject-Id header.");
                return;
            }

            if (_allowedSubjectRoles.Length > 0 && !_allowedSubjectRoles.Contains(activeRole))
            {
                Forbid(context, $"Access denied. Required roles: {string.Join(", ", _allowedSubjectRoles)}");
                return;
            }
        }
        // 3. Нестрогий режим (наприклад, GetMy) - заголовок не потрібен, перевірка наявності ролі в БД
        else
        {
            if (!context.HttpContext.Items.TryGetValue("AllUserRoles", out var rolesObj) || 
                rolesObj is not Dictionary<MonitoringSubjectId, string> allRoles || !allRoles.Any())
            {
                Forbid(context, "User has no subject roles assigned.");
                return;
            }

            bool hasAnyAllowedRole = allRoles.Values.Any(userRole => _allowedSubjectRoles.Contains(userRole));
            
            if (!hasAnyAllowedRole)
            {
                Forbid(context, $"Access denied. Required at least one of roles: {string.Join(", ", _allowedSubjectRoles)}");
                return;
            }
        }

        await next();
    }

    private static void Forbid(ActionExecutingContext context, string message)
    {
        context.Result = new ObjectResult(new { error = message })
        {
            StatusCode = StatusCodes.Status403Forbidden
        };
    }
}