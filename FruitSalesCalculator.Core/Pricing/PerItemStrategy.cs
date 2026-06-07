using FruitSalesCalculator.Model.Pricing;

using FruitSalesCalculator.Model.Pricing;

namespace FruitSalesCalculator.Core.Pricing
{
    /// <summary>
    /// Pricing strategy for fruits sold by individual items
    /// Example: Bananas at $0.30 per item
    /// </summary>
    public class PerItemStrategy : IPricingStrategy
    {
        public decimal CalculatePrice(decimal basePrice, decimal quantity)
        {
            return basePrice * quantity;
        }

        public string GetDescription()
        {
            return "Per Item";
        }
    }
}
