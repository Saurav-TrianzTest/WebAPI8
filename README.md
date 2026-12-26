# Contoso Logistics

Road-freight operations for Contoso Logistics: fleet, shipments, tracking and billing.
Contoso Logistics is one ASP.NET Core 8 Web API application split into four modules. Each module is a
self-contained Web API (its own controllers, application services, domain model, EF Core data access and
database schema), deployable on its own and reachable through `/api/...` routes and Swagger.

| Module | Project | Folder | Local URL | Schema | Calls | Responsibility |
|---|---|---|---|---|---|---|
| Fleet | `Contoso.Logistics.Fleet.Api` | `src/Modules/Fleet/` | https://localhost:7101 | `fleet` | - | Vehicles, drivers and vehicle assignments |
| Shipments | `Contoso.Logistics.Shipments.Api` | `src/Modules/Shipments/` | https://localhost:7102 | `shipments` | Fleet | Shipment booking, vehicle assignment, dispatch and delivery |
| Tracking | `Contoso.Logistics.Tracking.Api` | `src/Modules/Tracking/` | https://localhost:7103 | `tracking` | Shipments | Tracking events; pick-up and delivery scans drive the shipment status |
| Billing | `Contoso.Logistics.Billing.Api` | `src/Modules/Billing/` | https://localhost:7104 | `billing` | Shipments | Rate cards and invoices for delivered shipments |

## Module structure

```
Controllers/              [ApiController] controllers (ControllerBase), routes under /api
Contracts/                request DTOs (validated with DataAnnotations) and response records
Application/              application services: use cases, orchestration, calls to other modules
Domain/                   entities with behaviour, enums, domain exceptions
Infrastructure/           EF Core DbContext + IEntityTypeConfiguration classes, problem-details exception handler
Infrastructure/Clients/   typed HttpClients for other modules (resilience handler, problem-detail mapping)
Program.cs                minimal hosting: services, AddControllers, MapControllers, health checks, Swagger
appsettings*.json         connection string, other modules' base URLs
*.http                    example requests for the module
```

## End-to-end flow

1. **Fleet** – register vehicles and drivers (`POST /api/vehicles`, `POST /api/drivers`).
2. **Shipments** – book a shipment (`POST /api/shipments`), then assign a vehicle and driver
   (`POST /api/shipments/{id}/assignment`). Shipments checks capacity and asks Fleet to reserve the vehicle
   (`POST /api/vehicles/{id}/assignments`), which checks availability and the driver's licence.
3. **Tracking** – scans are posted to `POST /api/tracking/{shipmentNumber}/events`. A `PickedUp` scan dispatches the
   shipment (`POST /api/shipments/{id}/dispatch`); a `Delivered` scan delivers it
   (`POST /api/shipments/{id}/delivery`), and Shipments releases the vehicle in Fleet (`POST /api/vehicles/{id}/release`).
4. **Billing** – `POST /api/invoices` with the shipment number reads the delivered shipment from Shipments
   (`GET /api/shipments/by-number/{number}`), prices it with the rate card valid on the delivery date and raises a
   draft invoice; then issue it and record the payment.

Errors are returned as RFC 7807 problem details: 400 validation, 404 not found, 409 business rule or concurrency
conflict, 503 when a dependent module cannot be reached (after the standard resilience retries).

## Run locally

1. Run the scripts in `database/` in order against SQL Server LocalDB (`10_Database.sql` ... `90_SeedData.sql`).
2. `dotnet build Contoso.Logistics.sln`
3. Start the modules (each in its own terminal, or as multiple startup projects in Visual Studio):

   ```
   dotnet run --project src/Modules/Fleet --launch-profile https
   dotnet run --project src/Modules/Shipments --launch-profile https
   dotnet run --project src/Modules/Tracking --launch-profile https
   dotnet run --project src/Modules/Billing --launch-profile https
   ```

4. Open `https://localhost:7101/swagger` (Fleet) ... `https://localhost:7104/swagger` (Billing), or run the `.http`
   files in Visual Studio / VS Code in the order of the flow above. `GET /health` checks each module and its database.

## Configuration

| Setting | Module | Meaning |
|---|---|---|
| `ConnectionStrings:<Module>Db` | all | SQL Server connection (all schemas live in database `ContosoLogistics`) |
| `Modules:Fleet:BaseUrl` | Shipments | base address of the Fleet API |
| `Modules:Shipments:BaseUrl` | Tracking, Billing | base address of the Shipments API |
| `Billing:Currency`, `Billing:TaxRate`, `Billing:PaymentTermsDays` | Billing | invoicing rules (validated at start-up) |

Authentication and rate limiting are applied by the API gateway in front of the modules.
