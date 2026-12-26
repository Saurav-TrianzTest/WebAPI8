using Contoso.Logistics.Billing.Api.Application;
using Contoso.Logistics.Billing.Api.Contracts;
using Contoso.Logistics.Billing.Api.Domain;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.Logistics.Billing.Api.Controllers;

/// <summary>Invoices for delivered shipments.</summary>
[ApiController]
[Route("api/invoices")]
[Produces("application/json")]
public sealed class InvoicesController : ControllerBase
{
    private readonly InvoiceService _invoices;

    public InvoicesController(InvoiceService invoices)
    {
        _invoices = invoices;
    }

    /// <summary>Lists invoices, newest first.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResponse<InvoiceResponse>), StatusCodes.Status200OK)]
    public Task<PagedResponse<InvoiceResponse>> List(
        [FromQuery] InvoiceStatus? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default) =>
        _invoices.ListAsync(status, Math.Max(1, page), Math.Clamp(pageSize, 1, 200), cancellationToken);

    /// <summary>Gets one invoice.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(InvoiceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public Task<InvoiceResponse> Get(int id, CancellationToken cancellationToken) =>
        _invoices.GetAsync(id, cancellationToken);

    /// <summary>Raises a draft invoice for a delivered shipment.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(InvoiceResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<ActionResult<InvoiceResponse>> Create(CreateInvoiceRequest request, CancellationToken cancellationToken)
    {
        InvoiceResponse invoice = await _invoices.CreateForShipmentAsync(request, cancellationToken);
        return CreatedAtAction(nameof(Get), new { id = invoice.Id }, invoice);
    }

    /// <summary>Issues a draft invoice to the customer.</summary>
    [HttpPost("{id:int}/issue")]
    [ProducesResponseType(typeof(InvoiceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public Task<InvoiceResponse> Issue(int id, CancellationToken cancellationToken) =>
        _invoices.IssueAsync(id, cancellationToken);

    /// <summary>Records payment of an issued invoice.</summary>
    [HttpPost("{id:int}/payment")]
    [ProducesResponseType(typeof(InvoiceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public Task<InvoiceResponse> Pay(int id, PayInvoiceRequest request, CancellationToken cancellationToken) =>
        _invoices.PayAsync(id, request, cancellationToken);

    /// <summary>Voids a draft or issued invoice.</summary>
    [HttpPost("{id:int}/void")]
    [ProducesResponseType(typeof(InvoiceResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public Task<InvoiceResponse> Void(int id, CancellationToken cancellationToken) =>
        _invoices.VoidAsync(id, cancellationToken);
}
