using Contoso.Logistics.Billing.Api.Contracts;
using Contoso.Logistics.Billing.Api.Domain;
using Contoso.Logistics.Billing.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Contoso.Logistics.Billing.Api.Application;

public sealed class RateCardService
{
    private readonly BillingDbContext _db;
    private readonly BillingOptions _options;

    public RateCardService(BillingDbContext db, IOptions<BillingOptions> options)
    {
        _db = db;
        _options = options.Value;
    }

    public async Task<IReadOnlyList<RateCardResponse>> ListAsync(CancellationToken cancellationToken)
    {
        List<RateCard> cards = await _db.RateCards.AsNoTracking().OrderByDescending(r => r.ValidFrom).ToListAsync(cancellationToken);
        return cards.Select(RateCardResponse.From).ToList();
    }

    public async Task<RateCardResponse> CreateAsync(CreateRateCardRequest request, CancellationToken cancellationToken)
    {
        string code = request.Code.Trim().ToUpperInvariant();
        if (request.ValidTo is not null && request.ValidTo < request.ValidFrom)
        {
            throw new BusinessRuleException("ValidTo must not be earlier than ValidFrom.");
        }
        if (await _db.RateCards.AnyAsync(r => r.Code == code, cancellationToken))
        {
            throw new BusinessRuleException($"Rate card {code} already exists.");
        }

        var card = new RateCard(code, request.BaseCharge, request.RatePerKm, request.RatePerKg, _options.Currency,
            request.ValidFrom!.Value, request.ValidTo);
        _db.RateCards.Add(card);
        await _db.SaveChangesAsync(cancellationToken);
        return RateCardResponse.From(card);
    }
}
