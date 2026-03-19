namespace AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Enum;

public enum WaterObjectType
{
    River,
    Lake,
    Reservoir,
    TransitionalWater,  // Лимани, естуарії
    CoastalWater,       // Морська акваторія
    Groundwater         // Підземні води
}

public enum WaterMacroCategory
{
    InlandSurfaceWater,          // річки, озера, штучні масиви (згідно з Додатком 8)
    CoastalAndTransitionalWater, // перехідні та прибережні води (згідно з Додатком 8)
    Groundwater                  // підземні води (для інших нормативних актів)
}