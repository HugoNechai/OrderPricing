namespace OrderPricing.Core.Services;

public class PromoCodeService : IPromoCodeService
{
    // Store available promo codes and their discounts.
    private readonly Dictionary<string, decimal> _promoCodes = new()
    {
        { "SAVE10", 0.10m },
        { "SAVE15", 0.15m },
        { "SAVE20", 0.20m }
    };

    public decimal GetDiscount(string? promoCode)
    {
        // Check if a promo code was provided.
        if (string.IsNullOrWhiteSpace(promoCode))
        {
            return 0m;
        }

        // Return the discount for a valid promo code.
        return _promoCodes.TryGetValue(promoCode, out decimal discount)
            ? discount
            : 0m;
    }
}
