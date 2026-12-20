namespace OrderPricing.Api.Models;

// Represent a requested product and quantity.
public record CheckoutItemRequest(
    string ProductId,
    int Quantity);

// Represent a checkout request.
public record CheckoutRequest(
    List<CheckoutItemRequest> Items,
    bool IsVip = false,
    string? PromoCode = null);
