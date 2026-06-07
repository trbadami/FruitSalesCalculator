using Xunit;
using FruitSalesCalculator.App.Factories;
using FruitSalesCalculator.Model.Models;

namespace FruitSalesCalculator.Test
{
    public class FruitFactoryTests
    {
        [Fact]
        public void CreateApple_ReturnsAppleWithCorrectProperties()
        {
            // Arrange & Act
            var apple = FruitFactory.CreateApple();

            // Assert
            Assert.NotNull(apple);
            Assert.Equal("Apple", apple.Name);
            Assert.Equal(2.00m, apple.BasePrice);
            Assert.NotNull(apple.PricingStrategy);
        }

        [Fact]
        public void CreateBanana_ReturnsBananaWithCorrectProperties()
        {
            // Arrange & Act
            var banana = FruitFactory.CreateBanana();

            // Assert
            Assert.NotNull(banana);
            Assert.Equal("Banana", banana.Name);
            Assert.Equal(0.30m, banana.BasePrice);
            Assert.NotNull(banana.PricingStrategy);
        }

        [Fact]
        public void CreateCherry_ReturnsCherryWithCorrectProperties()
        {
            // Arrange & Act
            var cherry = FruitFactory.CreateCherry();

            // Assert
            Assert.NotNull(cherry);
            Assert.Equal("Cherry", cherry.Name);
            Assert.Equal(5.00m, cherry.BasePrice);
            Assert.NotNull(cherry.PricingStrategy);
        }

        [Fact]
        public void CreateOrange_ReturnsOrangeWithCorrectProperties()
        {
            // Arrange & Act
            var orange = FruitFactory.CreateOrange();

            // Assert
            Assert.NotNull(orange);
            Assert.Equal("Orange", orange.Name);
            Assert.Equal(1.50m, orange.BasePrice);
            Assert.NotNull(orange.PricingStrategy);
        }

        [Fact]
        public void CreateMango_ReturnsMangoWithCorrectProperties()
        {
            // Arrange & Act
            var mango = FruitFactory.CreateMango();

            // Assert
            Assert.NotNull(mango);
            Assert.Equal("Mango", mango.Name);
            Assert.Equal(1.00m, mango.BasePrice);
            Assert.NotNull(mango.PricingStrategy);
        }

        [Fact]
        public void CreateStrawberry_ReturnsStrawberryWithCorrectProperties()
        {
            // Arrange & Act
            var strawberry = FruitFactory.CreateStrawberry();

            // Assert
            Assert.NotNull(strawberry);
            Assert.Equal("Strawberry", strawberry.Name);
            Assert.Equal(4.50m, strawberry.BasePrice);
            Assert.NotNull(strawberry.PricingStrategy);
        }

        [Fact]
        public void AllFruitFactory_MethodsReturnValidFruits()
        {
            // Arrange & Act
            var apple = FruitFactory.CreateApple();
            var banana = FruitFactory.CreateBanana();
            var cherry = FruitFactory.CreateCherry();
            var orange = FruitFactory.CreateOrange();
            var mango = FruitFactory.CreateMango();
            var strawberry = FruitFactory.CreateStrawberry();

            // Assert
            Assert.All(new[] { apple, banana, cherry, orange, mango, strawberry }, fruit =>
            {
                Assert.NotNull(fruit);
                Assert.NotEmpty(fruit.Name);
                Assert.True(fruit.BasePrice > 0);
                Assert.NotNull(fruit.PricingStrategy);
            });
        }
    }
}
