using AquaMonitor.API.Controllers.Base;
using AquaMonitor.Application.RiverBasins.Commands.Create;
using AquaMonitor.Application.RiverBasins.Commands.Delete;
using AquaMonitor.Application.RiverBasins.Commands.Update;
using AquaMonitor.Application.RiverBasins.Queries.GetAll;
using AquaMonitor.Application.RiverBasins.Queries.GetById;
using AquaMonitor.Contracts.MonitoringObjects;
using AquaMonitor.Contracts.RiverBasins;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AquaMonitor.API.Controllers;

[Route("river-basins")]
[Authorize]
public class RiverBasinController : ApiController
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public RiverBasinController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(CreateRiverBasinRequest request)
    {
        var command = _mapper.Map<CreateRiverBasinCommand>(request);
        
        var result = await _mediator.Send(command);
        
        return result.Match
        (
            commandResult => Ok(commandResult),
            errors => Problem(errors)
        );
    }
    
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateRiverBasinRequest request)
    {
        var command = _mapper.Map<UpdateRiverBasinCommand>(request) with { Id = id };
    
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
        var command = new DeleteRiverBasinCommand(id);
    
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
        var query = new GetRiverBasinsByIdQuery(id);
        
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
        var query = new GetAllRiverBasinsQuery();
    
        var result = await _mediator.Send(query);

        return result.Match
        (
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
}