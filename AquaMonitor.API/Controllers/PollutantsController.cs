using AquaMonitor.API.Controllers.Base;
using AquaMonitor.Application.Pollutants.Commands.Create;
using AquaMonitor.Application.Pollutants.Commands.Delete;
using AquaMonitor.Application.Pollutants.Commands.Update;
using AquaMonitor.Application.Pollutants.Queries.GetAll;
using AquaMonitor.Application.Pollutants.Queries.GetById;
using AquaMonitor.Contracts.Pollutants;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AquaMonitor.API.Controllers;

[Route("pollutants")]
[Authorize]
public class PollutantsController : ApiController
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public PollutantsController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(CreatePollutantRequest request)
    {
        var command = _mapper.Map<CreatePollutantCommand>(request);
        
        var result = await _mediator.Send(command);

        return result.Match(
            commandResult  => Ok(commandResult),
            errors => Problem(errors)
        );
    }
    
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdatePollutantRequest request)
    {
        var command = _mapper.Map<UpdatePollutantCommand>(request);
        command = command with { Id = id };

        var result = await _mediator.Send(command);

        return result.Match(
            _ => NoContent(),
            errors => Problem(errors)
        );
    }
    
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeletePollutantCommand(id);
        
        var result = await _mediator.Send(command);

        return result.Match(
            _ => NoContent(),
            errors => Problem(errors)
        );
    }
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetPollutantByIdQuery(id);
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllPollutantQuery();
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
}