namespace Contoso.Logistics.Tracking.Api.Infrastructure.Clients;

/// <summary>Shipment as published by the Shipments module (GET /api/shipments/by-number/{number}).</summary>
public sealed record ShipmentSnapshot(int Id, string ShipmentNumber, string Status, string OriginCity, string DestinationCity);

/// <summary>Typed client for the Shipments module.</summary>
public sealed class ShipmentsClient
{
    private const string Module = "Shipments";
    private readonly HttpClient _http;

    public ShipmentsClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<ShipmentSnapshot?> GetByNumberAsync(string shipmentNumber, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await ModuleHttp.SendAsync(Module,
            () => _http.GetAsync($"api/shipments/by-number/{Uri.EscapeDataString(shipmentNumber)}", cancellationToken), cancellationToken);
        return await ModuleHttp.ReadAsync<ShipmentSnapshot>(response, Module, cancellationToken);
    }

    public async Task DispatchAsync(int shipmentId, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await ModuleHttp.SendAsync(Module,
            () => _http.PostAsync($"api/shipments/{shipmentId}/dispatch", content: null, cancellationToken), cancellationToken);
        await ModuleHttp.EnsureSuccessAsync(response, Module, cancellationToken);
    }

    public async Task DeliverAsync(int shipmentId, string receivedBy, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await ModuleHttp.SendAsync(Module,
            () => _http.PostAsJsonAsync($"api/shipments/{shipmentId}/delivery", new { receivedBy }, ModuleHttp.Json, cancellationToken),
            cancellationToken);
        await ModuleHttp.EnsureSuccessAsync(response, Module, cancellationToken);
    }
}
