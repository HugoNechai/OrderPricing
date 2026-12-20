using Moq;
using OrderPricing.Core;
using OrderPricing.Core.Models;
using OrderPricing.Core.Services;
using Xunit;

namespace OrderPricing.Tests.Services;

public class OrderServiceTests
{
    private readonly Mock<IInventoryService> _inventoryMock = new();
    private readonly Mock<IPromoCodeService> _promoMock = new();

    private readonly ShoppingCart _cart = new();
    private readonly OrderService _orderService;

    private readonly Product _keyboard =
        new("P001", "Keyboard", 299m);

    private readonly Product _mouse =
        new("P002", "Mouse", 199m);

    public OrderServiceTests()
    {
        var calculator = new OrderCalculator(_promoMock.Object);

        _orderService = new OrderService(
            _inventoryMock.Object, calculator);
    }

    // Reject a missing inventory service.
    [Fact]
    public void NullInventoryService_ThrowsException()
    {
        var calculator = new OrderCalculator(_promoMock.Object);

        var exception = Assert.Throws<ArgumentNullException>(
            () => new OrderService(null!, calculator));

        Assert.Equal("inventoryService", exception.ParamName);
    }

    // Reject a missing order calculator.
    [Fact]
    public void NullCalculator_ThrowsException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new OrderService(_inventoryMock.Object, null!));

        Assert.Equal("calculator", exception.ParamName);
    }

    // Reject an empty cart without checking stock.
    [Fact]
    public void EmptyCart_ThrowsException()
    {
        var exception = Assert.Throws<InvalidOperationException>(
            () => _orderService.Checkout(_cart));

        Assert.Equal(
            "The shopping cart is empty.",
            exception.Message);

        _inventoryMock.Verify(
            service => service.GetAvailableQuantity(
                It.IsAny<string>()),
            Times.Never());
    }

    // Reject a missing cart.
    [Fact]
    public void NullCart_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(
            () => _orderService.Checkout(null!));
    }

    // Test sufficient stock and the exact stock boundary.
    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(100)]
    public void SufficientStock_ReturnsCorrectTotal(int stock)
    {
        _cart.AddItem(_keyboard, 2);

        _inventoryMock.Setup(
            service => service.GetAvailableQuantity("P001"))
            .Returns(stock);

        decimal total = _orderService.Checkout(_cart);

        Assert.Equal(587.20m, total);

        _inventoryMock.Verify(
            service => service.GetAvailableQuantity("P001"),
            Times.Once());
    }

    // Reject orders when stock is insufficient.
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void InsufficientStock_ThrowsException(int stock)
    {
        _cart.AddItem(_keyboard, 2);

        _inventoryMock.Setup(
            service => service.GetAvailableQuantity("P001"))
            .Returns(stock);

        Assert.Throws<InvalidOperationException>(
            () => _orderService.Checkout(_cart));

        _promoMock.Verify(
            service => service.GetDiscount(It.IsAny<string?>()),
            Times.Never());
    }

    // Check an order containing multiple products.
    [Fact]
    public void MultipleProducts_ReturnsCorrectTotal()
    {
        _cart.AddItem(_keyboard, 2);
        _cart.AddItem(_mouse, 1);

        _inventoryMock.Setup(
            service => service.GetAvailableQuantity("P001"))
            .Returns(10);

        _inventoryMock.Setup(
            service => service.GetAvailableQuantity("P002"))
            .Returns(10);

        decimal total = _orderService.Checkout(_cart);

        Assert.Equal(717.30m, total);

        _inventoryMock.Verify(
            service => service.GetAvailableQuantity("P001"),
            Times.Once());

        _inventoryMock.Verify(
            service => service.GetAvailableQuantity("P002"),
            Times.Once());
    }

    // Reject the order if the second product is unavailable.
    [Fact]
    public void SecondProductUnavailable_RejectsOrder()
    {
        _cart.AddItem(_keyboard, 1);
        _cart.AddItem(_mouse, 1);

        _inventoryMock.Setup(
            service => service.GetAvailableQuantity("P001"))
            .Returns(10);

        _inventoryMock.Setup(
            service => service.GetAvailableQuantity("P002"))
            .Returns(0);

        var exception = Assert.Throws<InvalidOperationException>(
            () => _orderService.Checkout(_cart));

        Assert.Contains("P002", exception.Message);

        _promoMock.Verify(
            service => service.GetDiscount(It.IsAny<string?>()),
            Times.Never());
    }

    // Check combined VIP and promo code discounts.
    [Fact]
    public void VipWithPromoCode_ReturnsDiscountedTotal()
    {
        _cart.AddItem(_keyboard, 4);

        _inventoryMock.Setup(
            service => service.GetAvailableQuantity("P001"))
            .Returns(10);

        _promoMock.Setup(
            service => service.GetDiscount("SAVE15"))
            .Returns(0.15m);

        decimal total = _orderService.Checkout(
            _cart, true, "SAVE15");

        Assert.Equal(717.60m, total);
    }

    // Check behavior when the inventory service fails.
    [Fact]
    public void InventoryFailure_PropagatesException()
    {
        _cart.AddItem(_keyboard, 1);

        _inventoryMock.Setup(
            service => service.GetAvailableQuantity("P001"))
            .Throws(new InvalidOperationException(
                "Inventory service unavailable."));

        var exception = Assert.Throws<InvalidOperationException>(
            () => _orderService.Checkout(_cart));

        Assert.Equal(
            "Inventory service unavailable.",
            exception.Message);
    }
}