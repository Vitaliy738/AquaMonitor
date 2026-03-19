# Aqua monitor

A system for tracking special water usage and ecological monitoring. It ensures compliance with limits defined in ecological permits and aggregates data from enterprise reports.

## Architecture and Technologies
* **Backend:** C#, .NET, ASP.NET Core Web API.
* **Database:** Microsoft SQL Server, Entity Framework Core.
* **Patterns:** Domain-Driven Design (DDD), CQRS (MediatR).

## Core Features
1. **Ecological Permits:** Registration of permits with quota detailing (`Permit Limits`) strictly by monitoring objects (wells, water outlets) and target work types.
2. **Water Usage Reports:** Recording actual volumes of water intake and discharge with a strict relational link of records (`WaterUsageRecord`) to specific permit limits.
3. **Balance Control:** Isolated calculation of used and remaining water volumes per calendar year, monitoring objects, and types of water management works. Detection of ecological quota exceedances.
4. **Reference Data Management:** Standardized registers of pollutants, water quality measurement methodologies, and work classifiers.

## Domain Structure
Key aggregates and entities:
* `EcologicalPermit` contains a collection of `PermitLimit`.
* `WaterUsageReport` contains a collection of `WaterUsageRecord`.
* Reference data objects: `MonitoringSubject`, `MonitoringObject`, `WaterManagementWork`, `QualityParameterResults`.

## Local Development Setup

### Prerequisites
* .NET SDK 9.0
* Microsoft SQL Server

### Configuration
The repository does not contain sensitive connection strings or JWT secrets. You must configure them locally using the .NET Secret Manager before running the application.

1. Navigate to the API project directory:
   ```bash
   cd src/AquaMonitor.Api

2. Set the database connection string:
    ```bash
    dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER;Database=AquaMonitorDb;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"

3. Set a secure JWT secret (minimum 32 characters):
    ```bash
    dotnet user-secrets set "JwtSettings:Secret" "YOUR_SUPER_SECRET_KEY_MINIMUM_32_CHARS_LONG"

### Database Setup
Apply migrations to deploy the database schema:

    dotnet ef database update

### Running the Application

    dotnet run --project src/AquaMonitor.Api
