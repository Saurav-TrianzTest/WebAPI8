namespace Contoso.Logistics.Shipments.Api.Infrastructure.Clients;

/// <summary>Vehicle as published by the Fleet module (GET /api/vehicles/{id}).</summary>
public sealed record FleetVehicle(int Id, string Registration, string Type, int CapacityKg, string Status, string? CurrentShipmentNumber);

/// <summary>Typed client for the Fleet module.</summary>
public sealed class FleetClient
{
    private const string Module = "Fleet";
    private readonly HttpClient _http;

    public FleetClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<FleetVehicle?> GetVehicleAsync(int vehicleId, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await ModuleHttp.SendAsync(Module,
            () => _http.GetAsync($"api/vehicles/{vehicleId}", cancellationToken), cancellationToken);
        return await ModuleHttp.ReadAsync<FleetVehicle>(response, Module, cancellationToken);
    }

    public async Task AssignAsync(int vehicleId, string shipmentNumber, int driverId, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await ModuleHttp.SendAsync(Module,
            () => _http.PostAsJsonAsync($"api/vehicles/{vehicleId}/assignments", new { shipmentNumber, driverId }, ModuleHttp.Json, cancellationToken),
            cancellationToken);
        await ModuleHttp.EnsureSuccessAsync(response, Module, cancellationToken);
    }

    public async Task ReleaseAsync(int vehicleId, string shipmentNumber, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await ModuleHttp.SendAsync(Module,
            () => _http.PostAsJsonAsync($"api/vehicles/{vehicleId}/release", new { shipmentNumber }, ModuleHttp.Json, cancellationToken),
            cancellationToken);
        await ModuleHttp.EnsureSuccessAsync(response, Module, cancellationToken);
    }
}
