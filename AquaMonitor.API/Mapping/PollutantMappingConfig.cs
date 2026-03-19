using AquaMonitor.Application.Pollutants.Commands.Create;
using AquaMonitor.Application.Pollutants.Commands.Update;
using AquaMonitor.Contracts.Pollutants;
using AquaMonitor.Domain.Aggregates.PollutantAggregate;
using Mapster;

namespace AquaMonitor.API.Mapping;

public class PollutantMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreatePollutantRequest, CreatePollutantCommand>();

        config.NewConfig<UpdatePollutantRequest, UpdatePollutantCommand>()
            .Ignore(dest => dest.Id);

        config.NewConfig<Pollutant, PollutantResponse>()
            .Map(dest => dest.Id, src => src.Id.Value);
    }
}