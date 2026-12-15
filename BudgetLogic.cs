namespace SmartShoppingList
{
    public class BudgetLogic
    {
        public decimal CalculateTotalPlanned(List<ShoppingItem> items)
        {
            return items.Sum(i => i.TotalCost);
        }

        public decimal CalculateSpent(List<ShoppingItem> items)
        {
            return items.Where(i => i.IsBought).Sum(i => i.TotalCost);
        }

        public decimal CalculateRemainingBudget(decimal limit, List<ShoppingItem> items)
        {
            return limit - CalculateTotalPlanned(items);
        }

        public Dictionary<string, decimal> GetExpensesByCategory(List<ShoppingItem> items)
        {
            return items
                .GroupBy(i => i.Category)
                .ToDictionary(g => g.Key, g => g.Sum(i => i.TotalCost));
        }
    }
}
