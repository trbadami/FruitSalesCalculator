# Fruit Sales Calculator

A professional C# application demonstrating the **Strategy Design Pattern** for flexible pricing models. The system calculates order totals based on different fruit types and pricing strategies, with comprehensive unit tests covering all functionality.

## Project Architecture

This solution consists of four well-organized projects:

### 1. **FruitSalesCalculator.Model** (Models Layer)
- **Location**: `FruitSalesCalculator.Model/`
- **Responsibility**: Contains core domain models
- **Contents**:
  - `Fruit.cs` - Represents a fruit with pricing strategy
  - `OrderItem.cs` - A single line item in an order
  - `Order.cs` - Complete order with multiple items
  - `IPricingStrategy.cs` - Interface for pricing strategies

### 2. **FruitSalesCalculator.Core** (Business Logic Layer)
- **Location**: `FruitSalesCalculator.Core/`
- **Responsibility**: Contains pricing strategy implementations
- **Contents**:
  - `PerKilogramStrategy.cs` - Linear pricing per kilogram
  - `PerItemStrategy.cs` - Linear pricing per individual item
  - `DiscountedPerKilogramStrategy.cs` - Per kilogram with volume discount
- **Dependencies**: References `FruitSalesCalculator.Model`

### 3. **FruitSalesCalculator.App** (Presentation Layer)
- **Location**: `FruitSalesCalculator.App/`
- **Responsibility**: Console UI and factory
- **Contents**:
  - `Program.cs` - Main console application with interactive menu
  - `Factories/FruitFactory.cs` - Factory for creating fruit instances
- **Dependencies**: References `FruitSalesCalculator.Core` and `FruitSalesCalculator.Model`

### 4. **FruitSalesCalculator.Test** (Test Layer)
- **Location**: `FruitSalesCalculator.Test/`
- **Responsibility**: Comprehensive unit tests with XUnit
- **Test Files**:
  - `FruitTests.cs` - 9 tests for Fruit model
  - `OrderItemTests.cs` - 10 tests for OrderItem functionality
  - `OrderTests.cs` - 12 tests for Order logic
  - `PerKilogramStrategyTests.cs` - 10 tests for per-kg pricing
  - `PerItemStrategyTests.cs` - 8 tests for per-item pricing
  - `DiscountedPerKilogramStrategyTests.cs` - 10 tests for discounted pricing
  - `FruitFactoryTests.cs` - 7 tests for factory pattern
  - `PerKilogramStrategyTests.cs` - 8 additional tests
  - `PerItemStrategyTests.cs` - 4 additional tests
- **Total**: 78 comprehensive unit tests using AAA (Arrange-Act-Assert) pattern
- **Dependencies**: References all other projects

## Design Patterns Used

### 1. **Strategy Pattern** (Primary Pattern)
The system uses the Strategy pattern for flexible pricing models through the `IPricingStrategy` interface:

```csharp
public interface IPricingStrategy
{
    decimal CalculatePrice(decimal basePrice, decimal quantity);
    string GetDescription();
}
```

**Benefits**:
- ✅ Easily add new pricing strategies without modifying existing code
- ✅ Different fruits can use different strategies
- ✅ Runtime strategy switching
- ✅ Follows Open/Closed Principle

**Implementations**:
- `PerKilogramStrategy` - Standard per-weight pricing
- `PerItemStrategy` - Standard per-item pricing
- `DiscountedPerKilogramStrategy` - Volume-based discounting

### 2. **Factory Pattern** (Secondary Pattern)
The `FruitFactory` class provides centralized fruit creation:

```csharp
public static class FruitFactory
{
    public static Fruit CreateApple() { ... }
    public static Fruit CreateBanana() { ... }
    public static Fruit CreateCherry() { ... }
    // More methods...
}
```

**Benefits**:
- ✅ Centralized configuration management
- ✅ Consistent fruit creation
- ✅ Easy to modify fruit properties globally

## Features & Fruit Types

### Available Fruits
| Fruit | Base Price | Pricing Model | Notes |
|-------|-----------|---------------|-------|
| Apple | $2.00 | Per Kilogram | Linear pricing |
| Banana | $0.30 | Per Item | Linear pricing |
| Cherry | $5.00 | Per Kg with Discount | 10% off when > 2kg |
| Orange | $1.50 | Per Kilogram | Linear pricing |
| Mango | $1.00 | Per Item | Linear pricing |
| Strawberry | $4.50 | Per Kg with Discount | 15% off when > 1kg |

## Building & Running

### Prerequisites
- .NET 8.0 or higher
- Visual Studio 2022 or Visual Studio Code

### Build the Solution
```bash
dotnet build FruitSalesCalculator.sln
```

