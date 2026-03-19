using AquaMonitor.Application.MonitoringObjects.Commands.Create;
using AquaMonitor.Application.MonitoringObjects.Commands.Update;
using AquaMonitor.Contracts.MonitoringObjects;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate;
using Mapster;

namespace AquaMonitor.API.Mapping;

public class MonitoringObjectMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateMonitoringObjectRequest, CreateMonitoringObjectCommand>();

        config.NewConfig<UpdateMonitoringObjectRequest, UpdateMonitoringObjectCommand>()
            .Ignore(dest => dest.Id);
    }
}