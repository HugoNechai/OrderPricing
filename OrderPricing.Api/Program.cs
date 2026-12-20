using OrderPricing.Api.Models;
using OrderPricing.Core;
using OrderPricing.Core.Models;
using OrderPricing.Core.Services;

var builder = WebApplication.CreateBuilder(args);

// Register application services.
builder.Services.AddSingleton<IPromoCodeService, PromoCodeService>();
builder.Services.AddScoped<OrderCalculator>();

// Register the inventory service with sample stock.
builder.Services.AddSingleton<IInventoryService>(_ =>
{
    var inventory = new InventoryService();

    inventory.SetStock("P001", 10);
    inventory.SetStock("P002", 5);
    inventory.SetStock("P003", 0);

    return inventory;
});

builder.Services.AddScoped<OrderService>();

// Register Swagger documentation.
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Create a sample product catalog.
var products = new Dictionary<string, Product>
{
    { "P001", new Product("P001", "Keyboard", 299m) },
    { "P002", new Product("P002", "Mouse", 199m) },
    { "P003", new Product("P003", "Monitor", 1499m) }
};

// Enable Swagger in the development environment.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Calculate the final order price.
app.MapPost("/api/orders/calculate",
    (CalculateOrderRequest request, OrderCalculator calculator) =>
{
    try
    {
        decimal total = calculator.CalculateTotal(
            request.Subtotal,
            request.IsVip,
            request.PromoCode);

        return Results.Ok(new { total });
    }
    catch (ArgumentOutOfRangeException)
    {
        return Results.BadRequest(new
        {
            error = "Subtotal must be greater than zero."
        });
    }
});

// Validate the cart and calculate the checkout total.
app.MapPost("/api/orders/checkout",
    (CheckoutRequest request, OrderService orderService) =>
{
    try
    {
        if (request.Items == null || request.Items.Count == 0)
        {
            return Results.BadRequest(new
            {
                error = "The cart cannot be empty."
            });
        }

        var cart = new ShoppingCart();
        var productIds = new HashSet<string>();

        // Validate products and build the shopping cart.
        foreach (var item in request.Items)
        {
            if (item == null ||
                string.IsNullOrWhiteSpace(item.ProductId))
            {
                return Results.BadRequest(new
                {
                    error = "Product ID is required."
                });
            }

            if (!products.TryGetValue(item.ProductId, out var product))
            {
                return Results.NotFound(new
                {
                    error = $"Product {item.ProductId} was not found."
                });
            }

            if (!productIds.Add(item.ProductId))
            {
                return Results.BadRequest(new
                {
                    error = "Duplicate product IDs are not allowed."
                });
            }

            cart.AddItem(product, item.Quantity);
        }

        // Check stock and calculate the final price.
        decimal total = orderService.Checkout(
            cart,
            request.IsVip,
            request.PromoCode);

        return Results.Ok(new { total });
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new
        {
            error = exception.Message
        });
    }
    catch (InvalidOperationException exception)
    {
        return Results.Conflict(new
        {
            error = exception.Message
        });
    }
});

app.Run();

// Make the application accessible to integration tests.
public partial class Program { }