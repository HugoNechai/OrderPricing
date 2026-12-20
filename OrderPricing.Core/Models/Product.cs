namespace OrderPricing.Core.Models;

public class Product
{
    public string Id { get; }
    public string Name { get; }
    public decimal Price { get; }

    public Product(string id, string name, decimal price)
    {
        // Check the product information.
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException(
                "Product ID is required.", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Product name is required.", nameof(name));
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price));
        }

        // Store the product information.
        Id = id;
        Name = name;
        Price = price;
    }
}
