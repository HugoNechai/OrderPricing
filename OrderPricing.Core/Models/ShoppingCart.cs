namespace OrderPricing.Core.Models;

public class ShoppingCart
{
    private readonly List<CartItem> _items = new();

    // Allow access to items without changing the list directly.
    public IReadOnlyList<CartItem> Items => _items.AsReadOnly();

    public void AddItem(Product product, int quantity)
    {
        // Check the product and quantity.
        var newItem = new CartItem(product, quantity);

        // Check if the product is already in the cart.
        int index = _items.FindIndex(
            item => item.Product.Id == product.Id);

        if (index >= 0)
        {
            var existingItem = _items[index];

            // Update the quantity of an existing product.
            _items[index] = new CartItem(
                existingItem.Product,
                existingItem.Quantity + quantity);
        }
        else
        {
            // Add a new product to the cart.
            _items.Add(newItem);
        }
    }

    // Remove a product from the cart.
    public bool RemoveItem(string productId)
    {
        return _items.RemoveAll(
            item => item.Product.Id == productId) > 0;
    }

    // Calculate the total price before discounts.
    public decimal Subtotal => _items.Sum(item => item.TotalPrice);

    // Check if the cart is empty.
    public bool IsEmpty => _items.Count == 0;
}
