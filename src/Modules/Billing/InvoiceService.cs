using Contoso.Logistics.Billing.Api.Contracts;
using Contoso.Logistics.Billing.Api.Domain;
using Contoso.Logistics.Billing.Api.Infrastructure;
using Contoso.Logistics.Billing.Api.Infrastructure.Clients;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Contoso.Logistics.Billing.Api.Application;

/// <summary>Invoices delivered shipments (delivery data comes from the Shipments module).</summary>
public sealed class InvoiceService
{
    private readonly BillingDbContext _db;
    private readonly ShipmentsClient _shipments;
    private readonly BillingOptions _options;
    private readonly TimeProvider _clock;
    private readonly ILogger<InvoiceService> _logger;

    public InvoiceService(BillingDbContext db, ShipmentsClient shipments, IOptions<BillingOptions> options, TimeProvider clock, ILogger<InvoiceService> logger)
    {
        _db = db;
        _shipments = shipments;
        _options = options.Value;
        _clock = clock;
        _logger = logger;
    }

    public async Task<PagedResponse<InvoiceResponse>> ListAsync(InvoiceStatus? status, int page, int pageSize, CancellationToken cancellationToken)
    {
        IQueryable<Invoice> query = _db.Invoices.AsNoTracking();
        if (status is not null)
        {
            query = query.Where(i => i.Status == status);
        }

        int total = await query.CountAsync(cancellationToken);
        List<Invoice> items = await query
            .OrderByDescending(i => i.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
        return new PagedResponse<InvoiceResponse>(items.Select(InvoiceResponse.From).ToList(), page, pageSize, total);
    }

    public async Task<InvoiceResponse> GetAsync(int id, CancellationToken cancellationToken) =>
        InvoiceResponse.From(await FindAsync(id, cancellationToken));

    public async Task<InvoiceResponse> CreateForShipmentAsync(CreateInvoiceRequest request, CancellationToken cancellationToken)
    {
        string shipmentNumber = request.ShipmentNumber.Trim().ToUpperInvariant();
        if (await _db.Invoices.AnyAsync(i => i.ShipmentNumber == shipmentNumber && i.Status != InvoiceStatus.Void, cancellationToken))
        {
            throw new BusinessRuleException($"Shipment {shipmentNumber} has already been invoiced.");
        }

        DeliveredShipment shipment = await _shipments.GetByNumberAsync(shipmentNumber, cancellationToken)
                                     ?? throw new NotFoundException($"Shipment {shipmentNumber} does not exist.");
        if (shipment.Status != "Delivered" || shipment.DeliveredUtc is null)
        {
            throw new BusinessRuleException($"Shipment {shipmentNumber} is {shipment.Status}; only delivered shipments can be invoiced.");
        }

        DateOnly deliveryDate = DateOnly.FromDateTime(shipment.DeliveredUtc.Value);
        List<RateCard> cards = await _db.RateCards.AsNoTracking()
            .Where(r => r.Currency == _options.Currency)
            .ToListAsync(cancellationToken);
        RateCard rateCard = cards.Where(r => r.AppliesOn(deliveryDate)).OrderByDescending(r => r.ValidFrom).FirstOrDefault()
                            ?? throw new BusinessRuleException($"No {_options.Currency} rate card is valid on {deliveryDate:yyyy-MM-dd}.");

        Invoice invoice = Invoice.ForDeliveredShipment(shipment.ShipmentNumber, shipment.CustomerReference, shipment.DistanceKm,
            shipment.WeightKg, rateCard, _options.TaxRate, _clock.GetUtcNow().UtcDateTime);
        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync(cancellationToken);
        _logger.LogInformation("Invoice {InvoiceNumber} raised for shipment {ShipmentNumber}: {Gross} {Currency}",
            invoice.InvoiceNumber, invoice.ShipmentNumber, invoice.GrossAmount, invoice.Currency);
        return InvoiceResponse.From(invoice);
    }

    public async Task<InvoiceResponse> IssueAsync(int id, CancellationToken cancellationToken)
    {
        Invoice invoice = await FindAsync(id, cancellationToken);
        invoice.Issue(_options.PaymentTermsDays, _clock.GetUtcNow().UtcDateTime);
        await _db.SaveChangesAsync(cancellationToken);
        return InvoiceResponse.From(invoice);
    }

    public async Task<InvoiceResponse> PayAsync(int id, PayInvoiceRequest request, CancellationToken cancellationToken)
    {
        Invoice invoice = await FindAsync(id, cancellationToken);
        invoice.MarkPaid(request.PaymentReference.Trim(), _clock.GetUtcNow().UtcDateTime);
        await _db.SaveChangesAsync(cancellationToken);
        return InvoiceResponse.From(invoice);
    }

    public async Task<InvoiceResponse> VoidAsync(int id, CancellationToken cancellationToken)
    {
        Invoice invoice = await FindAsync(id, cancellationToken);
        invoice.MarkVoid();
        await _db.SaveChangesAsync(cancellationToken);
        return InvoiceResponse.From(invoice);
    }

    private async Task<Invoice> FindAsync(int id, CancellationToken cancellationToken) =>
        await _db.Invoices.SingleOrDefaultAsync(i => i.Id == id, cancellationToken)
        ?? throw new NotFoundException($"Invoice {id} does not exist.");
}
