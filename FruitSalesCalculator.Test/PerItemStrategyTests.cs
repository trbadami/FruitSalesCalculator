using Xunit;
using FruitSalesCalculator.Core.Pricing;

namespace FruitSalesCalculator.Test
{
    public class PerItemStrategyTests
    {
        [Fact]
        public void CalculatePrice_WithBasePrice_ReturnsCorrectCalculation()
        {
            // Arrange
            var strategy = new PerItemStrategy();

            // Act
            var price = strategy.CalculatePrice(0.50m, 5.0m);

            // Assert
            Assert.Equal(2.50m, price);
        }

        [Fact]
        public void CalculatePrice_WithSingleItem_ReturnsBasePrice()
        {
            // Arrange
            var strategy = new PerItemStrategy();

            // Act
            var price = strategy.CalculatePrice(1.00m, 1.0m);

            // Assert
            Assert.Equal(1.00m, price);
        }

        [Fact]
        public void CalculatePrice_WithMultipleItems_ReturnsCorrectCalculation()
        {
            // Arrange
            var strategy = new PerItemStrategy();

            // Act
            var price = strategy.CalculatePrice(0.30m, 10.0m);

            // Assert
            Assert.Equal(3.00m, price);
        }

        [Fact]
        public void CalculatePrice_WithDecimalQuantity_ReturnsCorrectCalculation()
        {
            // Arrange
            var strategy = new PerItemStrategy();

            // Act
            var price = strategy.CalculatePrice(1.50m, 2.5m);

            // Assert
            Assert.Equal(3.75m, price);
        }

        [Theory]
        [InlineData(0.30, 1.0, 0.30)]
        [InlineData(0.50, 5.0, 2.50)]
        [InlineData(1.00, 3.0, 3.00)]
        [InlineData(2.50, 4.0, 10.00)]
        public void CalculatePrice_WithVariousInputs_ReturnsCorrectCalculation(
            decimal basePrice, decimal quantity, decimal expectedPrice)
        {
            // Arrange
            var strategy = new PerItemStrategy();

            // Act
            var price = strategy.CalculatePrice(basePrice, quantity);

            // Assert
            Assert.Equal(expectedPrice, price);
        }

        [Fact]
        public void GetDescription_ReturnsCorrectDescription()
        {
            // Arrange
            var strategy = new PerItemStrategy();

            // Act
            var description = strategy.GetDescription();

            // Assert
            Assert.Equal("Per Item", description);
        }

        [Fact]
        public void CalculatePrice_IsLinear()
        {
            // Arrange
            var strategy = new PerItemStrategy();
            var basePrice = 0.50m;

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
