using AquaMonitor.API.Controllers.Base;
using AquaMonitor.Application.MonitoringObjects.Commands.Create;
using AquaMonitor.Application.MonitoringObjects.Commands.Delete;
using AquaMonitor.Application.MonitoringObjects.Commands.Update;
using AquaMonitor.Application.MonitoringObjects.Queries.GetAll;
using AquaMonitor.Application.MonitoringObjects.Queries.GetById;
using AquaMonitor.Contracts.MonitoringObjects;
using ErrorOr;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AquaMonitor.API.Controllers;

[Route("monitoring-objects")]
[Authorize]
public class MonitoringObjectController : ApiController
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public MonitoringObjectController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMonitoringObjectRequest request)
    {
        var command = _mapper.Map<CreateMonitoringObjectCommand>(request);

        var result = await _mediator.Send(command);

        return result.Match
        (
            commandResult => Ok(commandResult),
            errors => Problem(errors)
        );
    }
    
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateMonitoringObjectRequest request)
    {
        var command = _mapper.Map<UpdateMonitoringObjectCommand>(request);

        command = command with { Id = id };

        var result = await _mediator.Send(command);

        return result.Match
        (
            _ => NoContent(),
            errors => Problem(errors)
        );
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteMonitoringObjectCommand(id);
    
        var result = await _mediator.Send(command);

        return result.Match
        (
            _ => NoContent(),
            errors => Problem(errors)
        );
    }
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetMonitoringObjectByIdQuery(id);
        
        var result = await _mediator.Send(query);

        return result.Match
        (
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllMonitoringObjectQuery();
        
        var result = await _mediator.Send(query);

        return result.Match
        (
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
}