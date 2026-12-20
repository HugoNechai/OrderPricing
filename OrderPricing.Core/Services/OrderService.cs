using OrderPricing.Core.Models;

namespace OrderPricing.Core.Services;

public class OrderService
{
    private readonly IInventoryService _inventoryService;
    private readonly OrderCalculator _calculator;

    // Inject the required dependencies.
    public OrderService(
        IInventoryService inventoryService,
        OrderCalculator calculator)
    {
        ArgumentNullException.ThrowIfNull(inventoryService);
        ArgumentNullException.ThrowIfNull(calculator);

        _inventoryService = inventoryService;
        _calculator = calculator;
    }

    public decimal Checkout(
        ShoppingCart cart,
        bool isVip = false,
        string? promoCode = null)
    {
        // Check if the cart is valid.
        ArgumentNullException.ThrowIfNull(cart);

        if (cart.IsEmpty)
        {
            throw new InvalidOperationException(
                "The shopping cart is empty.");
        }

        // Check stock availability for each product.
        foreach (var item in cart.Items)
        {
            int availableQuantity =
                _inventoryService.GetAvailableQuantity(
                    item.Product.Id);

            if (availableQuantity < item.Quantity)
            {
                throw new InvalidOperationException(
                    $"Insufficient stock for {item.Product.Id}.");
            }
        }

        // Calculate the final order price.
        return _calculator.CalculateTotal(
            cart.Subtotal, isVip, promoCode);
    }
}
