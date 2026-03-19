namespace AquaMonitor.Domain.Common.Errors;

public static partial class Errors
{
    public static class EnvironmentalQualityStandard
    {
        public static ErrorOr.Error InvalidDateRange = ErrorOr.Error.Validation(
            code: "EnvironmentalQualityStandard.InvalidDateRange",
            description: "The expiration date cannot be earlier than the start date."
        );

        public static ErrorOr.Error EmptyRegulatoryDocument = ErrorOr.Error.Validation(
            code: "EnvironmentalQualityStandard.EmptyRegulatoryDocument",
            description: "Regulatory document is required."
        );

        public static ErrorOr.Error InvalidDeprecationDate = ErrorOr.Error.Validation(
            code: "EnvironmentalQualityStandard.InvalidDeprecationDate",
            description: "Standard cannot be deprecated retroactively before its valid from date."
        );
        
        public static ErrorOr.Error NoLimitsProvided = ErrorOr.Error.Validation(
            code: "EnvironmentalQualityStandard.NoLimitsProvided",
            description: "At least one limit type (PNEC, Annual Average, Max Allowable, or Biota) must be provided."
        );
    }
}