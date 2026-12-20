namespace OrderPricing.Core.Services;

public class InventoryService : IInventoryService
{
    private readonly Dictionary<string, int> _stock = new();

    // Set the available quantity of a product.
    public void SetStock(string productId, int quantity)
    {
        if (string.IsNullOrWhiteSpace(productId))
        {
            throw new ArgumentException(
                "Product ID is required.", nameof(productId));
        }

        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        _stock[productId] = quantity;
    }

    // Return the available quantity or zero for an unknown product.
    public int GetAvailableQuantity(string productId)
    {
        return _stock.TryGetValue(productId, out int quantity)
            ? quantity
            : 0;
    }
}
