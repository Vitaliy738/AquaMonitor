using AquaMonitor.Application.MonitoringSubjects.Commands.Create;
using AquaMonitor.Application.MonitoringSubjects.Commands.Update;
using AquaMonitor.Contracts.MonitoringSubjects;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate;
using Mapster;

namespace AquaMonitor.API.Mapping;

public class MonitoringSubjectMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateMonitoringSubjectRequest, CreateMonitoringSubjectCommand>();

        config.NewConfig<UpdateMonitoringSubjectRequest, UpdateMonitoringSubjectCommand>()
            .Ignore(dest => dest.Id);

        config.NewConfig<MonitoringSubject, MonitoringSubjectResponse>()
            .Map(dest => dest.Id, src => src.Id.Value)
            .Map(dest => dest.IndustryBranchId, src => src.IndustryBranchId.Value)
            .Map(dest => dest.EdrpouCode, src => src.EdrpouCode.Value)
            .Map(dest => dest.ContactEmail, src => src.ContactEmail.Value)
            .Ignore(dest => dest.IndustryBranchName); 
    }
}