using Microsoft.Data.SqlClient;

namespace SmartShoppingList
{
    public class DatabaseModule
    {
        private readonly string _connectionString;

        public DatabaseModule(string serverName = @"CMELFM\SQLEXPRESS", string dbName = "SmartShoppingDB")

        {
            _connectionString = $"Server={serverName};Database={dbName};Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public decimal GetBudgetLimit()
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT TotalLimit FROM dbo.BudgetSettings WHERE Id = 1;";
            return Convert.ToDecimal(command.ExecuteScalar());
        }

        public void UpdateBudgetLimit(decimal newLimit)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "UPDATE dbo.BudgetSettings SET TotalLimit = @limit WHERE Id = 1;";
            command.Parameters.AddWithValue("@limit", newLimit);
            command.ExecuteNonQuery();
        }

        public void AddItem(ShoppingItem item)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = @"
                INSERT INTO dbo.ShoppingItems (Name, Category, Price, Quantity, IsBought)
                VALUES (@name, @category, @price, @quantity, 0);";
            command.Parameters.AddWithValue("@name", item.Name);
            command.Parameters.AddWithValue("@category", item.Category);
            command.Parameters.AddWithValue("@price", item.Price);
            command.Parameters.AddWithValue("@quantity", item.Quantity);
            command.ExecuteNonQuery();
        }

        public List<ShoppingItem> GetAllItems()
        {
            var items = new List<ShoppingItem>();
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "SELECT Id, Name, Category, Price, Quantity, IsBought FROM dbo.ShoppingItems;";

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                items.Add(new ShoppingItem
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Category = reader.GetString(2),
                    Price = reader.GetDecimal(3),
                    Quantity = reader.GetInt32(4),
                    IsBought = reader.GetBoolean(5)
                });
            }
            return items;
        }

        public void ToggleBoughtStatus(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "UPDATE dbo.ShoppingItems SET IsBought = CASE WHEN IsBought = 1 THEN 0 ELSE 1 END WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }

        public void DeleteItem(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            connection.Open();

            var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM dbo.ShoppingItems WHERE Id = @id;";
            command.Parameters.AddWithValue("@id", id);
            command.ExecuteNonQuery();
        }
    }
}
