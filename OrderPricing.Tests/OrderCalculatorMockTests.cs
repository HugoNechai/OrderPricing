using Moq;
using OrderPricing.Core;
using OrderPricing.Core.Services;
using Xunit;

namespace OrderPricing.Tests;

public class OrderCalculatorMockTests
{
    // Check that the calculator uses the injected discount.
    [Fact]
    public void CalculateTotal_UsesInjectedPromoDiscount()
    {
        var promoMock = new Mock<IPromoCodeService>();

        promoMock.Setup(service => service.GetDiscount("TEST25"))
            .Returns(0.25m);

        var calculator = new OrderCalculator(promoMock.Object);

        decimal total = calculator.CalculateTotal(
            400m, false, "TEST25");

        Assert.Equal(349m, total);

        promoMock.Verify(
            service => service.GetDiscount("TEST25"),
            Times.Once());
    }

    // Check the combination of all discounts.
    [Fact]
    public void CalculateTotal_CombinesAllDiscounts()
    {
        var promoMock = new Mock<IPromoCodeService>();

        promoMock.Setup(service => service.GetDiscount("TEST15"))
            .Returns(0.15m);

        var calculator = new OrderCalculator(promoMock.Object);

        decimal total = calculator.CalculateTotal(
            1000m, true, "TEST15");

        Assert.Equal(600m, total);
    }

    // Invalid orders should not call the promo service.
    [Fact]
    public void InvalidSubtotal_DoesNotCallPromoService()
    {
        var promoMock = new Mock<IPromoCodeService>();
        var calculator = new OrderCalculator(promoMock.Object);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => calculator.CalculateTotal(0m, false, "TEST25"));

        promoMock.Verify(
            service => service.GetDiscount(It.IsAny<string?>()),
            Times.Never());
    }

    // Check behavior when the promo service fails.
    [Fact]
    public void PromoServiceFailure_PropagatesException()
    {
        var promoMock = new Mock<IPromoCodeService>();

        promoMock.Setup(service => service.GetDiscount("SAVE10"))
            .Throws(new InvalidOperationException());

        var calculator = new OrderCalculator(promoMock.Object);

        Assert.Throws<InvalidOperationException>(
            () => calculator.CalculateTotal(400m, false, "SAVE10"));
    }

    // Reject a missing dependency.
    [Fact]
    public void NullPromoService_ThrowsException()
    {
        Assert.Throws<ArgumentNullException>(
            () => new OrderCalculator(null!));
    }
}
