<!-- Use this file to provide workspace-specific custom instructions to Copilot -->

## Fruit Shop Calculator - Project Documentation

This project demonstrates professional C# software engineering using the **Strategy Pattern** for flexible pricing models.

### Architecture Overview
- **Strategy Pattern**: Core design pattern for pricing flexibility (IPricingStrategy interface with multiple implementations)
- **Factory Pattern**: Centralized fruit creation (FruitFactory class)
- **Models**: Fruit, OrderItem, Order classes with clear separation of concerns
- **Tests**: 53 comprehensive XUnit tests using AAA pattern

### Key Design Decisions

1. **Strategy Pattern for Pricing**: Allows any fruit to use any pricing strategy, enabling:
   - Per-kilogram pricing (PerKilogramStrategy)
   - Per-item pricing (PerItemStrategy)
   - Discounted pricing (DiscountedPerKilogramStrategy)
   - Easy addition of new strategies without modifying existing code

2. **Factory Pattern**: FruitFactory provides centralized object creation with consistent configurations

3. **Clean Architecture**: 
   - Models focus on data and behavior
   - Pricing logic isolated in strategy classes
   - Factory handles object creation
   - Order orchestrates the calculation

### Project Structure
```
src/
  ├── Models/ (Fruit, Order, OrderItem)
  ├── Pricing/ (IPricingStrategy, strategy implementations)
  ├── Factories/ (FruitFactory)
  └── Program.cs (Demo application)

tests/ (53 unit tests with AAA pattern)
```

### Running the Project
```bash
dotnet build
dotnet run --project src/FruitShopCalculator.csproj
dotnet test
```

### Extension Points
- Add new pricing strategies by implementing IPricingStrategy
- Add new fruits to FruitFactory
- Support new discount tiers by creating DiscountStrategy variants

For detailed documentation, see [README.md](../README.md)
