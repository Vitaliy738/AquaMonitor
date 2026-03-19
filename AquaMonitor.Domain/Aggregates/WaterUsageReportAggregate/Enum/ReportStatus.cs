namespace AquaMonitor.Domain.Aggregates.WaterUsageReportAggregate.Enum;

public enum ReportStatus
{
    Draft,      // Чернетка (редагується)
    Submitted,  // Підписано ЕЦП і відправлено
    Verified,   // Перевірено системою/інспектором (прийнято до обліку)
    Rejected    // Відхилено (є помилки)
}