using Xunit;
using FruitSalesCalculator.Core.Pricing;
using FruitSalesCalculator.Model.Models;

namespace FruitSalesCalculator.Test
{
    public class FruitTests
    {
        [Fact]
        public void Constructor_WithValidParameters_CreatesValidFruit()
        {
            // Arrange
            var strategy = new PerKilogramStrategy();

            // Act
            var fruit = new Fruit("Apple", 2.50m, strategy);

            // Assert
            Assert.Equal("Apple", fruit.Name);
            Assert.Equal(2.50m, fruit.BasePrice);
            Assert.NotNull(fruit.PricingStrategy);
            Assert.Same(strategy, fruit.PricingStrategy);
        }

        [Fact]
        public void Constructor_WithNullStrategy_ThrowsArgumentNullException()
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentNullException>(() => new Fruit("Apple", 2.50m, null!));
        }

        [Fact]
        public void CalculatePrice_WithPerKilogramStrategy_ReturnsCorrectPrice()
        {
            // Arrange
            var strategy = new PerKilogramStrategy();
            var fruit = new Fruit("Apple", 2.00m, strategy);

            // Act
            var price = fruit.CalculatePrice(3.5m);

            // Assert
            Assert.Equal(7.00m, price);
        }

        [Fact]
        public void CalculatePrice_WithPerItemStrategy_ReturnsCorrectPrice()
        {
            // Arrange
            var strategy = new PerItemStrategy();
            var fruit = new Fruit("Banana", 0.50m, strategy);

            // Act
            var price = fruit.CalculatePrice(6);

            // Assert
            Assert.Equal(3.00m, price);
        }

        [Fact]
        public void ToString_ReturnsFormattedString()
        {
            // Arrange
            var strategy = new PerKilogramStrategy();
            var fruit = new Fruit("Apple", 2.00m, strategy);

            // Act
            var result = fruit.ToString();

            // Assert
            Assert.Contains("Apple", result);
            Assert.Contains("Per Kilogram", result);
        }

        [Theory]
        [InlineData(0.5)]
        [InlineData(1.0)]
        [InlineData(5.5)]
        [InlineData(10.0)]
        public void CalculatePrice_WithDifferentQuantities_CalculatesCorrectly(decimal quantity)
        {
            // Arrange
            var strategy = new PerKilogramStrategy();
            var fruit = new Fruit("Orange", 1.50m, strategy);

            // Act
            var price = fruit.CalculatePrice(quantity);

            // Assert
            Assert.Equal(1.50m * quantity, price);
        }
    }
}
