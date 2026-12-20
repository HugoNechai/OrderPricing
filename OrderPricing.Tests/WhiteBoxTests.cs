using OrderPricing.Core;
using Xunit;

namespace OrderPricing.Tests;

public class WhiteBoxTests
{
    private readonly OrderCalculator _calculator = new();

    // Test the path with an invalid order amount.
    [Fact]
    public void InvalidOrder_ThrowsException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.CalculateTotal(0m));
    }

    // Test the path without any discounts.
    [Fact]
    public void NoDiscount_ReturnsFullPriceWithShipping()
    {
        var result = _calculator.CalculateTotal(200m);

        Assert.Equal(249m, result);
    }

    // Test the path with a 10% discount.
    [Fact]
    public void MediumOrder_AppliesTenPercentDiscount()
    {
        var result = _calculator.CalculateTotal(600m);

        Assert.Equal(589m, result);
    }

    // Test the path with a 20% discount.
    [Fact]
    public void LargeOrder_AppliesTwentyPercentDiscount()
    {
        var result = _calculator.CalculateTotal(1500m);

        Assert.Equal(1200m, result);
    }

    // Test the path with a VIP discount.
    [Fact]
    public void VipCustomer_AppliesExtraDiscount()
    {
        var result = _calculator.CalculateTotal(200m, true);

        Assert.Equal(239m, result);
    }

    // Test the path with a valid promo code.
    [Fact]
    public void ValidPromoCode_AppliesExtraDiscount()
    {
        var result = _calculator.CalculateTotal(
            200m, false, "SAVE10");

        Assert.Equal(229m, result);
    }

    // Test the path with an invalid promo code.
    [Fact]
    public void InvalidPromoCode_DoesNotApplyDiscount()
    {
        var result = _calculator.CalculateTotal(
            200m, false, "INVALID");

        Assert.Equal(249m, result);
    }

    // Test the path with free shipping.
    [Fact]
    public void EligibleOrder_HasFreeShipping()
    {
        var result = _calculator.CalculateTotal(900m);

        Assert.Equal(810m, result);
    }
}
