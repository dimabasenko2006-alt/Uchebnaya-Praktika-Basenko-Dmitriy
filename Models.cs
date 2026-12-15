namespace SmartShoppingList
{
    public class ShoppingItem
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public bool IsBought { get; set; }

        public decimal TotalCost => Price * Quantity;
    }
}
