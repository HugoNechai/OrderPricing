using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace OrderPricing.Tests.Integration;

public class OrderApiTests :
    IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public OrderApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    // Check price calculation through the API.
    [Theory]
    [InlineData(100, false, null, 149)]
    [InlineData(1000, true, "SAVE10", 650)]
    [InlineData(750, false, null, 675)]
    [InlineData(500, false, null, 499)]
    public async Task CalculateOrder_ReturnsCorrectTotal(
        decimal subtotal, bool isVip,
        string? promoCode, decimal expected)
    {
        var response = await _client.PostAsJsonAsync(
            "/api/orders/calculate",
            new { subtotal, isVip, promoCode });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(expected,
            result.GetProperty("total").GetDecimal());
    }

    // Check invalid order amounts.
    [Theory]
    [InlineData(0)]
    [InlineData(-100)]
    public async Task CalculateOrder_InvalidSubtotal_ReturnsBadRequest(
        decimal subtotal)
    {
        var response = await _client.PostAsJsonAsync(
            "/api/orders/calculate",
            new { subtotal, isVip = false });

        Assert.Equal(HttpStatusCode.BadRequest,
            response.StatusCode);
    }

    // Check successful checkout.
    [Fact]
    public async Task Checkout_ValidCart_ReturnsCorrectTotal()
    {
        var response = await _client.PostAsJsonAsync(
            "/api/orders/checkout",
            new
            {
                items = new[]
                {
                    new { productId = "P001", quantity = 2 },
                    new { productId = "P002", quantity = 1 }
                }
            });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<JsonElement>();

        Assert.Equal(717.30m,
            result.GetProperty("total").GetDecimal());
    }

    // Check invalid checkout requests.
    [Theory]
    [InlineData("P001", 11, 409)]
    [InlineData("P999", 1, 404)]
    [InlineData("P001", 0, 400)]
    public async Task Checkout_InvalidRequest_ReturnsExpectedStatus(
        string productId, int quantity, int expectedStatus)
    {
        var response = await _client.PostAsJsonAsync(
            "/api/orders/checkout",
            new
            {
                items = new[]
                {
                    new { productId, quantity }
                }
            });

        Assert.Equal(expectedStatus, (int)response.StatusCode);
    }
}