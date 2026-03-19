using AquaMonitor.API.Attributes;
using AquaMonitor.API.Controllers.Base;
using AquaMonitor.Application.EcologicalPermits.Commands.Create;
using AquaMonitor.Application.EcologicalPermits.Commands.Delete;
using AquaMonitor.Application.EcologicalPermits.Commands.Update;
using AquaMonitor.Application.EcologicalPermits.Queries.GetAllHeaders;
using AquaMonitor.Application.EcologicalPermits.Queries.GetBalance;
using AquaMonitor.Application.EcologicalPermits.Queries.GetById;
using AquaMonitor.Application.EcologicalPermits.Queries.GetMy;
using AquaMonitor.Contracts.EcologicalPermits;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.Enums;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AquaMonitor.API.Controllers;

[Route("ecological-permits")]
[Authorize]
public class EcologicalPermitsController : ApiController
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public EcologicalPermitsController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }
    
    [HttpPost]
    [Authorize(Roles = "SystemAdmin")]
    public async Task<IActionResult> Create(CreateEcologicalPermitRequest request)
    {
        var command = _mapper.Map<CreateEcologicalPermitCommand>(request);
        
        var result = await _mediator.Send(command);

        return result.Match(
            commandResult => Ok(commandResult),
            errors => Problem(errors)
        );
    }
    
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "SystemAdmin")]
    public async Task<IActionResult> Update(Guid id, UpdateEcologicalPermitRequest request)
    {
        var command = _mapper.Map<UpdateEcologicalPermitCommand>(request);
        command = command with { Id = id };

        var result = await _mediator.Send(command);

        return result.Match(
            _ => NoContent(),
            errors => Problem(errors)
        );
    }
    
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "SystemAdmin")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteEcologicalPermitCommand(id);
        
        var result = await _mediator.Send(command);

        return result.Match(
            _ => NoContent(),
            errors => Problem(errors)
        );
    }
    
    [HttpGet("{id:guid}")]
    [RequireRole(requireStrictSubjectContext: true, RepresentativeRole.EnterpriseOwner, RepresentativeRole.EnterpriseEcologist)]
    public async Task<IActionResult> GetById(Guid id)
    {
        Guid? activeSubjectId = HttpContext.Items.TryGetValue("ActiveSubjectId", out var obj) && obj is MonitoringSubjectId subjectId 
            ? subjectId.Value 
            : null;
        
        var query = new GetEcologicalPermitByIdQuery(activeSubjectId, id);
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet]
    [Authorize(Roles = "NationalInspector,BasinWaterManager,SystemAdmin")]
    public async Task<IActionResult> GetAllHeaders()
    {
        var query = new GetAllEcologicalPermitHeadersQuery();
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet("me")]
    [RequireRole(requireStrictSubjectContext: false, RepresentativeRole.EnterpriseOwner, RepresentativeRole.EnterpriseEcologist)]
    public async Task<IActionResult> GetMy()
    {
        var activeSubjectId = ((MonitoringSubjectId)HttpContext.Items["ActiveSubjectId"]!).Value;
        
        var query = new GetMyEcologicalPermitHeadersQuery(activeSubjectId);
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet("balances")]
    [RequireRole(requireStrictSubjectContext: true, RepresentativeRole.EnterpriseOwner, RepresentativeRole.EnterpriseEcologist)]
    public async Task<IActionResult> GetBalances(
        [FromQuery] Guid? permitId, 
        [FromQuery] int? year, 
        CancellationToken cancellationToken)
    {
        if (!permitId.HasValue && !year.HasValue)
        {
            return BadRequest(new { error = "At least one parameter (permitId or year) must be provided." });
        }

        if (year.HasValue && (year < 2000 || year > 2100))
        {
            return BadRequest(new { error = "Invalid calculation year parameter." });
        }

        int targetYear = year ?? DateTime.UtcNow.Year;

        Guid? activeSubjectId = HttpContext.Items.TryGetValue("ActiveSubjectId", out var obj) && obj is MonitoringSubjectId subjectId 
            ? subjectId.Value 
            : null;
    
        var query = new GetEcologicalPermitBalancesQuery(activeSubjectId, permitId, targetYear);
    
        var result = await _mediator.Send(query, cancellationToken);

        return result.Match(
            balances => Ok(balances),
            errors => Problem(errors)
        );
    }
}