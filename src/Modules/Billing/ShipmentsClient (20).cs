namespace Contoso.Logistics.Billing.Api.Infrastructure.Clients;

/// <summary>Shipment as published by the Shipments module (GET /api/shipments/by-number/{number}).</summary>
public sealed record DeliveredShipment(
    int Id,
    string ShipmentNumber,
    string CustomerReference,
    string Status,
    int DistanceKm,
    int WeightKg,
    DateTime? DeliveredUtc);

/// <summary>Typed client for the Shipments module.</summary>
public sealed class ShipmentsClient
{
    private const string Module = "Shipments";
    private readonly HttpClient _http;

    public ShipmentsClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<DeliveredShipment?> GetByNumberAsync(string shipmentNumber, CancellationToken cancellationToken)
    {
        using HttpResponseMessage response = await ModuleHttp.SendAsync(Module,
            () => _http.GetAsync($"api/shipments/by-number/{Uri.EscapeDataString(shipmentNumber)}", cancellationToken), cancellationToken);
        return await ModuleHttp.ReadAsync<DeliveredShipment>(response, Module, cancellationToken);
    }
}
