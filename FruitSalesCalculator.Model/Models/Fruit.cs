using FruitSalesCalculator.Model.Pricing;

namespace FruitSalesCalculator.Model.Models
{
    /// <summary>
    /// Represents a fruit with its properties and pricing strategy
    /// </summary>
    public class Fruit
    {
        /// <summary>
        /// Gets the name of the fruit (e.g., "Apple", "Banana")
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Gets the base price per unit (either per kg or per item)
        /// </summary>
        public decimal BasePrice { get; set; }

        /// <summary>
        /// Gets the pricing strategy for this fruit
        /// </summary>
        public IPricingStrategy PricingStrategy { get; set; }

        /// <summary>
        /// Initializes a new instance of the Fruit class
        /// </summary>
        public Fruit(string name, decimal basePrice, IPricingStrategy pricingStrategy)
        {
            if (pricingStrategy == null)
                throw new ArgumentNullException(nameof(pricingStrategy), "Pricing strategy cannot be null");
            
            Name = name;
            BasePrice = basePrice;
            PricingStrategy = pricingStrategy;
        }

        /// <summary>
        /// Calculates the price for a given quantity/weight of this fruit
        /// </summary>
        public decimal CalculatePrice(decimal quantity)
        {
            return PricingStrategy.CalculatePrice(BasePrice, quantity);
        }

        /// <summary>
        /// Gets a description of the fruit including its pricing strategy
        /// </summary>
        public override string ToString()
        {
            return $"{Name} - {PricingStrategy.GetDescription()}";
        }
    }
}
