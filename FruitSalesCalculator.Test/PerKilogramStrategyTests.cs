using Xunit;
using FruitSalesCalculator.Core.Pricing;

namespace FruitSalesCalculator.Test
{
    public class PerKilogramStrategyTests
    {
        [Fact]
        public void CalculatePrice_WithBasePrice_ReturnsCorrectCalculation()
        {
            // Arrange
            var strategy = new PerKilogramStrategy();

            // Act
            var price = strategy.CalculatePrice(2.00m, 3.0m);

            // Assert
            Assert.Equal(6.00m, price);
        }

        [Fact]
        public void CalculatePrice_WithDecimalQuantity_ReturnsCorrectCalculation()
        {
            // Arrange
            var strategy = new PerKilogramStrategy();

            // Act
            var price = strategy.CalculatePrice(2.50m, 2.5m);

            // Assert
            Assert.Equal(6.25m, price);
        }

        [Fact]
        public void CalculatePrice_WithSmallQuantity_ReturnsCorrectCalculation()
        {
            // Arrange
            var strategy = new PerKilogramStrategy();

            // Act
            var price = strategy.CalculatePrice(5.00m, 0.5m);

            // Assert
            Assert.Equal(2.50m, price);
        }

        [Fact]
        public void CalculatePrice_WithLargeQuantity_ReturnsCorrectCalculation()
        {
            // Arrange
            var strategy = new PerKilogramStrategy();

            // Act
            var price = strategy.CalculatePrice(1.50m, 100.0m);

            // Assert
            Assert.Equal(150.00m, price);
        }

        [Theory]
        [InlineData(1.0, 2.0, 2.0)]
        [InlineData(2.0, 3.0, 6.0)]
        [InlineData(0.5, 4.0, 2.0)]
        [InlineData(3.50, 2.0, 7.0)]
        public void CalculatePrice_WithVariousInputs_ReturnsCorrectCalculation(
            decimal basePrice, decimal quantity, decimal expectedPrice)
        {
            // Arrange
            var strategy = new PerKilogramStrategy();

            // Act
            var price = strategy.CalculatePrice(basePrice, quantity);

            // Assert
            Assert.Equal(expectedPrice, price);
        }

        [Fact]
        public void GetDescription_ReturnsCorrectDescription()
        {
            // Arrange
            var strategy = new PerKilogramStrategy();

            // Act
            var description = strategy.GetDescription();

            // Assert
            Assert.Equal("Per Kilogram", description);
        }

        [Fact]
        public void CalculatePrice_IsLinear()
        {
            // Arrange
            var strategy = new PerKilogramStrategy();
            var basePrice = 2.50m;

            // Act
            var price1 = strategy.CalculatePrice(basePrice, 1.0m);
            var price2 = strategy.CalculatePrice(basePrice, 2.0m);
            var price3 = strategy.CalculatePrice(basePrice, 3.0m);

            // Assert - verify linear relationship
            Assert.Equal(price1 * 2, price2);
            Assert.Equal(price1 * 3, price3);
        }
    }
}
