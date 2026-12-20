namespace OrderPricing.Core.Models;

public class CartItem
{
    public Product Product { get; }
    public int Quantity { get; }

    public CartItem(Product product, int quantity)
    {
        // Check if the product exists.
        ArgumentNullException.ThrowIfNull(product);

        // Check if the quantity is valid.
        if (quantity <= 0 || quantity > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity));
        }

        // Store the product and quantity.
        Product = product;
        Quantity = quantity;
    }

    // Calculate the total price of this cart item.
    public decimal TotalPrice => Product.Price * Quantity;
}
