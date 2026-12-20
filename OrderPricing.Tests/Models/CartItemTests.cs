using OrderPricing.Core.Models;
using Xunit;

namespace OrderPricing.Tests.Models;

public class CartItemTests
{
    private readonly Product _product =
        new("P001", "Keyboard", 299m);

    // Check that a valid cart item stores the correct values.
    [Fact]
    public void ValidCartItem_StoresCorrectValues()
    {
        var item = new CartItem(_product, 2);

        Assert.Same(_product, item.Product);
        Assert.Equal(2, item.Quantity);
    }

    // Check that a missing product is rejected.
    [Fact]
    public void NullProduct_ThrowsException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new CartItem(null!, 1));

        Assert.Equal("product", exception.ParamName);
    }

    // Test quantities outside the allowed range.
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(101)]
    [InlineData(150)]
    public void InvalidQuantity_ThrowsException(int quantity)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new CartItem(_product, quantity));

        Assert.Equal("quantity", exception.ParamName);
    }

    // Test valid quantities and boundary values.
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(50)]
    [InlineData(99)]
    [InlineData(100)]
    public void ValidQuantity_IsAccepted(int quantity)
    {
        var item = new CartItem(_product, quantity);

        Assert.Equal(quantity, item.Quantity);
    }

    // Check the total price for different quantities.
    [Theory]
    [InlineData(1, 299)]
    [InlineData(2, 598)]
    [InlineData(5, 1495)]
    [InlineData(100, 29900)]
    public void TotalPrice_ReturnsExpectedValue(
        int quantity, decimal expected)
    {
        var item = new CartItem(_product, quantity);

        Assert.Equal(expected, item.TotalPrice);
    }
}
