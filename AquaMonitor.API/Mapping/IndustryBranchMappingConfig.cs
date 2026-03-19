using AquaMonitor.Application.IndustryBranches.Create;
using AquaMonitor.Application.IndustryBranches.Update;
using AquaMonitor.Contracts.IndustryBranches;
using AquaMonitor.Domain.Aggregates.IndustryBranchAggregate;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.Entity.IndustryBranch;
using Mapster;

namespace AquaMonitor.API.Mapping;

public class IndustryBranchMappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<CreateIndustryBranchRequest, CreateIndustryBranchCommand>();

        config.NewConfig<UpdateIndustryBranchRequest, UpdateIndustryBranchCommand>()
            .Ignore(dest => dest.Id);

        config.NewConfig<IndustryBranch, IndustryBranchResponse>()
            .Map(dest => dest.Id, src => src.Id.Value);
    }
}