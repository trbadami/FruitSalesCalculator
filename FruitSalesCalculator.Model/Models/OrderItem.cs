namespace FruitSalesCalculator.Model.Models
{
    /// <summary>
    /// Represents a single item in an order (a specific fruit with quantity/weight)
    /// </summary>
    public class OrderItem
    {
        /// <summary>
        /// Gets the fruit being ordered
        /// </summary>
        public Fruit Fruit { get; set; }

        /// <summary>
        /// Gets the quantity or weight of the fruit (depends on the fruit's pricing strategy)
        /// </summary>
        public decimal Quantity { get; set; }

        /// <summary>
        /// Initializes a new instance of the OrderItem class
        /// </summary>
        public OrderItem(Fruit fruit, decimal quantity)
        {
            if (fruit == null)
                throw new ArgumentNullException(nameof(fruit));
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

            Fruit = fruit;
            Quantity = quantity;
        }

        /// <summary>
        /// Gets the total price for this order item
        /// </summary>
        public decimal GetTotal()
        {
            return Fruit.CalculatePrice(Quantity);
        }

        /// <summary>
        /// Gets a string representation of the order item
        /// </summary>
        public override string ToString()
        {
            return $"{Fruit.Name} x {Quantity} = ${GetTotal():F2}";
        }
    }
}
