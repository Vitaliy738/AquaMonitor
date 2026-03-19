using AquaMonitor.API.Controllers.Base;
using AquaMonitor.Application.Authentication.Commands.Register;
using AquaMonitor.Application.Authentication.Queries.Login;
using AquaMonitor.Contracts.Authentication;
using ErrorOr;
using MapsterMapper;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace AquaMonitor.API.Controllers.Auth;

[Route("auth")]
public class AuthenticationController : ApiController
{
    private readonly ISender _mediator;
    private readonly IMapper _mapper;

    public AuthenticationController(ISender mediator, IMapper mapper)
    {
        _mediator = mediator;
        _mapper = mapper;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var command = _mapper.Map<RegisterCommand>(request);

        var authResult = await _mediator.Send(command);

        return authResult.Match
        (
            authResult => Ok(MapAuthResult(authResult)),
            errors => Problem(errors)
        );
    }
    
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var query = _mapper.Map<LoginQuery>(request);

        var authResult = await _mediator.Send(query);

        return authResult.Match
        (
            authResult => Ok(MapAuthResult(authResult)),
            errors => Problem(errors)
        );
    }

    private AuthenticationResponse MapAuthResult(ErrorOr<AuthenticationResult> authResult)
    {
        return new AuthenticationResponse
        (
            authResult.Value.User.Id,
            authResult.Value.User.FirstName,
            authResult.Value.User.LastName,
            authResult.Value.User.Email.Value,
            authResult.Value.Token
        );
    }
}