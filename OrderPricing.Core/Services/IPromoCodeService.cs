namespace OrderPricing.Core.Services;

public interface IPromoCodeService
{
    // Get the discount for a promo code.
    decimal GetDiscount(string? promoCode);
}
