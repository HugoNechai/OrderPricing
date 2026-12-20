using OrderPricing.Core.Models;
using Xunit;

namespace OrderPricing.Tests.Models;

public class ProductTests
{
    // Check that a valid product is created correctly.
    [Fact]
    public void ValidProduct_StoresCorrectValues()
    {
        var product = new Product("P001", "Keyboard", 299m);

        Assert.Equal("P001", product.Id);
        Assert.Equal("Keyboard", product.Name);
        Assert.Equal(299m, product.Price);
    }

    // Test invalid product IDs.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void InvalidId_ThrowsException(string? id)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Product(id!, "Keyboard", 299m));

        Assert.Equal("id", exception.ParamName);
        Assert.Contains("Product ID is required.", exception.Message);
    }

    // Test invalid product names.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void InvalidName_ThrowsException(string? name)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new Product("P001", name!, 299m));

        Assert.Equal("name", exception.ParamName);
        Assert.Contains("Product name is required.", exception.Message);
    }

    // Test invalid product prices.
    [Theory]
    [InlineData(-100)]
    [InlineData(-0.01)]
    [InlineData(0)]
    public void InvalidPrice_ThrowsException(decimal price)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new Product("P001", "Keyboard", price));

        Assert.Equal("price", exception.ParamName);
    }

    // Test valid prices, including a small positive value.
    [Theory]
    [InlineData(0.01)]
    [InlineData(100)]
    [InlineData(10000)]
    public void ValidPrice_IsAccepted(decimal price)
    {
        var product = new Product("P001", "Keyboard", price);

        Assert.Equal(price, product.Price);
    }
}