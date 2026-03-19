namespace AquaMonitor.Domain.Common.Errors;

public static partial class Errors
{
    public static class EcologicalPermit
    {
        public static ErrorOr.Error InvalidDateRange = ErrorOr.Error.Validation(
            code: "EcologicalPermit.InvalidDateRange",
            description: "The expiration date must be later than the date of issue."
        );

        public static ErrorOr.Error EmptyIssuingAuthority = ErrorOr.Error.Validation(
            code: "EcologicalPermit.EmptyIssuingAuthority",
            description: "The issuing authority cannot be empty."
        );

        public static ErrorOr.Error NegativeVolume = ErrorOr.Error.Validation(
            code: "EcologicalPermit.NegativeVolume",
            description: "The volume limit cannot be negative."
        );

        public static ErrorOr.Error DuplicateLimit = ErrorOr.Error.Conflict(
            code: "EcologicalPermit.DuplicateLimit",
            description: "A limit for this monitoring object and work type already exists."
        );
    }
}