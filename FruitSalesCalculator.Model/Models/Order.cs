namespace FruitSalesCalculator.Model.Models
{
    /// <summary>
    /// Represents a complete order containing multiple items
    /// </summary>
    public class Order
    {
        private readonly List<OrderItem> _items = new();

        /// <summary>
        /// Gets all items in the order
        /// </summary>
        public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();

        /// <summary>
        /// Gets the total number of items in the order
        /// </summary>
        public int ItemCount => _items.Count;

        /// <summary>
        /// Adds an item to the order
        /// </summary>
        public void AddItem(OrderItem item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            _items.Add(item);
        }

        /// <summary>
        /// Removes an item from the order
        /// </summary>
        public bool RemoveItem(OrderItem item)
        {
            return _items.Remove(item);
        }

        /// <summary>
        /// Clears all items from the order
        /// </summary>
        public void Clear()
        {
            _items.Clear();
        }

        /// <summary>
        /// Calculates the total cost of the order
        /// </summary>
        public decimal GetTotal()
        {
            return _items.Sum(item => item.GetTotal());
        }

        /// <summary>
        /// Gets a detailed summary of the order
        /// </summary>
        public string GetSummary()
        {
            if (_items.Count == 0)
                return "Order is empty.";

            var summary = "=== ORDER SUMMARY ===\n";
            foreach (var item in _items)
            {
                summary += $"{item}\n";
            }
            summary += $"{'=',-20}\n";
            summary += $"Total: ${GetTotal():F2}";

            return summary;
        }
    }
}
