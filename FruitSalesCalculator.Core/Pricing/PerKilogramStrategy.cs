using FruitSalesCalculator.Model.Pricing;

using FruitSalesCalculator.Model.Pricing;

namespace FruitSalesCalculator.Core.Pricing
{
    /// <summary>
    /// Pricing strategy for fruits sold by weight (per kilogram)
    /// Example: Apples at $2.00 per kg
    /// </summary>
    public class PerKilogramStrategy : IPricingStrategy
    {
        public decimal CalculatePrice(decimal basePrice, decimal quantity)
        {
            return basePrice * quantity;
        }

        public string GetDescription()
        {
            return "Per Kilogram";
        }
    }
}
