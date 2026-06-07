namespace FruitSalesCalculator.Model.Pricing
{
    /// <summary>
    /// Interface for implementing different pricing strategies.
    /// Allows flexibility in how prices are calculated for different fruits.
    /// </summary>
    public interface IPricingStrategy
    {
        /// <summary>
        /// Calculates the price based on the base price and quantity.
        /// </summary>
        /// <param name="basePrice">The base price of the fruit</param>
        /// <param name="quantity">The quantity of the fruit</param>
        /// <returns>The calculated total price</returns>
        decimal CalculatePrice(decimal basePrice, decimal quantity);

        /// <summary>
        /// Gets a human-readable description of the pricing strategy.
        /// </summary>
        /// <returns>A description of how this strategy calculates prices</returns>
        string GetDescription();
    }
}
