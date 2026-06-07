using FruitSalesCalculator.Model.Pricing;

using FruitSalesCalculator.Model.Pricing;

namespace FruitSalesCalculator.Core.Pricing
{
    /// <summary>
    /// Pricing strategy for fruits with volume discount
    /// Example: Cherries at $5.00 per kg with 10% discount when purchasing more than 2kg
    /// </summary>
    public class DiscountedPerKilogramStrategy : IPricingStrategy
    {
        private readonly decimal _discountThreshold;
        private readonly decimal _discountPercentage;

        /// <summary>
        /// Initializes a new instance of the DiscountedPerKilogramStrategy
        /// </summary>
        /// <param name="discountThreshold">The quantity threshold to apply discount (e.g., 2kg)</param>
        /// <param name="discountPercentage">The discount percentage to apply (e.g., 0.10 for 10%)</param>
        public DiscountedPerKilogramStrategy(decimal discountThreshold, decimal discountPercentage)
        {
            if (discountThreshold <= 0)
                throw new ArgumentException("Discount threshold must be greater than zero", nameof(discountThreshold));
            if (discountPercentage < 0 || discountPercentage > 1)
                throw new ArgumentException("Discount percentage must be between 0 and 1", nameof(discountPercentage));

            _discountThreshold = discountThreshold;
            _discountPercentage = discountPercentage;
        }

        public decimal CalculatePrice(decimal basePrice, decimal quantity)
        {
            decimal baseTotal = basePrice * quantity;

            // Apply discount if quantity exceeds threshold
            if (quantity > _discountThreshold)
            {
                return baseTotal * (1 - _discountPercentage);
            }

            return baseTotal;
        }

        public string GetDescription()
        {
            return $"Per Kilogram with {_discountPercentage * 100:F0}% discount over {_discountThreshold}kg";
        }
    }
}
