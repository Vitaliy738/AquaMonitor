namespace AquaMonitor.Domain.Aggregates.SubjectRepresentativeAggregate.Enums;

public enum RepresentativeRole
{
    // Рівень природокористувача (Підприємство)
    EnterpriseOwner = 1,         // Керівник підприємства
    EnterpriseEcologist = 2,     // Еколог підприємства

    // Регіональний/Басейновий рівень
    BasinWaterManager = 10,      // Спеціаліст басейнового управління (БУВР/РОВР)
    StateLaboratoryEcologist = 11, // Еколог державної лабораторії

    // Національний рівень
    NationalInspector = 20,      // Інспектор Держекоінспекції / Міндовкілля

    // Технічний рівень
    SystemAdmin = 99             // Адміністратор системи
}