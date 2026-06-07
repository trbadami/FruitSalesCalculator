using FruitSalesCalculator.Core.Pricing;
using FruitSalesCalculator.Model.Models;

namespace FruitSalesCalculator.App.Factories
{
    /// <summary>
    /// Factory for creating pre-configured Fruit instances with consistent pricing strategies
    /// Implements the Factory design pattern for centralized object creation
    /// </summary>
    public static class FruitFactory
    {
        /// <summary>
        /// Creates an Apple fruit with per-kilogram pricing
        /// </summary>
        public static Fruit CreateApple()
        {
            return new Fruit("Apple", 2.00m, new PerKilogramStrategy());
        }

        /// <summary>
        /// Creates a Banana fruit with per-item pricing
        /// </summary>
        public static Fruit CreateBanana()
        {
            return new Fruit("Banana", 0.30m, new PerItemStrategy());
        }

        /// <summary>
        /// Creates a Cherry fruit with per-kilogram pricing and 10% discount for orders over 2kg
        /// </summary>
        public static Fruit CreateCherry()
        {
            return new Fruit("Cherry", 5.00m, new DiscountedPerKilogramStrategy(2.0m, 0.10m));
        }

        /// <summary>
        /// Creates an Orange fruit with per-kilogram pricing
        /// </summary>
        public static Fruit CreateOrange()
        {
            return new Fruit("Orange", 1.50m, new PerKilogramStrategy());
        }

        /// <summary>
        /// Creates a Mango fruit with per-item pricing
        /// </summary>
        public static Fruit CreateMango()
        {
            return new Fruit("Mango", 1.00m, new PerItemStrategy());
        }

        /// <summary>
        /// Creates a Strawberry fruit with per-kilogram pricing and 15% discount for orders over 1kg
        /// </summary>
        public static Fruit CreateStrawberry()
        {
            return new Fruit("Strawberry", 4.50m, new DiscountedPerKilogramStrategy(1.0m, 0.15m));
        }
    }
}
