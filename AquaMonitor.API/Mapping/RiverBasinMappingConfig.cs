using AquaMonitor.Application.RiverBasins.Commands.Create;
using AquaMonitor.Application.RiverBasins.Commands.Update;
using AquaMonitor.Contracts.RiverBasins;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin;
using AquaMonitor.Domain.Aggregates.RiverBasinAggregate;
using Mapster;

namespace AquaMonitor.API.Mapping;

public class RiverBasinMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateRiverBasinRequest, CreateRiverBasinCommand>();

        config.NewConfig<UpdateRiverBasinRequest, UpdateRiverBasinCommand>()
            .Ignore(dest => dest.Id);

        config.NewConfig<RiverBasin, RiverBasinResponse>()
            .Map(dest => dest.Id, src => src.Id.Value);
    }
}