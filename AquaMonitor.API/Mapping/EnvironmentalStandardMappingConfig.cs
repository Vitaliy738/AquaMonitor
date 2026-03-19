using AquaMonitor.Application.EnvironmentalStandards.Commands.Create;
using AquaMonitor.Application.EnvironmentalStandards.Commands.Update;
using AquaMonitor.Contracts.EnvironmentalStandards;
using AquaMonitor.Domain.Aggregates.EnvironmentalQualityStandardAggregate;
using Mapster;

namespace AquaMonitor.API.Mapping;

public class EnvironmentalStandardMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateEnvironmentalStandardRequest, CreateEnvironmentalStandardCommand>();

        config.NewConfig<UpdateEnvironmentalStandardRequest, UpdateEnvironmentalStandardCommand>()
            .Ignore(dest => dest.Id);

        config.NewConfig<EnvironmentalQualityStandard, EnvironmentalStandardResponse>()
            .Map(dest => dest.Id, src => src.Id.Value)
            .Map(dest => dest.PollutantId, src => src.PollutantId.Value)
            .Map(dest => dest.WaterObjectType, src => src.WaterMacroCategory.ToString())
            .Map(dest => dest.AnnualAverageLimit, src => src.AnnualAverageLimit.ValueMicrograms)
            .Map(dest => dest.MaxAllowableConcentration, src => src.MaxAllowableConcentration.ValueMicrograms)
            .Ignore(dest => dest.PollutantName);
    }
}