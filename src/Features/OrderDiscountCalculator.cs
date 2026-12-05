namespace Ecommerce.Features;

/// <summary>
/// Represents the summary of an order calculation including discount details and final payable amount.
/// </summary>
/// <param name="CartTotal">The original cart total before discounts.</param>
/// <param name="AppliedDiscountPercentage">The percentage discount applied to the order.</param>
/// <param name="DiscountAmount">The total currency amount deducted from the cart total.</param>
/// <param name="FinalPayableAmount">The payable amount after deducting the discount.</param>
public record OrderCalculationSummary(
    decimal CartTotal,
    decimal AppliedDiscountPercentage,
    decimal DiscountAmount,
    decimal FinalPayableAmount
);

/// <summary>
/// Defines the contract for order discount calculation engines.
/// </summary>
public interface IOrderDiscountCalculator
{
    /// <summary>
    /// Calculates the discount and payable amount for a given cart total.
    /// </summary>
    /// <param name="cartTotal">The total value of the items in the cart.</param>
    /// <returns>An <see cref="OrderCalculationSummary"/> detailing the calculation.</returns>
    OrderCalculationSummary CalculateDiscount(decimal cartTotal);
}

/// <summary>
/// Calculation engine that applies loyalty discounts on customer orders.
/// </summary>
public class OrderDiscountCalculator : IOrderDiscountCalculator
{
    public const decimal LoyaltyDiscountThreshold = 100m;
    public const decimal LoyaltyDiscountPercentage = 10m;

    /// <summary>
    /// Calculates the discount and final payable amount. Orders exceeding 100 automatically
    /// receive a 10% loyalty discount.
    /// </summary>
    /// <param name="cartTotal">The initial cart total amount.</param>
    /// <returns>A summary containing the original total, applied discount percentage, discount amount, and final payable amount.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="cartTotal"/> is negative.</exception>
    public OrderCalculationSummary CalculateDiscount(decimal cartTotal)
    {
        if (cartTotal < 0m)
        {
            throw new ArgumentOutOfRangeException(nameof(cartTotal), "Cart total cannot be negative.");
        }

        decimal discountPercentage = 0m;

        if (cartTotal > LoyaltyDiscountThreshold)
        {
            discountPercentage = LoyaltyDiscountPercentage;
        }

        decimal discountAmount = Math.Round(cartTotal * (discountPercentage / 100m), 2, MidpointRounding.AwayFromZero);
        decimal finalPayableAmount = cartTotal - discountAmount;

        return new OrderCalculationSummary(
            CartTotal: cartTotal,
            AppliedDiscountPercentage: discountPercentage,
            DiscountAmount: discountAmount,
            FinalPayableAmount: finalPayableAmount
        );
    }
}
