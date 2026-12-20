using OrderPricing.Core.Models;
using Xunit;

namespace OrderPricing.Tests.Models;

public class ShoppingCartTests
{
    private readonly ShoppingCart _cart = new();

    private readonly Product _keyboard =
        new("P001", "Keyboard", 299m);

    private readonly Product _mouse =
        new("P002", "Mouse", 199m);

    // Check the initial state of the cart.
    [Fact]
    public void NewCart_IsEmpty()
    {
        Assert.True(_cart.IsEmpty);
        Assert.Empty(_cart.Items);
        Assert.Equal(0m, _cart.Subtotal);
    }

    // Add a single product to the cart.
    [Fact]
    public void AddItem_AddsProductToCart()
    {
        _cart.AddItem(_keyboard, 2);

        Assert.Single(_cart.Items);
        Assert.False(_cart.IsEmpty);
        Assert.Equal(2, _cart.Items[0].Quantity);
        Assert.Equal(598m, _cart.Subtotal);
    }

    // Add different products to the cart.
    [Fact]
    public void AddDifferentProducts_CalculatesSubtotal()
    {
        _cart.AddItem(_keyboard, 2);
        _cart.AddItem(_mouse, 1);

        Assert.Equal(2, _cart.Items.Count);
        Assert.Equal(797m, _cart.Subtotal);
    }

    // Adding the same product should increase its quantity.
    [Fact]
    public void AddSameProduct_UpdatesQuantity()
    {
        _cart.AddItem(_keyboard, 2);
        _cart.AddItem(_keyboard, 3);

        Assert.Single(_cart.Items);
        Assert.Equal(5, _cart.Items[0].Quantity);
        Assert.Equal(1495m, _cart.Subtotal);
    }

    // Check the maximum allowed quantity.
    [Fact]
    public void AddSameProduct_ReachesMaximumQuantity()
    {
        _cart.AddItem(_keyboard, 99);
        _cart.AddItem(_keyboard, 1);

        Assert.Equal(100, _cart.Items[0].Quantity);
    }

    // A failed update should not change the cart.
    [Fact]
    public void ExceedMaximumQuantity_PreservesCart()
    {
        _cart.AddItem(_keyboard, 100);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => _cart.AddItem(_keyboard, 1));

        Assert.Single(_cart.Items);
        Assert.Equal(100, _cart.Items[0].Quantity);
        Assert.Equal(29900m, _cart.Subtotal);
    }

    // Invalid quantities should not change the cart.
    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(101)]
    public void AddInvalidQuantity_PreservesEmptyCart(int quantity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _cart.AddItem(_keyboard, quantity));

        Assert.True(_cart.IsEmpty);
        Assert.Equal(0m, _cart.Subtotal);
    }

    // Remove an existing product.
    [Fact]
    public void RemoveExistingProduct_UpdatesSubtotal()
    {
        _cart.AddItem(_keyboard, 1);
        _cart.AddItem(_mouse, 1);

        bool removed = _cart.RemoveItem("P001");

        Assert.True(removed);
        Assert.Single(_cart.Items);
        Assert.Equal(199m, _cart.Subtotal);
    }

    // Removing an unknown product should not change the cart.
    [Fact]
    public void RemoveUnknownProduct_PreservesCart()
    {
        _cart.AddItem(_keyboard, 1);

        bool removed = _cart.RemoveItem("UNKNOWN");

        Assert.False(removed);
        Assert.Single(_cart.Items);
        Assert.Equal(299m, _cart.Subtotal);
    }

    // Removing the last product should leave an empty cart.
    [Fact]
    public void RemoveLastProduct_LeavesEmptyCart()
    {
        _cart.AddItem(_keyboard, 1);
        _cart.RemoveItem("P001");

        Assert.True(_cart.IsEmpty);
        Assert.Empty(_cart.Items);
        Assert.Equal(0m, _cart.Subtotal);
    }

    // Keep the original price when adding the same product.
    [Fact]
    public void AddSameProductWithNewPrice_KeepsOriginalPrice()
    {
        var updatedProduct = new Product(
            "P001", "Keyboard", 399m);

        _cart.AddItem(_keyboard, 1);
        _cart.AddItem(updatedProduct, 1);

        Assert.Single(_cart.Items);
        Assert.Equal(299m, _cart.Items[0].Product.Price);
        Assert.Equal(598m, _cart.Subtotal);
    }
}
