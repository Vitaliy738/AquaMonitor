namespace AquaMonitor.Contracts.IndustryBranches;

public record CreateIndustryBranchRequest (
    string Code, 
    string Name, 
    string Description
);