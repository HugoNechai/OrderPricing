using OrderPricing.Core;
using Xunit;

namespace OrderPricing.Tests;

public class DecisionTableTests
{
    private readonly OrderCalculator _calculator = new();

    // Test discount combinations for small orders.
    [Theory]
    [InlineData(400, false, null, 449)]
    [InlineData(400, true, null, 429)]
    [InlineData(400, false, "SAVE10", 409)]
    [InlineData(400, true, "SAVE10", 389)]
    public void SmallOrder_ReturnsExpectedTotal(
        decimal subtotal, bool isVip,
        string? promoCode, decimal expected)
    {
        var result = _calculator.CalculateTotal(
            subtotal, isVip, promoCode);

        Assert.Equal(expected, result);
    }

    // Test discount combinations for medium orders.
    [Theory]
    [InlineData(800, false, null, 720)]
    [InlineData(800, true, null, 680)]
    [InlineData(800, false, "SAVE10", 640)]
    [InlineData(800, true, "SAVE10", 600)]
    public void MediumOrder_ReturnsExpectedTotal(
        decimal subtotal, bool isVip,
        string? promoCode, decimal expected)
    {
        var result = _calculator.CalculateTotal(
            subtotal, isVip, promoCode);

        Assert.Equal(expected, result);
    }

    // Test discount combinations for large orders.
    [Theory]
    [InlineData(1200, false, null, 960)]
    [InlineData(1200, true, null, 900)]
    [InlineData(1200, false, "SAVE10", 840)]
    [InlineData(1200, true, "SAVE10", 780)]
    public void LargeOrder_ReturnsExpectedTotal(
        decimal subtotal, bool isVip,
        string? promoCode, decimal expected)
    {
        var result = _calculator.CalculateTotal(
            subtotal, isVip, promoCode);

        Assert.Equal(expected, result);
    }
}
