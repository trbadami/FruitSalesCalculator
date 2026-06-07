using FruitSalesCalculator.App.Factories;
using FruitSalesCalculator.Model.Models;

namespace FruitSalesCalculator.App
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════╗");
            Console.WriteLine("║     Welcome to Fruit Shop Sales Calculator     ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝\n");

            // Show menu
            DisplayMainMenu();
        }

        static void DisplayMainMenu()
        {
            while (true)
            {
                Console.WriteLine("\n╔════════════════════════════════════════════════╗");
                Console.WriteLine("║              Main Menu                         ║");
                Console.WriteLine("╚════════════════════════════════════════════════╝");
                Console.WriteLine("\nSelect an option:");
                Console.WriteLine("1. Display predefined order");
                Console.WriteLine("2. Create new custom order");
                Console.WriteLine("0. Exit");
                Console.Write("\nEnter your choice (0-2): ");

                string? input = Console.ReadLine();
                if (!int.TryParse(input, out int choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        DisplayPredefinedOrder();
                        break;
                    case 2:
                        CreateCustomOrder();
                        break;
                    case 0:
                        Console.WriteLine("\nThank you for using Fruit Shop Sales Calculator. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please enter 0, 1, or 2.");
                        break;
                }

                // Ask if user wants to continue
                Console.WriteLine("\nWould you like to perform another action? (y/n): ");
                string? continueResponse = Console.ReadLine()?.ToLower();
                if (continueResponse != "y")
                {
                    Console.WriteLine("\nThank you for using Fruit Shop Sales Calculator. Goodbye!");
                    break;
                }
            }
        }

        static void DisplayPredefinedOrder()
        {
            // Create an order
            var order = new Order();

            // Add some fruits to the order using the factory
            Console.WriteLine("\n\nBuilding sample order...\n");

            var apple = FruitFactory.CreateApple();
            var banana = FruitFactory.CreateBanana();
            var cherry = FruitFactory.CreateCherry();
            var orange = FruitFactory.CreateOrange();
            var strawberry = FruitFactory.CreateStrawberry();

            // Display available fruits
            Console.WriteLine("Available Fruits:");
            Console.WriteLine($"  1. {apple}");
            Console.WriteLine($"  2. {banana}");
            Console.WriteLine($"  3. {cherry}");
            Console.WriteLine($"  4. {orange}");
            Console.WriteLine($"  5. {strawberry}\n");

            // Add items to the order
            order.AddItem(new OrderItem(apple, 3));           // 3 kg of apples
            order.AddItem(new OrderItem(banana, 5));          // 5 bananas
            order.AddItem(new OrderItem(cherry, 3));          // 3 kg of cherries (with discount)
            order.AddItem(new OrderItem(orange, 2.5m));       // 2.5 kg of oranges
            order.AddItem(new OrderItem(strawberry, 1.5m));   // 1.5 kg of strawberries (with discount)

            // Display the order
            Console.WriteLine(order.GetSummary());

            Console.WriteLine("\n╔════════════════════════════════════════════════╗");
            Console.WriteLine("║            Thank you for your order!           ║");
            Console.WriteLine("╚════════════════════════════════════════════════╝");
        }

        static void CreateCustomOrder()
        {
            var customOrder = new Order();

            while (true)
            {
                Console.WriteLine("\nSelect a fruit:");
                Console.WriteLine("1. Apple");
                Console.WriteLine("2. Banana");
                Console.WriteLine("3. Cherry");
                Console.WriteLine("4. Orange");
                Console.WriteLine("5. Strawberry");
                Console.WriteLine("0. Finish order");
                Console.Write("Enter choice (0-5): ");

                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 0 || choice > 5)
                {
                    Console.WriteLine("Invalid choice. Please try again.");
                    continue;
                }

                if (choice == 0)
                    break;

                Fruit? selectedFruit = choice switch
                {
                    1 => FruitFactory.CreateApple(),
                    2 => FruitFactory.CreateBanana(),
                    3 => FruitFactory.CreateCherry(),
                    4 => FruitFactory.CreateOrange(),
                    5 => FruitFactory.CreateStrawberry(),
                    _ => null
                };

                if (selectedFruit == null)
                    continue;

                Console.Write($"Enter quantity for {selectedFruit.Name}: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal quantity) && quantity > 0)
                {
                    customOrder.AddItem(new OrderItem(selectedFruit, quantity));
                    
                    // Determine unit based on pricing strategy
                    string unit = GetUnitForFruit(selectedFruit);
                    Console.WriteLine($"✓ Added {quantity}{unit}{selectedFruit.Name}");
                }
                else
                {
                    Console.WriteLine("Invalid quantity. Please enter a positive number.");
                }
            }

            if (customOrder.ItemCount > 0)
            {
                Console.WriteLine("\n" + customOrder.GetSummary());
            }
            else
            {
                Console.WriteLine("\nNo items added to the order.");
            }
        }

        static string GetUnitForFruit(Fruit fruit)
        {
            // Get the pricing strategy description to determine the unit
            string description = fruit.PricingStrategy.GetDescription();
            
            // Determine unit based on strategy type
            if (description.Contains("Kilogram", StringComparison.OrdinalIgnoreCase))
            {
                return "kg ";
            }
            else if (description.Contains("Item", StringComparison.OrdinalIgnoreCase))
            {
                return " ";
            }
            
            // Default fallback
            return " ";
        }
    }
}
