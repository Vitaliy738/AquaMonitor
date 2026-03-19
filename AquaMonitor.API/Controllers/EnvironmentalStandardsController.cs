using AquaMonitor.API.Controllers.Base;
using AquaMonitor.Application.EnvironmentalStandards.Commands.Create;
using AquaMonitor.Application.EnvironmentalStandards.Commands.Delete;
using AquaMonitor.Application.EnvironmentalStandards.Commands.Update;
using AquaMonitor.Application.EnvironmentalStandards.Queries.GetAll;
using AquaMonitor.Application.EnvironmentalStandards.Queries.GetById;
using AquaMonitor.Contracts.EnvironmentalStandards;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AquaMonitor.API.Controllers;

[Route("environmental-quality-standards")]
[Authorize]
public class EnvironmentalStandardsController : ApiController
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public EnvironmentalStandardsController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateEnvironmentalStandardRequest request)
    {
        var command = _mapper.Map<CreateEnvironmentalStandardCommand>(request);

        var result = await _mediator.Send(command);

        return result.Match(
            commandResult => Ok(commandResult),
            errors => Problem(errors)
        );
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateEnvironmentalStandardRequest request)
    {
        var command = _mapper.Map<UpdateEnvironmentalStandardCommand>(request);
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
        var command = new DeleteEnvironmentalStandardCommand(id);

        var result = await _mediator.Send(command);

        return result.Match(
            _ => NoContent(),
            errors => Problem(errors)
        );
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetEnvironmentalStandardByIdQuery(id);

        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllEnvironmentalStandardQuery();

        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
}