### Run the Application
```bash
dotnet run --project FruitSalesCalculator.App/FruitSalesCalculator.App.csproj
```

**Interactive Menu Options:**
1. Display predefined sample order with all fruits
2. Create a custom order by selecting fruits and quantities
3. Exit the application

The application provides unit display (kg for weight-based, items for count-based) with each added item.

### Run All Tests
```bash
dotnet test
```

### Run Specific Test Project
```bash
dotnet test FruitSalesCalculator.Test/FruitSalesCalculator.Test.csproj
```

## Usage Example

```csharp
// Create an order
var order = new Order();

// Create fruits using factory
var apple = FruitFactory.CreateApple();
var banana = FruitFactory.CreateBanana();
var cherry = FruitFactory.CreateCherry();

// Add items to order
order.AddItem(new OrderItem(apple, 3));      // 3 kg of apples = $6.00
order.AddItem(new OrderItem(banana, 5));     // 5 bananas = $1.50
order.AddItem(new OrderItem(cherry, 3));     // 3 kg cherries = $13.50 (10% discount)

// Get total
decimal total = order.GetTotal();             // $21.00

// Display summary
Console.WriteLine(order.GetSummary());
```

## Extending the System

### Adding a New Pricing Strategy

1. Create a new class implementing `IPricingStrategy`:

```csharp
public class BulkDiscountStrategy : IPricingStrategy
{
    public decimal CalculatePrice(decimal basePrice, decimal quantity)
    {
        // Custom logic here
        return basePrice * quantity * discountFactor;
    }

    public string GetDescription()
    {
        return "Bulk Discount Pricing";
    }
}
```

2. Use it in the factory:

```csharp
public static Fruit CreateNewFruit()
{
    return new Fruit("NewFruit", 10.00m, new BulkDiscountStrategy());
}
```

### Adding a New Fruit Type

1. Add a method to `FruitFactory`:

```csharp
public static Fruit CreatePineapple()
{
    return new Fruit("Pineapple", 3.50m, new PerItemStrategy());
}
```

2. Update your orders to use it:

```csharp
order.AddItem(new OrderItem(FruitFactory.CreatePineapple(), 2));
```

### Modifying Existing Prices

Change values directly in `FruitFactory` - no code elsewhere needs modification:

```csharp
public static Fruit CreateApple()
{
    return new Fruit("Apple", 2.50m, new PerKilogramStrategy()); // Changed from 2.00m
}
```

## Code Quality

### Test Coverage
- **78 Total Tests** across 7 test classes
- **AAA Pattern**: All tests follow Arrange-Act-Assert structure
- **High Coverage**: Core logic, edge cases, error conditions, null validation
- **XUnit Framework**: Modern, efficient testing
- **All tests passing**: ✅ 100% success rate

### Test Categories
1. **Model Tests** - Fruit, OrderItem, Order validation
2. **Strategy Tests** - Each pricing strategy thoroughly tested
3. **Integration Tests** - Complex orders with multiple strategies
4. **Factory Tests** - Fruit creation and configuration

### Code Metrics
- **Clean Architecture**: Clear separation of concerns
- **SOLID Principles**:
  - ✅ Single Responsibility - Each class has one reason to change
  - ✅ Open/Closed - Open for extension, closed for modification
  - ✅ Liskov Substitution - Strategies are freely substitutable
  - ✅ Interface Segregation - Small, focused interfaces
  - ✅ Dependency Inversion - Depend on abstractions (IPricingStrategy)
```

## Performance Considerations

- **Strategy Pattern**: No performance overhead; strategies are simple calculations
- **Factory Pattern**: Minimal overhead; only creates objects as needed
- **Order Calculations**: O(n) where n is number of items (optimal)
- **Memory**: Modest memory footprint; suitable for all use cases

## Future Enhancements

1. **Database Integration**: Persist orders and fruit catalogs
2. **REST API**: Expose functionality as web service
3. **Seasonal Pricing**: Add time-based pricing strategies
4. **Loyalty Discounts**: Implement customer-based discount strategies
5. **Inventory Management**: Track stock levels
6. **Tax Calculation**: Add regional tax strategies
7. **Receipt Generation**: Export orders as PDF/CSV
8. **Multi-language Support**: Internationalize output messages

## Conclusion

The Fruit Shop Calculator demonstrates how design patterns (particularly the Strategy pattern) can create flexible, maintainable, and extensible systems. The combination of clear separation of concerns, comprehensive testing, and thoughtful API design makes it easy to understand, modify, and extend the system for future requirements.

The Strategy pattern is particularly effective here because pricing logic is inherently varied and likely to change frequently. By encapsulating each pricing approach in its own class, we achieve maximum flexibility with minimal code duplication.
