using Xunit;
using FruitSalesCalculator.Core.Pricing;

namespace FruitSalesCalculator.Test
{
    public class DiscountedPerKilogramStrategyTests
    {
        [Fact]
        public void Constructor_WithValidParameters_CreatesValidStrategy()
        {
            // Arrange, Act & Assert
            var strategy = new DiscountedPerKilogramStrategy(2.0m, 0.10m);
            Assert.NotNull(strategy);
        }

        [Fact]
        public void Constructor_WithZeroThreshold_ThrowsArgumentException()
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() => new DiscountedPerKilogramStrategy(0, 0.10m));
        }

        [Fact]
        public void Constructor_WithNegativeThreshold_ThrowsArgumentException()
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() => new DiscountedPerKilogramStrategy(-1.0m, 0.10m));
        }

        [Fact]
        public void Constructor_WithNegativeDiscount_ThrowsArgumentException()
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() => new DiscountedPerKilogramStrategy(2.0m, -0.10m));
        }

        [Fact]
        public void Constructor_WithDiscountOver100Percent_ThrowsArgumentException()
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentException>(() => new DiscountedPerKilogramStrategy(2.0m, 1.10m));
        }

        [Fact]
        public void CalculatePrice_BelowThreshold_NoDiscount()
        {
            // Arrange
            var strategy = new DiscountedPerKilogramStrategy(2.0m, 0.10m);

            // Act
            var price = strategy.CalculatePrice(5.00m, 1.5m);

            // Assert - 5.00 * 1.5 = 7.50 (no discount)
            Assert.Equal(7.50m, price);
        }

        [Fact]
        public void CalculatePrice_AtThreshold_NoDiscount()
        {
            // Arrange
            var strategy = new DiscountedPerKilogramStrategy(2.0m, 0.10m);

            // Act
            var price = strategy.CalculatePrice(5.00m, 2.0m);

            // Assert - 5.00 * 2.0 = 10.00 (no discount at threshold)
            Assert.Equal(10.00m, price);
        }

        [Fact]
        public void CalculatePrice_AboveThreshold_AppliesDiscount()
        {
            // Arrange
            var strategy = new DiscountedPerKilogramStrategy(2.0m, 0.10m);

            // Act
            var price = strategy.CalculatePrice(5.00m, 3.0m);

            // Assert - 5.00 * 3.0 * 0.90 = 13.50 (10% discount applied)
            Assert.Equal(13.50m, price);
        }

        [Fact]
        public void CalculatePrice_WellAboveThreshold_AppliesDiscount()
        {
            // Arrange
            var strategy = new DiscountedPerKilogramStrategy(2.0m, 0.10m);

            // Act
            var price = strategy.CalculatePrice(5.00m, 5.0m);

            // Assert - 5.00 * 5.0 * 0.90 = 22.50 (10% discount applied)
            Assert.Equal(22.50m, price);
        }

        [Theory]
        [InlineData(2.0, 0.10, 1.0, 5.00, 5.00)]     // Below threshold, no discount
        [InlineData(2.0, 0.10, 2.0, 5.00, 10.00)]    // At threshold, no discount
        [InlineData(2.0, 0.10, 2.1, 5.00, 9.45)]     // Above threshold, 10% discount
        [InlineData(2.0, 0.10, 3.0, 5.00, 13.50)]    // Above threshold, 10% discount
        [InlineData(1.0, 0.15, 1.1, 4.50, 4.2075)]   // Different threshold and discount
        public void CalculatePrice_WithVariousInputs_ReturnsCorrectPrice(
            decimal threshold, decimal discountPercent, decimal quantity, 
            decimal basePrice, decimal expectedPrice)
        {
            // Arrange
            var strategy = new DiscountedPerKilogramStrategy(threshold, discountPercent);

            // Act
            var price = strategy.CalculatePrice(basePrice, quantity);

            // Assert
            Assert.Equal(expectedPrice, price, 2); // 2 decimal places precision
        }

        [Fact]
        public void GetDescription_ReturnsCorrectDescription()
        {
            // Arrange
            var strategy = new DiscountedPerKilogramStrategy(2.0m, 0.10m);

            // Act
            var description = strategy.GetDescription();

            // Assert
            Assert.Contains("Per Kilogram", description);
            Assert.Contains("10%", description);
            Assert.Contains("2", description);
        }

        [Fact]
        public void CalculatePrice_With20PercentDiscount_ReturnsCorrectPrice()
        {
            // Arrange
            var strategy = new DiscountedPerKilogramStrategy(2.0m, 0.20m);

            // Act
            var price = strategy.CalculatePrice(10.00m, 3.0m);

            // Assert - 10.00 * 3.0 * 0.80 = 24.00 (20% discount)
            Assert.Equal(24.00m, price);
        }

        [Fact]
        public void CalculatePrice_WithZeroDiscount_NoDiscountApplied()
        {
            // Arrange
            var strategy = new DiscountedPerKilogramStrategy(2.0m, 0.0m);

            // Act
            var price = strategy.CalculatePrice(5.00m, 3.0m);

            // Assert - 5.00 * 3.0 * 1.0 = 15.00 (no discount)
            Assert.Equal(15.00m, price);
        }

        [Fact]
        public void CalculatePrice_With100PercentDiscount_ReturnsZero()
        {
            // Arrange
            var strategy = new DiscountedPerKilogramStrategy(2.0m, 1.0m);

            // Act
            var price = strategy.CalculatePrice(5.00m, 3.0m);

            // Assert - 5.00 * 3.0 * 0.0 = 0.00 (100% discount)
            Assert.Equal(0.00m, price);
        }
    }
}
