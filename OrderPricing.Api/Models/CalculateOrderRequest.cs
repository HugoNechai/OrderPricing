namespace OrderPricing.Api.Models;

// Represent the data received from an HTTP request.
public record CalculateOrderRequest(
    decimal Subtotal,
    bool IsVip = false,
    string? PromoCode = null);
