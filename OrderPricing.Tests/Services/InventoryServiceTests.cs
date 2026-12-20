using OrderPricing.Core.Services;
using Xunit;

namespace OrderPricing.Tests.Services;

public class InventoryServiceTests
{
    private readonly InventoryService _inventory = new();

    // Check that valid stock quantities are stored correctly.
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(50)]
    [InlineData(1000)]
    public void SetValidStock_StoresQuantity(int quantity)
    {
        _inventory.SetStock("P001", quantity);

        Assert.Equal(quantity,
            _inventory.GetAvailableQuantity("P001"));
    }

    // Unknown products should have zero available stock.
    [Fact]
    public void UnknownProduct_ReturnsZero()
    {
        Assert.Equal(0,
            _inventory.GetAvailableQuantity("UNKNOWN"));
    }

    // Check that existing stock can be updated.
    [Fact]
    public void UpdateStock_ReplacesPreviousQuantity()
    {
        _inventory.SetStock("P001", 50);
        _inventory.SetStock("P001", 20);

        Assert.Equal(20,
            _inventory.GetAvailableQuantity("P001"));
    }

    // Different products should have independent stock values.
    [Fact]
    public void DifferentProducts_HaveIndependentStock()
    {
        _inventory.SetStock("P001", 10);
        _inventory.SetStock("P002", 30);

        Assert.Equal(10,
            _inventory.GetAvailableQuantity("P001"));

        Assert.Equal(30,
            _inventory.GetAvailableQuantity("P002"));
    }

    // Negative quantities should be rejected.
    [Theory]
    [InlineData(-1)]
    [InlineData(-100)]
    public void NegativeStock_ThrowsException(int quantity)
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => _inventory.SetStock("P001", quantity));

        Assert.Equal("quantity", exception.ParamName);
    }

    // Invalid product IDs should be rejected.
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void InvalidProductId_ThrowsException(string? productId)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => _inventory.SetStock(productId!, 10));

        Assert.Equal("productId", exception.ParamName);
        Assert.Contains("Product ID is required.", exception.Message);
    }

    // A failed stock update should preserve the previous quantity.
    [Fact]
    public void InvalidUpdate_PreservesExistingStock()
    {
        _inventory.SetStock("P001", 50);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => _inventory.SetStock("P001", -1));

        Assert.Equal(50,
            _inventory.GetAvailableQuantity("P001"));
    }
}