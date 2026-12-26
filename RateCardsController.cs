using Contoso.Logistics.Billing.Api.Application;
using Contoso.Logistics.Billing.Api.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Contoso.Logistics.Billing.Api.Controllers;

/// <summary>Tariffs used to price invoices.</summary>
[ApiController]
[Route("api/rate-cards")]
[Produces("application/json")]
public sealed class RateCardsController : ControllerBase
{
    private readonly RateCardService _rateCards;

    public RateCardsController(RateCardService rateCards)
    {
        _rateCards = rateCards;
    }

    /// <summary>Lists rate cards, newest first.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RateCardResponse>), StatusCodes.Status200OK)]
    public Task<IReadOnlyList<RateCardResponse>> List(CancellationToken cancellationToken) =>
        _rateCards.ListAsync(cancellationToken);

    /// <summary>Adds a rate card in the billing currency.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(RateCardResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RateCardResponse>> Create(CreateRateCardRequest request, CancellationToken cancellationToken)
    {
        RateCardResponse card = await _rateCards.CreateAsync(request, cancellationToken);
        return Created($"/api/rate-cards/{card.Id}", card);
    }
}
