using AquaMonitor.Contracts.Authentication;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.Authentication.Queries.Login;

public record LoginQuery
(
    string Email,
    string Password
) : IRequest<ErrorOr<AuthenticationResult>>;