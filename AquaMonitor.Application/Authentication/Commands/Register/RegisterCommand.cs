using AquaMonitor.Contracts.Authentication;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.Authentication.Commands.Register;

public record RegisterCommand
( 
    string FirstName,
    string LastName,
    string Email,
    string Password
) : IRequest<ErrorOr<AuthenticationResult>>;