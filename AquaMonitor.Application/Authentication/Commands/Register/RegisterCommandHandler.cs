using AquaMonitor.Application.Common.Interfaces.Authentication;
using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.Authentication;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Aggregates.UserAggregate;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.Authentication.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, ErrorOr<AuthenticationResult>>
{
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUserRepository _userRepository;

    public RegisterCommandHandler(IJwtTokenGenerator jwtTokenGenerator, IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _jwtTokenGenerator = jwtTokenGenerator;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<ErrorOr<AuthenticationResult>> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        if (await _userRepository.FindUserByEmailAsync(command.Email) is not null)
        {
            return Domain.Common.Errors.Error.User.DuplicateEmail;
        }
        
        string passwordHash = _passwordHasher.HashPassword(command.Password);

        var emailResult = EmailAddress.Create(command.Email);
        if (emailResult.IsError)
        {
            return emailResult.Errors;
        }

        var email = emailResult.Value;

        User user = User.Create
        (
            command.FirstName,
            command.LastName,
            email,
            passwordHash
        );
        
        _userRepository.AddUserAsync(user);
        
        var token = _jwtTokenGenerator.GenerateToken(user, new List<string>());

        return new AuthenticationResult
        (
            user,
            token
        );
    }
}