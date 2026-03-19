using AquaMonitor.Application.Common.Interfaces.Authentication;
using AquaMonitor.Application.Common.Interfaces.Persistence;
using AquaMonitor.Contracts.Authentication;
using ErrorOr;
using MediatR;

namespace AquaMonitor.Application.Authentication.Queries.Login;

public class LoginQueryHandler : IRequestHandler<LoginQuery, ErrorOr<AuthenticationResult>>
{
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUserRepository _userRepository;

    public LoginQueryHandler(IJwtTokenGenerator jwtTokenGenerator, IUserRepository userRepository, IPasswordHasher passwordHasher)
    {
        _jwtTokenGenerator = jwtTokenGenerator;
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<ErrorOr<AuthenticationResult>> Handle(LoginQuery query, CancellationToken cancellationToken)
    {
        var user = await _userRepository.FindUserByEmailAsync(query.Email);
        if (user is null)
        {
            return Domain.Common.Errors.Error.Authentication.InvalidCredential;
        }

        bool isPasswordValid = _passwordHasher.VerifyPassword(query.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            return Domain.Common.Errors.Error.Authentication.InvalidPassword;
        }

        var roles = await _userRepository.FindRolesByUserIdAsync(user.Id.Value);

        var token = _jwtTokenGenerator.GenerateToken(user, roles);
        
        return new AuthenticationResult
        (
            user,
            token
        );
    }
}