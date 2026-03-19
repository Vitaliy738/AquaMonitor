using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Entity.RiverBasin.ValueObject;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.Enum;
using AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate.ValueObjects;
using AquaMonitor.Domain.Aggregates.MonitoringSubjectsAggregate.ValueObject;
using AquaMonitor.Domain.Common.Errors;
using AquaMonitor.Domain.Models;
using ErrorOr;

namespace AquaMonitor.Domain.Aggregates.MonitoringObjectAggregate;

public class MonitoringObject : AggregateRoot<MonitoringObjectId>
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    public string StationCode { get; private set; } 
    public KatottgCode KatottgCode { get; private set; }
    public WaterObjectType WaterObjectType { get; private set; } 
    public bool IsHeavilyModifiedOrArtificial { get; private set; }
    
    public RiverBasinId RiverBasinId { get; private set; }
    
    public GeoLocation Location { get; private set; } 
    public SurfaceArea SurfaceArea { get; private set; }
    
#pragma warning disable CS8618
    private MonitoringObject() : base() { }
#pragma warning restore CS8618

    private MonitoringObject(
        MonitoringObjectId id,
        string name,
        string description,
        string stationCode,
        KatottgCode katottgCode,
        WaterObjectType waterObjectType,
        bool isHeavilyModifiedOrArtificial,
        RiverBasinId riverBasinId,
        GeoLocation location,
        SurfaceArea surfaceArea) : base(id)
    {
        Name = name;
        Description = description;
        StationCode = stationCode;
        KatottgCode = katottgCode;
        WaterObjectType = waterObjectType;
        IsHeavilyModifiedOrArtificial = isHeavilyModifiedOrArtificial;
        RiverBasinId = riverBasinId;
        Location = location;
        SurfaceArea = surfaceArea;
    }

    public static ErrorOr<MonitoringObject> Create(
        string name,
        string description,
        string stationCode,
        KatottgCode katottgCode,
        WaterObjectType waterObjectType,
        bool isHeavilyModifiedOrArtificial,
        RiverBasinId riverBasinId,
        GeoLocation geoLocation,
        SurfaceArea surfaceAreaKm2)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Errors.MonitoringObject.EmptyName;

        if (string.IsNullOrWhiteSpace(stationCode))
            return Errors.MonitoringObject.EmptyStationCode;

        return new MonitoringObject(
            MonitoringObjectId.CreateUnique(),
            name,
            description,
            stationCode,
            katottgCode,
            waterObjectType,
            isHeavilyModifiedOrArtificial,
            riverBasinId,
            geoLocation,
            surfaceAreaKm2
        );
    }
    
    public ErrorOr<Success> Update(
        string name,
        string description,
        bool isHeavilyModifiedOrArtificial,
        SurfaceArea surfaceAreaKm2)
    {
        if (string.IsNullOrWhiteSpace(name))
            return Errors.MonitoringObject.EmptyName;

        Name = name;
        Description = description;
        IsHeavilyModifiedOrArtificial = isHeavilyModifiedOrArtificial;
        SurfaceArea = surfaceAreaKm2;

        return Result.Success;
    }
}