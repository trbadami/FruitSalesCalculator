using Xunit;
using FruitSalesCalculator.Core.Pricing;
using FruitSalesCalculator.Model.Models;

namespace FruitSalesCalculator.Test
{
    public class OrderItemTests
    {
        [Fact]
        public void Constructor_WithValidParameters_CreatesValidOrderItem()
        {
            // Arrange
            var fruit = new Fruit("Apple", 2.00m, new PerKilogramStrategy());

            // Act
            var orderItem = new OrderItem(fruit, 3.5m);

            // Assert
            Assert.Equal(fruit, orderItem.Fruit);
            Assert.Equal(3.5m, orderItem.Quantity);
        }

        [Fact]
        public void Constructor_WithNullFruit_ThrowsArgumentNullException()
        {
            // Arrange, Act & Assert
            Assert.Throws<ArgumentNullException>(() => new OrderItem(null!, 1.0m));
        }

        [Fact]
        public void Constructor_WithZeroQuantity_ThrowsArgumentException()
        {
            // Arrange
            var fruit = new Fruit("Apple", 2.00m, new PerKilogramStrategy());

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new OrderItem(fruit, 0));
        }

        [Fact]
        public void Constructor_WithNegativeQuantity_ThrowsArgumentException()
        {
            // Arrange
            var fruit = new Fruit("Apple", 2.00m, new PerKilogramStrategy());

            // Act & Assert
            Assert.Throws<ArgumentException>(() => new OrderItem(fruit, -1.5m));
        }

        [Fact]
        public void GetTotal_CalculatesCorrectPrice()
        {
            // Arrange
            var fruit = new Fruit("Apple", 2.00m, new PerKilogramStrategy());
            var orderItem = new OrderItem(fruit, 5);

            // Act
            var total = orderItem.GetTotal();

            // Assert
            Assert.Equal(10.00m, total);
        }

        [Fact]
        public void GetTotal_WithPerItemStrategy_CalculatesCorrectPrice()
        {
            // Arrange
            var fruit = new Fruit("Banana", 0.50m, new PerItemStrategy());
            var orderItem = new OrderItem(fruit, 6);

            // Act
            var total = orderItem.GetTotal();

            // Assert
            Assert.Equal(3.00m, total);
        }

        [Fact]
        public void ToString_ReturnsFormattedString()
        {
            // Arrange
            var fruit = new Fruit("Apple", 2.00m, new PerKilogramStrategy());
            var orderItem = new OrderItem(fruit, 3);

            // Act
            var result = orderItem.ToString();

            // Assert
            Assert.Contains("Apple", result);
            Assert.Contains("3", result);
            Assert.Contains("6.00", result); // 2.00 * 3 = 6.00
        }

        [Theory]
        [InlineData(1.0)]
        [InlineData(2.5)]
        [InlineData(5.0)]
        public void GetTotal_WithVariousQuantities_CalculatesCorrectly(decimal quantity)
        {
            // Arrange
            var fruit = new Fruit("Orange", 1.50m, new PerKilogramStrategy());
            var orderItem = new OrderItem(fruit, quantity);

            // Act
            var total = orderItem.GetTotal();

            // Assert
            Assert.Equal(1.50m * quantity, total);
        }
    }
}
