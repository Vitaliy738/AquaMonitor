using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using AquaMonitor.API.Attributes;
using AquaMonitor.API.Controllers.Base;
using AquaMonitor.Application.MonitoringSubjects.Commands.Create;
using AquaMonitor.Application.MonitoringSubjects.Commands.Delete;
using AquaMonitor.Application.MonitoringSubjects.Commands.Update;
using AquaMonitor.Application.MonitoringSubjects.Queries.GetAll;
using AquaMonitor.Application.MonitoringSubjects.Queries.GetById;
using AquaMonitor.Application.MonitoringSubjects.Queries.GetMy;
using AquaMonitor.Contracts.MonitoringSubjects;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.Enums;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AquaMonitor.API.Controllers;

[Route("monitoring-subjects")]
[Authorize]
public class MonitoringSubjectController : ApiController
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public MonitoringSubjectController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }
    
    [HttpPost]
    [RequireRole(requireStrictSubjectContext: true, RepresentativeRole.SystemAdmin)]
    public async Task<IActionResult> Create(CreateMonitoringSubjectRequest request, CancellationToken cancellationToken)
    {
        var command = _mapper.Map<CreateMonitoringSubjectCommand>(request);
        
        var result = await _mediator.Send(command, cancellationToken);

        return result.Match(
            commandResult => Ok(commandResult),
            errors => Problem(errors)
        );
    }
    
    [HttpPut("{id:guid}")]
    [RequireRole(requireStrictSubjectContext: true, RepresentativeRole.SystemAdmin)]
    public async Task<IActionResult> Update(Guid id, UpdateMonitoringSubjectRequest request, CancellationToken cancellationToken)
    {
        var command = _mapper.Map<UpdateMonitoringSubjectCommand>(request);
        
        command = command with { Id = id };

        var result = await _mediator.Send(command, cancellationToken);

        return result.Match(
            _ => NoContent(),
            errors => Problem(errors)
        );
    }
    
    [HttpDelete("{id:guid}")]
    [RequireRole(requireStrictSubjectContext: true, RepresentativeRole.SystemAdmin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var command = new DeleteMonitoringSubjectCommand(id);
        
        var result = await _mediator.Send(command, cancellationToken);

        return result.Match(
            _ => NoContent(),
            errors => Problem(errors)
        );
    }
    
    [HttpGet("{id:guid}")]
    [RequireRole(requireStrictSubjectContext: true, RepresentativeRole.NationalInspector, RepresentativeRole.BasinWaterManager, RepresentativeRole.SystemAdmin)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetMonitoringSubjectByIdQuery(id);
        var result = await _mediator.Send(query, cancellationToken);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet]
    [RequireRole(requireStrictSubjectContext: true, RepresentativeRole.NationalInspector, RepresentativeRole.BasinWaterManager, RepresentativeRole.SystemAdmin)]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var query = new GetAllMonitoringSubjectsQuery();
        var result = await _mediator.Send(query, cancellationToken);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet("me")]
    public async Task<IActionResult> GetMy(CancellationToken cancellationToken)
    {
        var userIdClaim = User.FindFirstValue(JwtRegisteredClaimNames.Sub) 
                          ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }
        
        var query = new GetMyMonitoringSubjectsQuery(userId);
        
        var result = await _mediator.Send(query, cancellationToken);

        return result.Match(
            subjects => Ok(subjects),
            errors => Problem(errors)
        );
    }
}