using MySql.Data.MySqlClient;

namespace ByteBite_Express
{
    public static class DatabaseHelper
    {
        public static event Action? AddedItemToDatabase;
        private const string ConnectionString = "Server=localhost;Port=3306;Database=counterflow;Uid=root;Pwd=IMGODasdf1234_15;";
        public static void InvokeAddedItemToDatabase()
        {
            AddedItemToDatabase?.Invoke();
        }
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
        // Category ==================================================================================
        public sealed class CategoryRowData {
            public int Id { get; init; }
            public string CategoryName { get; init; } = string.Empty;
        }

        public static CategoryRowData? FetchCategoryById(int categoryId) {
            if (categoryId <= 0) return null;
            using var conn = GetConnection();
            conn.Open();
            const string sql = @"SELECT id, category_name FROM categories WHERE id = @id LIMIT 1;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", categoryId);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new CategoryRowData {
                Id = reader.GetInt32("id"),
                CategoryName = reader.GetString("category_name")
            };
        }

        public static bool UpdateCategoryInDb(int categoryId, string newName) {
            try {
                using (var conn = GetConnection()) {
                    conn.Open();
                    string query = "UPDATE categories SET category_name = @category_name WHERE id = @id";
                    using (var cmd = new MySqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@category_name", newName);
                        cmd.Parameters.AddWithValue("@id", categoryId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062) {
                MessageBox.Show("A category with that name already exists.", "Duplicate Category",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            catch (Exception ex) {
                MessageBox.Show($"Failed to update category: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
        public static bool DeleteCategoryFromDb(int categoryId) {
            try {
                using (var conn = GetConnection()) {
                    conn.Open();
                    string query = "DELETE FROM categories WHERE id = @id";
                    using (var cmd = new MySqlCommand(query, conn)) {
                        cmd.Parameters.AddWithValue("@id", categoryId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (MySqlException ex) when (ex.Number == 1451) {
                MessageBox.Show(
                    "Cannot delete this category because products are still assigned to it. Reassign or remove those products first.",
                    "Category In Use",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return false;
            }
            catch (Exception ex) {
                MessageBox.Show($"Failed to delete category: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public record ProductRowData(
            int Id,
            string ProductName,
            int? CategoryId,
            string CategoryName,
            decimal Price,
            int Stock,
            bool Available,
            bool show_item,
            string? ImagePath
           );
        public static List<ProductRowData> FetchProducts(int? categoryId = null)
        {
            var list = new List<ProductRowData>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            string sql = @"
            SELECT
            p.id,
            p.product_name,
            p.category AS category_id,
            c.category_name,
            p.price,
            p.stock,
            p.available,
            p.show_item,
            p.image_path
            FROM products p
            LEFT JOIN categories c ON p.category = c.id";
            if (categoryId.HasValue) {
                sql += " WHERE p.category = @categoryId";
            }
            sql += " ORDER BY p.id ASC;";

            using var cmd = new MySqlCommand(sql, conn);
            if (categoryId.HasValue)
            {
                cmd.Parameters.AddWithValue("@categoryId", categoryId.Value);
            }

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32("id");
                string name = reader.GetString("product_name");
                int? catId = reader.IsDBNull(reader.GetOrdinal("category_id"))
                    ? null
                    : reader.GetInt32("category_id");
                string catName = reader.IsDBNull(reader.GetOrdinal("category_name"))
                    ? "Uncategorized"
                    : reader.GetString("category_name");
                decimal price = reader.GetDecimal("price");
                int stock = reader.GetInt32("stock");
                bool available = reader.GetBoolean("available");
                bool show_item = reader.GetBoolean("show_item");
                string? imgPath = reader.IsDBNull(reader.GetOrdinal("image_path"))
                    ? null
                    : reader.GetString("image_path");

                list.Add(new ProductRowData(id, name, catId, catName, price, stock, available, show_item, imgPath));
            }

            return list;
        }

        public static bool UpdateAvailableInDb(int id, bool available) {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("UPDATE products SET available = @available WHERE id = @id;", conn);
            cmd.Parameters.AddWithValue("@available", available);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }
        public static void UpdateShowItemInDb(int id, bool showOnKiosk){
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("UPDATE products SET `show_item` = @show_item WHERE id = @id;", conn);
            cmd.Parameters.AddWithValue("@show_item", showOnKiosk);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public static bool RestockProduct(int id, int currentStock) {
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand(
                "UPDATE products SET stock = stock + 10, available = TRUE WHERE id = @id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }

        public static bool DeleteProduct(int id, string name) {
            var confirm = MessageBox.Show($"Delete \"{name}\"?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return false;
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM products WHERE id = @id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }

        public static bool SaveProduct(string nameText, string priceText, string stockText, string? finalImagePath, int? selectedCategoryId, int? editProductId)
        {
            string productName = nameText.Trim();
            if (string.IsNullOrWhiteSpace(productName)) {
                MessageBox.Show("Please enter a product name.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!decimal.TryParse(priceText.Trim(), out decimal price) || price < 0) {
                MessageBox.Show("Enter a valid price (0 or higher).", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(stockText.Trim(), out int stock) || stock < 0) {
                MessageBox.Show("Enter a valid stock quantity (0 or higher).", "Invalid Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            try {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                if (editProductId.HasValue) {
                    const string updateSql = @"
                    UPDATE products
                    SET product_name = @product_name,
                        category = @category,
                        price = @price,
                        stock = @stock,
                        available = @available,
                        image_path = @image_path
                    WHERE id = @id;";

                    using var cmd = new MySqlCommand(updateSql, conn);
                    cmd.Parameters.AddWithValue("@id", editProductId.Value);
                    cmd.Parameters.AddWithValue("@product_name", productName);
                    cmd.Parameters.AddWithValue("@category", selectedCategoryId.HasValue ? selectedCategoryId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@available", stock > 0);
                    cmd.Parameters.AddWithValue("@image_path", finalImagePath != null ? finalImagePath : DBNull.Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else {
                    const string insertSql = @"
                    INSERT INTO products (product_name, category, price, stock, available, image_path)
                    VALUES (@product_name, @category, @price, @stock, @available, @image_path);";

                    using var cmd = new MySqlCommand(insertSql, conn);
                    cmd.Parameters.AddWithValue("@product_name", productName);
                    cmd.Parameters.AddWithValue("@category", selectedCategoryId.HasValue ? selectedCategoryId.Value : DBNull.Value);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@available", stock > 0);
                    cmd.Parameters.AddWithValue("@image_path", finalImagePath != null ? finalImagePath : DBNull.Value);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Product saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                DatabaseHelper.InvokeAddedItemToDatabase();
                AddedItemToDatabase?.Invoke();
                return true;
            }
            catch (Exception ex) {
                MessageBox.Show($"Failed to save product: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool IsProductAvailable(int itemId) {
            if (itemId <= 0) return false;
            using var conn = GetConnection();
            conn.Open();
            const string sql = @"SELECT available, stock FROM products WHERE id = @id LIMIT 1;";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", itemId);
            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return false;
            bool available = reader.GetBoolean("available");
            int stock = reader.IsDBNull(reader.GetOrdinal("stock")) ? 0 : reader.GetInt32("stock");
            return available && stock > 0;
        }
    }
}