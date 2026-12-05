using System;
using Ecommerce.Features;
using Xunit;

namespace Ecommerce.Features.Tests;

public class OrderDiscountCalculatorTests
{
    private readonly OrderDiscountCalculator _sut = new();

    #region Negative Scenarios

    [Theory]
    [InlineData(-0.01)]
    [InlineData(-1.00)]
    [InlineData(-100.00)]
    public void CalculateDiscount_NegativeCartTotal_ThrowsArgumentOutOfRangeException(decimal cartTotal)
    {
        // Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => _sut.CalculateDiscount(cartTotal));
        Assert.Equal("cartTotal", exception.ParamName);
        Assert.Contains("Cart total cannot be negative.", exception.Message);
    }

    #endregion

    #region Boundary & Zero Scenarios

    [Fact]
    public void CalculateDiscount_ZeroCartTotal_ReturnsNoDiscount()
    {
        // Arrange
        const decimal cartTotal = 0m;

        // Act
        var result = _sut.CalculateDiscount(cartTotal);

        // Assert
        Assert.Equal(cartTotal, result.CartTotal);
        Assert.Equal(0m, result.AppliedDiscountPercentage);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal(0m, result.FinalPayableAmount);
    }

    [Theory]
    [InlineData(0.01)]
    [InlineData(50.00)]
    [InlineData(99.99)]
    public void CalculateDiscount_BelowThreshold_ReturnsNoDiscount(decimal cartTotal)
    {
        // Act
        var result = _sut.CalculateDiscount(cartTotal);

        // Assert
        Assert.Equal(cartTotal, result.CartTotal);
        Assert.Equal(0m, result.AppliedDiscountPercentage);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal(cartTotal, result.FinalPayableAmount);
    }

    [Fact]
    public void CalculateDiscount_ExactlyAtThresholdOf100_DoesNotApplyDiscount()
    {
        // Arrange
        const decimal cartTotal = OrderDiscountCalculator.LoyaltyDiscountThreshold; // 100m

        // Act
        var result = _sut.CalculateDiscount(cartTotal);

        // Assert
        Assert.Equal(100m, result.CartTotal);
        Assert.Equal(0m, result.AppliedDiscountPercentage);
        Assert.Equal(0m, result.DiscountAmount);
        Assert.Equal(100m, result.FinalPayableAmount);
    }

    [Fact]
    public void CalculateDiscount_ImmediatelyAboveThresholdOf100_AppliesLoyaltyDiscount()
    {
        // Arrange
        const decimal cartTotal = 100.01m;

        // Act
        var result = _sut.CalculateDiscount(cartTotal);

        // Assert: 100.01 * 0.10 = 10.001 => rounds to 10.00
        Assert.Equal(100.01m, result.CartTotal);
        Assert.Equal(OrderDiscountCalculator.LoyaltyDiscountPercentage, result.AppliedDiscountPercentage);
        Assert.Equal(10.00m, result.DiscountAmount);
        Assert.Equal(90.01m, result.FinalPayableAmount);
    }

    #endregion

    #region Positive Scenarios & Calculations

    [Theory]
    [InlineData(150.00, 15.00, 135.00)]
    [InlineData(200.00, 20.00, 180.00)]
    [InlineData(500.50, 50.05, 450.45)]
    [InlineData(1000.00, 100.00, 900.00)]
    public void CalculateDiscount_AboveThreshold_AppliesTenPercentDiscount(
        decimal cartTotal,
        decimal expectedDiscount,
        decimal expectedPayable)
    {
        // Act
        var result = _sut.CalculateDiscount(cartTotal);

        // Assert
        Assert.Equal(cartTotal, result.CartTotal);
        Assert.Equal(10m, result.AppliedDiscountPercentage);
        Assert.Equal(expectedDiscount, result.DiscountAmount);
        Assert.Equal(expectedPayable, result.FinalPayableAmount);
    }

    [Theory]
    [InlineData(100.05, 10.01, 90.04)] // 100.05 * 0.10 = 10.005 -> MidpointRounding.AwayFromZero rounds to 10.01
    [InlineData(105.55, 10.56, 94.99)] // 105.55 * 0.10 = 10.555 -> rounds to 10.56
    [InlineData(100.04, 10.00, 90.04)] // 100.04 * 0.10 = 10.004 -> rounds to 10.00
    [InlineData(100.15, 10.02, 90.13)] // 100.15 * 0.10 = 10.015 -> rounds to 10.02
    public void CalculateDiscount_MidpointRounding_RoundsAwayFromZeroCorrectly(
        decimal cartTotal,
        decimal expectedDiscount,
        decimal expectedPayable)
    {
        // Act
        var result = _sut.CalculateDiscount(cartTotal);

        // Assert
        Assert.Equal(expectedDiscount, result.DiscountAmount);
        Assert.Equal(expectedPayable, result.FinalPayableAmount);
    }

    #endregion

    #region Contract Verification

    [Fact]
    public void OrderDiscountCalculator_Implements_IOrderDiscountCalculator()
    {
        // Assert
        Assert.IsAssignableFrom<IOrderDiscountCalculator>(_sut);
    }

    #endregion
}
