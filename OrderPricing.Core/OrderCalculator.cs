using OrderPricing.Core.Services;

namespace OrderPricing.Core;

public class OrderCalculator
{
    private readonly IPromoCodeService _promoCodeService;

    // Use the default promo code service.
    public OrderCalculator() : this(new PromoCodeService())
    {
    }

    // Allow dependency injection for testing.
    public OrderCalculator(IPromoCodeService promoCodeService)
    {
        ArgumentNullException.ThrowIfNull(promoCodeService);
        _promoCodeService = promoCodeService;
    }

    public decimal CalculateTotal(
        decimal subtotal,
        bool isVip = false,
        string? promoCode = null)
    {
        // Check if the order amount is valid.
        if (subtotal <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(subtotal));
        }

        decimal discount = 0m;

        // Apply a discount based on the order amount.
        if (subtotal >= 1000m)
        {
            discount = 0.20m;
        }
        else if (subtotal >= 500m)
        {
            discount = 0.10m;
        }

        // Add an extra discount for VIP customers.
        if (isVip)
        {
            discount += 0.05m;
        }

        // Get the discount from the promo code service.
        discount += _promoCodeService.GetDiscount(promoCode);

        // Calculate the shipping cost.
        decimal shipping = subtotal >= 750m ? 0m : 49m;

        // Calculate the final price after discounts and shipping.
        decimal total = subtotal * (1m - discount) + shipping;

        // Round the final price to two decimal places.
        return Math.Round(total, 2, MidpointRounding.AwayFromZero);
    }
}
