using Xunit;
using FruitSalesCalculator.Core.Pricing;
using FruitSalesCalculator.Model.Models;

namespace FruitSalesCalculator.Test
{
    public class OrderTests
    {
        [Fact]
        public void Constructor_CreatesEmptyOrder()
        {
            // Arrange & Act
            var order = new Order();

            // Assert
            Assert.Empty(order.Items);
            Assert.Equal(0, order.ItemCount);
        }

        [Fact]
        public void AddItem_AddsItemToOrder()
        {
            // Arrange
            var order = new Order();
            var fruit = new Fruit("Apple", 2.00m, new PerKilogramStrategy());
            var orderItem = new OrderItem(fruit, 2);

            // Act
            order.AddItem(orderItem);

            // Assert
            Assert.Single(order.Items);
            Assert.Equal(1, order.ItemCount);
            Assert.Equal(orderItem, order.Items[0]);
        }

        [Fact]
        public void AddItem_WithNullItem_ThrowsArgumentNullException()
        {
            // Arrange
            var order = new Order();

            // Act & Assert
            Assert.Throws<ArgumentNullException>(() => order.AddItem(null!));
        }

        [Fact]
        public void AddItem_MultipleItems_AddsAllItems()
        {
            // Arrange
            var order = new Order();
            var apple = new Fruit("Apple", 2.00m, new PerKilogramStrategy());
            var banana = new Fruit("Banana", 0.50m, new PerItemStrategy());
            var item1 = new OrderItem(apple, 2);
            var item2 = new OrderItem(banana, 5);

            // Act
            order.AddItem(item1);
            order.AddItem(item2);

            // Assert
            Assert.Equal(2, order.ItemCount);
            Assert.Equal(item1, order.Items[0]);
            Assert.Equal(item2, order.Items[1]);
        }

        [Fact]
        public void RemoveItem_RemovesItemFromOrder()
        {
            // Arrange
            var order = new Order();
            var fruit = new Fruit("Apple", 2.00m, new PerKilogramStrategy());
            var orderItem = new OrderItem(fruit, 2);
            order.AddItem(orderItem);

            // Act
            var result = order.RemoveItem(orderItem);

            // Assert
            Assert.True(result);
            Assert.Empty(order.Items);
        }

        [Fact]
        public void RemoveItem_WithNonExistentItem_ReturnsFalse()
        {
            // Arrange
            var order = new Order();
            var fruit = new Fruit("Apple", 2.00m, new PerKilogramStrategy());
            var orderItem = new OrderItem(fruit, 2);

            // Act
            var result = order.RemoveItem(orderItem);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void Clear_RemovesAllItems()
        {
            // Arrange
            var order = new Order();
            var apple = new Fruit("Apple", 2.00m, new PerKilogramStrategy());
            var banana = new Fruit("Banana", 0.50m, new PerItemStrategy());
            order.AddItem(new OrderItem(apple, 2));
            order.AddItem(new OrderItem(banana, 5));

            // Act
            order.Clear();

            // Assert
            Assert.Empty(order.Items);
            Assert.Equal(0, order.ItemCount);
        }

        [Fact]
        public void GetTotal_WithSingleItem_ReturnsCorrectTotal()
        {
            // Arrange
            var order = new Order();
            var fruit = new Fruit("Apple", 2.00m, new PerKilogramStrategy());
            order.AddItem(new OrderItem(fruit, 3));

            // Act
            var total = order.GetTotal();

            // Assert
            Assert.Equal(6.00m, total);
        }

        [Fact]
        public void GetTotal_WithMultipleItems_ReturnsCorrectTotal()
        {
            // Arrange
            var order = new Order();
            var apple = new Fruit("Apple", 2.00m, new PerKilogramStrategy());
            var banana = new Fruit("Banana", 0.50m, new PerItemStrategy());
            order.AddItem(new OrderItem(apple, 3));    // 3 * 2.00 = 6.00
            order.AddItem(new OrderItem(banana, 4));   // 4 * 0.50 = 2.00

            // Act
            var total = order.GetTotal();

            // Assert
            Assert.Equal(8.00m, total);
        }

        [Fact]
        public void GetTotal_WithEmptyOrder_ReturnsZero()
        {
            // Arrange
            var order = new Order();

            // Act
            var total = order.GetTotal();

            // Assert
            Assert.Equal(0, total);
        }

        [Fact]
        public void GetTotal_WithDiscountedItems_ReturnsCorrectTotal()
        {
            // Arrange
            var order = new Order();
            var cherry = new Fruit("Cherry", 5.00m, new DiscountedPerKilogramStrategy(2.0m, 0.10m));
            order.AddItem(new OrderItem(cherry, 3)); // 5.00 * 3 * 0.90 (10% discount) = 13.50

            // Act
            var total = order.GetTotal();

            // Assert
            Assert.Equal(13.50m, total);
        }

        [Fact]
        public void GetSummary_ReturnsFormattedSummary()
        {
            // Arrange
            var order = new Order();
            var fruit = new Fruit("Apple", 2.00m, new PerKilogramStrategy());
            order.AddItem(new OrderItem(fruit, 2));

            // Act
            var summary = order.GetSummary();

            // Assert
            Assert.Contains("ORDER SUMMARY", summary);
            Assert.Contains("Apple", summary);
            Assert.Contains("Total", summary);
        }

        [Fact]
        public void GetSummary_WithEmptyOrder_ReturnsEmptyMessage()
        {
            // Arrange
            var order = new Order();

            // Act
            var summary = order.GetSummary();

            // Assert
            Assert.Contains("empty", summary, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public void ComplexOrder_CalculatesCorrectTotal()
        {
            // Arrange
            var order = new Order();
            var apple = new Fruit("Apple", 2.00m, new PerKilogramStrategy());
            var banana = new Fruit("Banana", 0.30m, new PerItemStrategy());
            var cherry = new Fruit("Cherry", 5.00m, new DiscountedPerKilogramStrategy(2.0m, 0.10m));

            order.AddItem(new OrderItem(apple, 3));    // 3 * 2.00 = 6.00
            order.AddItem(new OrderItem(banana, 5));   // 5 * 0.30 = 1.50
            order.AddItem(new OrderItem(cherry, 3));   // 3 * 5.00 * 0.90 = 13.50

            // Act
            var total = order.GetTotal();

            // Assert
            Assert.Equal(21.00m, total);
        }
    }
}
