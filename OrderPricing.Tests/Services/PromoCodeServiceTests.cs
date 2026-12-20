using OrderPricing.Core.Services;
using Xunit;

namespace OrderPricing.Tests.Services;

public class PromoCodeServiceTests
{
    private readonly PromoCodeService _promoService = new();

    // Check discounts for valid promo codes.
    [Theory]
    [InlineData("SAVE10", 0.10)]
    [InlineData("SAVE15", 0.15)]
    [InlineData("SAVE20", 0.20)]
    public void ValidPromoCode_ReturnsCorrectDiscount(
        string promoCode, decimal expected)
    {
        decimal discount = _promoService.GetDiscount(promoCode);

        Assert.Equal(expected, discount);
    }

    // Unknown promo codes should not apply a discount.
    [Theory]
    [InlineData("UNKNOWN")]
    [InlineData("SAVE50")]
    [InlineData("INVALID")]
    public void UnknownPromoCode_ReturnsZero(string promoCode)
    {
        Assert.Equal(0m, _promoService.GetDiscount(promoCode));
    }

    // Missing or empty promo codes should return zero.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void MissingPromoCode_ReturnsZero(string? promoCode)
    {
        Assert.Equal(0m, _promoService.GetDiscount(promoCode));
    }

    // Check that promo codes are case-sensitive.
    [Theory]
    [InlineData("save10")]
    [InlineData("Save15")]
    [InlineData("save20")]
    public void IncorrectCase_ReturnsZero(string promoCode)
    {
        Assert.Equal(0m, _promoService.GetDiscount(promoCode));
    }

    // Promo codes with extra spaces should be rejected.
    [Theory]
    [InlineData(" SAVE10")]
    [InlineData("SAVE10 ")]
    public void PromoCodeWithSpaces_ReturnsZero(string promoCode)
    {
        Assert.Equal(0m, _promoService.GetDiscount(promoCode));
    }
}
