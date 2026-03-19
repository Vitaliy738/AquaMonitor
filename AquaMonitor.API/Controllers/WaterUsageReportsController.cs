using AquaMonitor.API.Attributes;
using AquaMonitor.API.Controllers.Base;
using AquaMonitor.Application.WaterUsageReports.Queries.GetAllHeaders;
using AquaMonitor.Application.WaterUsageReports.Queries.GetById;
using AquaMonitor.Application.WaterUsageReports.Queries.GetMy;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.Enums;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AquaMonitor.API.Controllers;

[Route("water-usage-reports")]
[Authorize]
public class WaterUsageReportsController : ApiController
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public WaterUsageReportsController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }
    
    [HttpGet("{id:guid}")]
    [RequireRole(requireStrictSubjectContext: true, RepresentativeRole.EnterpriseOwner, RepresentativeRole.EnterpriseEcologist, 
        RepresentativeRole.NationalInspector, RepresentativeRole.BasinWaterManager, RepresentativeRole.SystemAdmin)]
    public async Task<IActionResult> GetById(Guid id)
    {
        Guid? activeSubjectId = HttpContext.Items.TryGetValue("ActiveSubjectId", out var obj) && obj is MonitoringSubjectId subjectId 
            ? subjectId.Value 
            : null;
        
        var query = new GetWaterUsageReportByIdQuery(activeSubjectId, id);
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet]
    [RequireRole(requireStrictSubjectContext: true, RepresentativeRole.NationalInspector, RepresentativeRole.BasinWaterManager, 
        RepresentativeRole.SystemAdmin)]
    public async Task<IActionResult> GetAllHeaders()
    {
        var query = new GetAllWaterUsageHeadersQuery();
        
        var result = await _mediator.Send(query);

        return result.Match(
            queryResult => Ok(queryResult),
            errors => Problem(errors)
        );
    }
    
    [HttpGet("me")]
    [RequireRole(requireStrictSubjectContext: false, RepresentativeRole.EnterpriseOwner, RepresentativeRole.EnterpriseEcologist)]
    public async Task<IActionResult> GetMy(CancellationToken cancellationToken)
    {
        var activeSubjectId = ((MonitoringSubjectId)HttpContext.Items["ActiveSubjectId"]!).Value;
        
        var query = new GetMyWaterUsageReportHeadersQuery(activeSubjectId);
        
        var result = await _mediator.Send(query, cancellationToken);

        return result.Match(
            subjects => Ok(subjects),
            errors => Problem(errors)
        );
    }
}