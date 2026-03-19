using AquaMonitor.Application.Authentication.Commands.Register;
using AquaMonitor.Application.Authentication.Queries.Login;
using AquaMonitor.Contracts.Authentication;
using Mapster;

namespace AquaMonitor.API.Mapping;

public class AuthenticationMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<RegisterRequest, RegisterCommand>();
        config.NewConfig<LoginRequest, LoginQuery>();
        config.NewConfig<AuthenticationResult, AuthenticationResponse>()
            .Map(dest => dest.Token, src => src.Token)
            .Map(dest => dest, src => src.User);
    }
}