using AquaMonitor.API.Controllers.Base;
using AquaMonitor.Application.WaterManagementWorks.Commands.Create;
using AquaMonitor.Application.WaterManagementWorks.Commands.Delete;
using AquaMonitor.Application.WaterManagementWorks.Commands.Update;
using AquaMonitor.Application.WaterManagementWorks.Queries.GetAll;
using AquaMonitor.Application.WaterManagementWorks.Queries.GetById;
using AquaMonitor.Contracts.WaterManagementWorks;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AquaMonitor.API.Controllers;

[Route("water-management-works")]
[Authorize]
public class WaterManagementWorksController : ApiController
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public WaterManagementWorksController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(CreateWaterManagementWorkRequest request)
    {
        var command = _mapper.Map<CreateWaterManagementWorkCommand>(request);
        var result = await _mediator.Send(command);

        return result.Match(
            commandResult => Ok(commandResult),
            errors => Problem(errors)
        );
    }
    
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateWaterManagementWorkRequest request)
    {
        var command = _mapper.Map<UpdateWaterManagementWorkCommand>(request);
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
        var command = new DeleteWaterManagementWorkCommand(id);
        
        var result = await _mediator.Send(command);

        return result.Match(
            _ => NoContent(),
            errors => Problem(errors)
        );
    }
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetWaterManagementWorkByIdQuery(id);
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllWaterManagementWorkQuery();
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
}