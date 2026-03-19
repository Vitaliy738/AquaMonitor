using AquaMonitor.API.Attributes;
using AquaMonitor.API.Controllers.Base;
using AquaMonitor.Application.WaterQualityProtocols.Queries.GetAllHeaders;
using AquaMonitor.Application.WaterQualityProtocols.Queries.GetById;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.Enums;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AquaMonitor.API.Controllers;

[Route("water-quality-protocols")]
[Authorize]
public class WaterQualityProtocolsController : ApiController
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public WaterQualityProtocolsController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }
    
    [HttpGet("{id:guid}")]
    [RequireRole(requireStrictSubjectContext: true, RepresentativeRole.NationalInspector, RepresentativeRole.StateLaboratoryEcologist)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var query = new GetWaterQualityProtocolByIdQuery(id);
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet]
    [RequireRole(requireStrictSubjectContext: true, RepresentativeRole.NationalInspector, RepresentativeRole.StateLaboratoryEcologist)]
    public async Task<IActionResult> GetAllHeaders()
    {
        var query = new GetAllWaterQualityProtocolHeadersQuery();
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
}