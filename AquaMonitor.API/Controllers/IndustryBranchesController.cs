using AquaMonitor.API.Controllers.Base;
using AquaMonitor.Application.IndustryBranches.Create;
using AquaMonitor.Application.IndustryBranches.Delete;
using AquaMonitor.Application.IndustryBranches.Queries.GetAll;
using AquaMonitor.Application.IndustryBranches.Queries.GetById;
using AquaMonitor.Application.IndustryBranches.Update;
using AquaMonitor.Contracts.IndustryBranches;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AquaMonitor.API.Controllers;

[Route("industry-branches")]
[Authorize]
public class IndustryBranchesController : ApiController
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public IndustryBranchesController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }
    
    [HttpPost]
    public async Task<IActionResult> Create(CreateIndustryBranchRequest request)
    {
        var command = _mapper.Map<CreateIndustryBranchCommand>(request);
        
        var result = await _mediator.Send(command);

        return result.Match(
            commandResult => Ok(commandResult),
            errors => Problem(errors)
        );
    }
    
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateIndustryBranchRequest request)
    {
        var command = _mapper.Map<UpdateIndustryBranchCommand>(request);
        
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
        var command = new DeleteIndustryBranchCommand(id);
        
        var result = await _mediator.Send(command);

        return result.Match(
            _ => NoContent(),
            errors => Problem(errors)
        );
    }
    
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetIndustryBranchByIdQuery(id);
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetAllIndustryBranchesQuery();
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
}