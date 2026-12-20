namespace OrderPricing.Core.Services;

public interface IInventoryService
{
    // Get the available quantity of a product.
    int GetAvailableQuantity(string productId);
}
