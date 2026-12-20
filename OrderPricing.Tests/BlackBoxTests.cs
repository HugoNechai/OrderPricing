using OrderPricing.Core;
using Xunit;

namespace OrderPricing.Tests;

public class BlackBoxTests
{
    private readonly OrderCalculator _calculator = new();

    // Test invalid order amounts.
    [Theory]
    [InlineData(-100)]
    [InlineData(-0.01)]
    [InlineData(0)]
    public void InvalidSubtotal_ThrowsException(decimal subtotal)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.CalculateTotal(subtotal));
    }

    // Test different discount groups.
    [Theory]
    [InlineData(100, 149)]
    [InlineData(600, 589)]
    [InlineData(1200, 960)]
    public void ValidSubtotal_ReturnsExpectedTotal(
        decimal subtotal, decimal expected)
    {
        var result = _calculator.CalculateTotal(subtotal);

        Assert.Equal(expected, result);
    }

    // Test values around the discount boundaries.
    [Theory]
    [InlineData(499.99, 548.99)]
    [InlineData(500, 499)]
    [InlineData(500.01, 499.01)]
    [InlineData(999.99, 899.99)]
    [InlineData(1000, 800)]
    [InlineData(1000.01, 800.01)]
    public void DiscountBoundaries_ReturnExpectedTotal(
        decimal subtotal, decimal expected)
    {
        var result = _calculator.CalculateTotal(subtotal);

        Assert.Equal(expected, result);
    }

    // Test values around the free shipping boundary.
    [Theory]
    [InlineData(749.99, 723.99)]
    [InlineData(750, 675)]
    [InlineData(750.01, 675.01)]
    public void ShippingBoundary_ReturnsExpectedTotal(
        decimal subtotal, decimal expected)
    {
        var result = _calculator.CalculateTotal(subtotal);

        Assert.Equal(expected, result);
    }
}
