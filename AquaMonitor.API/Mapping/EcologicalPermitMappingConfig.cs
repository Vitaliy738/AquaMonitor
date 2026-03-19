using AquaMonitor.Application.EcologicalPermits.Commands.Create;
using AquaMonitor.Application.EcologicalPermits.Commands.Update;
using AquaMonitor.Contracts.EcologicalPermits;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate;
using AquaMonitor.Domain.Aggregates.EcologicalPermitAggregate.Entity.PermitLimit;
using Mapster;

namespace AquaMonitor.API.Mapping;

public class EcologicalPermitMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateEcologicalPermitRequest, CreateEcologicalPermitCommand>();
        
        config.NewConfig<PermitLimitDto, CreatePermitLimitCommand>();

        config.NewConfig<UpdateEcologicalPermitRequest, UpdateEcologicalPermitCommand>()
            .Ignore(dest => dest.Id);

        config.NewConfig<EcologicalPermit, EcologicalPermitResponse>()
            .Map(dest => dest.Id, src => src.Id.Value)
            .Map(dest => dest.MonitoringSubjectId, src => src.MonitoringSubjectId.Value)
            .Ignore(dest => dest.MonitoringSubjectName);

        config.NewConfig<PermitLimit, PermitLimitResponse>()
            .Map(dest => dest.Id, src => src.Id.Value)
            .Map(dest => dest.WaterManagementWorkId, src => src.WaterManagementWorkId.Value)
            .Map(dest => dest.MonitoringObjectId, src => src.MonitoringObjectId.Value);
    }
}