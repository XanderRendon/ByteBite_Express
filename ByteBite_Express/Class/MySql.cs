using MySql.Data.MySqlClient;
using System.Data;

namespace ByteBite_Express {
    public static class DatabaseHelper {
        public static event Action? AddedItemToDatabase;
        private const string ConnectionString = "Server=localhost;Port=3306;Database=counterflow;Uid=root;Pwd=IMGODasdf1234_15;";
        public static void InvokeAddedItemToDatabase() {AddedItemToDatabase?.Invoke();}
        public static MySqlConnection GetConnection(){return new MySqlConnection(ConnectionString);}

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
        public static List<ProductRowData> FetchProducts() {
            return FetchProductsCore(categoryId: null);
        }
        public static List<ProductRowData> FetchProducts(int categoryId) {
            return FetchProductsCore(categoryId);
        }
        public static List<ProductRowData> FetchProducts(int? categoryId) {
            return FetchProductsCore(categoryId);
        }

        private static List<ProductRowData> FetchProductsCore(int? categoryId) {
            var list = new List<ProductRowData>();
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT p.id, p.product_name, p.category AS category_id, c.category_name,
                p.price, p.stock, p.available, p.show_item, p.image_path
                FROM products p LEFT JOIN categories c ON p.category = c.id";
            if (categoryId.HasValue) {
                sql += " WHERE p.category = @categoryId";
            }
            sql += " ORDER BY p.id ASC;";
            using var cmd = new MySqlCommand(sql, conn);
            if (categoryId.HasValue) {
                cmd.Parameters.AddWithValue("@categoryId", categoryId.Value);
            }
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) {
                int id = reader.GetInt32("id");
                string name = reader.GetString("product_name");
                int? catId = reader.IsDBNull(reader.GetOrdinal("category_id"))? null: reader.GetInt32("category_id");
                string catName = reader.IsDBNull(reader.GetOrdinal("category_name"))? "Uncategorized": reader.GetString("category_name");
                decimal price = reader.GetDecimal("price");
                int stock = reader.GetInt32("stock");
                bool available = reader.GetBoolean("available");
                bool show_item = reader.GetBoolean("show_item");
                string? imgPath = reader.IsDBNull(reader.GetOrdinal("image_path"))? null: reader.GetString("image_path");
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
            using var cmd = new MySqlCommand("UPDATE products SET stock = stock + 10, available = TRUE WHERE id = @id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }
        public static bool DeleteProduct(int id, string name) {
            var confirm = MessageBox.Show($"Delete \"{name}\"?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return false;
            using var conn = GetConnection();
            conn.Open();
            using var cmd = new MySqlCommand("DELETE FROM products WHERE id = @id;", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
            return true;
        }
        public static bool SaveProduct(string nameText, string priceText, string stockText, string? finalImagePath, int? selectedCategoryId, int? editProductId) {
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
                    const string updateSql = @"UPDATE products SET product_name = @product_name, category = @category,
                        price = @price, stock = @stock, available = @available, image_path = @image_path WHERE id = @id;";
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

        public static int SubmitOrderToQueue(int[][] cartItems, string? customerNote) {
            if (cartItems == null || cartItems.Length == 0)
                throw new InvalidOperationException("Cannot submit an empty cart.");
            // Consolidate duplicate itemIds if present
            var mergedQuantities = new Dictionary<int, int>();
            foreach (var entry in cartItems) {
                if (entry == null || entry.Length < 2) continue;
                int itemId = entry[0];
                int qty = entry[1];
                if (itemId <= 0 || qty <= 0) continue;
                mergedQuantities[itemId] = mergedQuantities.TryGetValue(itemId, out int current)? current + qty : qty;
            }
            if (mergedQuantities.Count == 0)
                throw new InvalidOperationException("No valid items in cart.");
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction(IsolationLevel.ReadCommitted);
            try {
                var lineItems = new List<(int ProductId, string Name, decimal UnitPrice, int Quantity, decimal LineTotal)>();
                decimal orderTotal = 0m;
                const string selectSql = @"SELECT id, product_name, price, stock, available FROM products
                WHERE id = @id LIMIT 1 FOR UPDATE;";
                foreach (var kvp in mergedQuantities) {
                    int productId = kvp.Key;
                    int quantity = kvp.Value;
                    using var selectCmd = new MySqlCommand(selectSql, conn, tx);
                    selectCmd.Parameters.AddWithValue("@id", productId);
                    using var reader = selectCmd.ExecuteReader();
                    if (!reader.Read()) throw new InvalidOperationException($"Product ID {productId} was not found.");
                    bool available = reader.GetBoolean("available");
                    int stock = reader.IsDBNull(reader.GetOrdinal("stock")) ? 0 : reader.GetInt32("stock");
                    string productName = reader.GetString("product_name");
                    decimal unitPrice = reader.GetDecimal("price");
                    if (!available || stock < quantity)
                        throw new InvalidOperationException($"'{productName}' is unavailable or only has {stock} left in stock.");
                    decimal lineTotal = unitPrice * quantity;
                    orderTotal += lineTotal;
                    lineItems.Add((productId, productName, unitPrice, quantity, lineTotal));
                }
                string cleanNote = string.IsNullOrWhiteSpace(customerNote)? string.Empty : customerNote.Trim();
                if (cleanNote.Length > 500) cleanNote = cleanNote[..500];
                string orderNumber = $"ORD-{DateTime.Now:yyyyMMdd-HHmmss}-{Random.Shared.Next(100, 999)}";
                const string insertOrderSql = @"INSERT INTO order_queue (order_number, customer_note, total_amount, order_status)
                VALUES (@order_number, @customer_note, @total_amount, 'PENDING'); SELECT LAST_INSERT_ID();";
                int orderQueueId;
                using (var insertOrderCmd = new MySqlCommand(insertOrderSql, conn, tx)) {
                    insertOrderCmd.Parameters.AddWithValue("@order_number", orderNumber);
                    insertOrderCmd.Parameters.AddWithValue("@customer_note", string.IsNullOrEmpty(cleanNote) ? DBNull.Value : cleanNote);
                    insertOrderCmd.Parameters.AddWithValue("@total_amount", orderTotal);
                    orderQueueId = Convert.ToInt32(insertOrderCmd.ExecuteScalar());
                }
                const string insertItemSql = @" INSERT INTO order_queue_items (order_queue_id, product_id, product_name_snapshot, unit_price, quantity, line_total)
                VALUES (@order_queue_id, @product_id, @product_name_snapshot, @unit_price, @quantity, @line_total);";
                const string deductStockSql = @" UPDATE products SET stock = stock - @qty, available = CASE WHEN (stock - @qty) <= 0 THEN FALSE ELSE available END
                WHERE id = @id;";
                foreach (var item in lineItems) {
                    using var insertItemCmd = new MySqlCommand(insertItemSql, conn, tx);
                    insertItemCmd.Parameters.AddWithValue("@order_queue_id", orderQueueId);
                    insertItemCmd.Parameters.AddWithValue("@product_id", item.ProductId);
                    insertItemCmd.Parameters.AddWithValue("@product_name_snapshot", item.Name);
                    insertItemCmd.Parameters.AddWithValue("@unit_price", item.UnitPrice);
                    insertItemCmd.Parameters.AddWithValue("@quantity", item.Quantity);
                    insertItemCmd.Parameters.AddWithValue("@line_total", item.LineTotal);
                    insertItemCmd.ExecuteNonQuery();
                    using var stockCmd = new MySqlCommand(deductStockSql, conn, tx);
                    stockCmd.Parameters.AddWithValue("@qty", item.Quantity);
                    stockCmd.Parameters.AddWithValue("@id", item.ProductId);
                    stockCmd.ExecuteNonQuery();
                }
                tx.Commit();
                return orderQueueId;
            }
            catch {
                tx.Rollback();
                throw;
            }
        }


        // ==================================
        public sealed class OrderQueueItemData {
            public int Id { get; init; }
            public int? ProductId { get; init; }
            public string ProductName { get; init; } = string.Empty;
            public decimal UnitPrice { get; init; }
            public int Quantity { get; init; }
            public decimal LineTotal { get; init; }
        }
        public sealed class OrderQueueRowData{
            public int Id { get; init; }
            public string OrderNumber { get; init; } = string.Empty;
            public string? CustomerNote { get; init; }
            public decimal TotalAmount { get; init; }
            public string OrderStatus { get; init; } = "PENDING";
            public DateTime CreatedAt { get; init; }
            public List<OrderQueueItemData> Items { get; init; } = new();
        }
        public static List<OrderQueueRowData> FetchOrderQueue() {
            var orders = new List<OrderQueueRowData>();
            var ordersById = new Dictionary<int, OrderQueueRowData>();
            using var conn = GetConnection();
            conn.Open();
            const string orderSql = @"SELECT id, order_number, customer_note, total_amount, order_status, created_at
                FROM order_queue ORDER BY created_at ASC, id ASC;";
            using (var cmd = new MySqlCommand(orderSql, conn))
            using (var reader = cmd.ExecuteReader()) {
                while (reader.Read()) {
                    var order = new OrderQueueRowData {
                        Id = reader.GetInt32("id"),
                        OrderNumber = reader.GetString("order_number"),
                        CustomerNote = reader.IsDBNull(reader.GetOrdinal("customer_note"))? null : reader.GetString("customer_note"),
                        TotalAmount = reader.GetDecimal("total_amount"),
                        OrderStatus = reader.GetString("order_status"),
                        CreatedAt = reader.GetDateTime("created_at"),
                    };
                    orders.Add(order);
                    ordersById[order.Id] = order;
                }
            }
            if (ordersById.Count == 0) return orders;
            const string itemsSql = @"
            SELECT id, order_queue_id, product_id, product_name_snapshot, unit_price, quantity, line_total
            FROM order_queue_items ORDER BY id ASC;";
            using (var itemCmd = new MySqlCommand(itemsSql, conn))
            using (var itemReader = itemCmd.ExecuteReader()) {
                while (itemReader.Read()) {
                    int queueId = itemReader.GetInt32("order_queue_id");
                    if (!ordersById.TryGetValue(queueId, out var order)) continue;
                    order.Items.Add(new OrderQueueItemData {
                        Id = itemReader.GetInt32("id"),
                        ProductId = itemReader.IsDBNull(itemReader.GetOrdinal("product_id"))? null : itemReader.GetInt32("product_id"),
                        ProductName = itemReader.GetString("product_name_snapshot"),
                        UnitPrice = itemReader.GetDecimal("unit_price"),
                        Quantity = itemReader.GetInt32("quantity"),
                        LineTotal = itemReader.GetDecimal("line_total"),
                    });
                }
            }
            return orders;
        }

        public static bool CompleteOrderToHistory(int queueId) {
            if (queueId <= 0) return false;
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction(IsolationLevel.ReadCommitted);
            try {
                const string insertHistorySql = @"
                INSERT INTO order_history (source_queue_id, order_number, customer_note,
                total_amount, final_status, ordered_at, completed_at)
                SELECT q.id, q.order_number, q.customer_note, q.total_amount, 'COMPLETED', q.created_at, NOW()
                FROM order_queue q WHERE q.id = @queueId;";
                int affected;
                using (var insertOrderCmd = new MySqlCommand(insertHistorySql, conn, tx)) {
                    insertOrderCmd.Parameters.AddWithValue("@queueId", queueId);
                    affected = insertOrderCmd.ExecuteNonQuery();
                }
                if (affected == 0) {
                    tx.Rollback();
                    return false;
                }
                const string insertHistoryItemsSql = @"
                INSERT INTO order_history_items (order_history_id, product_id, product_name_snapshot, unit_price, quantity, line_total)
                SELECT LAST_INSERT_ID(), qi.product_id, qi.product_name_snapshot, qi.unit_price, qi.quantity, qi.line_total
                FROM order_queue_items qi WHERE qi.order_queue_id = @queueId;";
                using (var insertItemsCmd = new MySqlCommand(insertHistoryItemsSql, conn, tx)) {
                    insertItemsCmd.Parameters.AddWithValue("@queueId", queueId);
                    insertItemsCmd.ExecuteNonQuery();
                }
                const string deleteQueueSql = @"DELETE FROM order_queue WHERE id = @queueId;";
                using (var deleteCmd = new MySqlCommand(deleteQueueSql, conn, tx)) {
                    deleteCmd.Parameters.AddWithValue("@queueId", queueId);
                    deleteCmd.ExecuteNonQuery();
                }
                tx.Commit();
                return true;
            }
            catch {
                tx.Rollback();
                throw;
            }
        }
        public static bool RemoveOrderFromQueue(int queueId) {
            if (queueId <= 0) return false;
            using var conn = GetConnection();
            conn.Open();
            using var tx = conn.BeginTransaction(IsolationLevel.ReadCommitted);
            try {
                const string insertHistorySql = @"INSERT INTO order_history (source_queue_id, order_number,
                customer_note, total_amount, final_status, ordered_at, completed_at)
                SELECT q.id, q.order_number, q.customer_note, q.total_amount, 'CANCELLED', q.created_at,
                NOW() FROM order_queue q WHERE q.id = @queueId;";
                int affected;
                using (var insertOrderCmd = new MySqlCommand(insertHistorySql, conn, tx)) {
                    insertOrderCmd.Parameters.AddWithValue("@queueId", queueId);
                    affected = insertOrderCmd.ExecuteNonQuery();
                }
                if (affected == 0) {
                    tx.Rollback();
                    return false;
                }
                const string insertHistoryItemsSql = @"INSERT INTO order_history_items (order_history_id,
                product_id, product_name_snapshot, unit_price, quantity, line_total)
                SELECT LAST_INSERT_ID(), qi.product_id, qi.product_name_snapshot, qi.unit_price,
                qi.quantity, qi.line_total FROM order_queue_items qi WHERE qi.order_queue_id = @queueId;";
                using (var insertItemsCmd = new MySqlCommand(insertHistoryItemsSql, conn, tx)) {
                    insertItemsCmd.Parameters.AddWithValue("@queueId", queueId);
                    insertItemsCmd.ExecuteNonQuery();
                }
                const string deleteQueueSql = @"DELETE FROM order_queue WHERE id = @queueId;";
                using (var deleteCmd = new MySqlCommand(deleteQueueSql, conn, tx)) {
                    deleteCmd.Parameters.AddWithValue("@queueId", queueId);
                    deleteCmd.ExecuteNonQuery();
                }
                tx.Commit();
                return true;
            }
            catch {
                tx.Rollback();
                throw;
            }
        }

        // ==================================
        public sealed class OrderHistoryItemData {
            public int Id { get; init; }
            public int? ProductId { get; init; }
            public string ProductName { get; init; } = string.Empty;
            public decimal UnitPrice { get; init; }
            public int Quantity { get; init; }
            public decimal LineTotal { get; init; }
        }
        public sealed class OrderHistoryRowData {
            public int Id { get; init; }
            public int? SourceQueueId { get; init; }
            public string OrderNumber { get; init; } = string.Empty;
            public string? CustomerNote { get; init; }
            public decimal TotalAmount { get; init; }
            public string FinalStatus { get; init; } = "COMPLETED";
            public DateTime OrderedAt { get; init; }
            public DateTime CompletedAt { get; init; }
            public List<OrderHistoryItemData> Items { get; init; } = new();
        }
        public static List<OrderHistoryRowData> FetchOrderHistory() {
            var orders = new List<OrderHistoryRowData>();
            var ordersById = new Dictionary<int, OrderHistoryRowData>();
            using var conn = GetConnection();
            conn.Open();
            const string historySql = @"
            SELECT id, source_queue_id, order_number, customer_note, total_amount, final_status, ordered_at, completed_at
            FROM order_history ORDER BY completed_at DESC, id DESC;";
            using (var cmd = new MySqlCommand(historySql, conn))
            using (var reader = cmd.ExecuteReader()) {
                while (reader.Read()) {
                    var order = new OrderHistoryRowData {
                        Id = reader.GetInt32("id"),
                        SourceQueueId = reader.IsDBNull(reader.GetOrdinal("source_queue_id"))? null: reader.GetInt32("source_queue_id"),
                        OrderNumber = reader.GetString("order_number"),
                        CustomerNote = reader.IsDBNull(reader.GetOrdinal("customer_note"))? null: reader.GetString("customer_note"),
                        TotalAmount = reader.GetDecimal("total_amount"),
                        FinalStatus = reader.GetString("final_status"),
                        OrderedAt = reader.GetDateTime("ordered_at"),
                        CompletedAt = reader.GetDateTime("completed_at"),
                    };
                    orders.Add(order);
                    ordersById[order.Id] = order;
                }
            }
            if (ordersById.Count == 0) return orders;
            const string itemsSql = @"
            SELECT id, order_history_id, product_id, product_name_snapshot, unit_price, quantity, line_total
            FROM order_history_items ORDER BY id ASC;";
            using (var itemCmd = new MySqlCommand(itemsSql, conn))
            using (var itemReader = itemCmd.ExecuteReader()) {
                while (itemReader.Read()) {
                    int historyId = itemReader.GetInt32("order_history_id");
                    if (!ordersById.TryGetValue(historyId, out var order)) continue;
                    order.Items.Add(new OrderHistoryItemData {
                        Id = itemReader.GetInt32("id"),
                        ProductId = itemReader.IsDBNull(itemReader.GetOrdinal("product_id"))? null: itemReader.GetInt32("product_id"),
                        ProductName = itemReader.GetString("product_name_snapshot"),
                        UnitPrice = itemReader.GetDecimal("unit_price"),
                        Quantity = itemReader.GetInt32("quantity"),
                        LineTotal = itemReader.GetDecimal("line_total"),
                    });
                }
            }
            return orders;
        }
        public static bool DeleteOrderHistory(int historyId) {
            if (historyId <= 0) return false;
            using var conn = GetConnection();
            conn.Open();
            const string deleteSql = @"DELETE FROM order_history WHERE id = @historyId;";
            using var cmd = new MySqlCommand(deleteSql, conn);
            cmd.Parameters.AddWithValue("@historyId", historyId);
            return cmd.ExecuteNonQuery() > 0;
        }


        // ==================================
        public sealed class DailySalesPoint {
            public DateTime Day { get; init; }
            public string Label { get; init; } = string.Empty;
            public decimal TotalSales { get; init; }
        }
        public sealed class RecentActivityEntry {
            public string OrderNumber { get; init; } = string.Empty;
            public string Source { get; init; } = string.Empty; // "QUEUE" or "HISTORY"
            public string Status { get; init; } = string.Empty;
            public int ItemCount { get; init; }
            public decimal TotalAmount { get; init; }
            public DateTime Timestamp { get; init; }
        }
        public sealed class TopSellingItemEntry {
            public string ProductName { get; init; } = string.Empty;
            public int TotalQuantity { get; init; }
            public decimal TotalRevenue { get; init; }
        }
        public sealed class DashboardSummaryData {
            public decimal TodaysSales { get; init; }
            public int ActiveOrdersCount { get; init; }
            public int CompletedOrdersTodayCount { get; init; }
            public int LowOrOutOfStockCount { get; init; }
            public List<DailySalesPoint> Last7DaysSales { get; init; } = new();
            public List<RecentActivityEntry> RecentActivity { get; init; } = new();
            public List<TopSellingItemEntry> TopSellingItems { get; init; } = new();
        }
        public static DashboardSummaryData FetchDashboardSummary(int lowStockThreshold = 10) {
            using var conn = GetConnection();
            conn.Open();
            // 1. Today's Sales (from order_history where final_status = 'COMPLETED' and completed today)
            decimal todaysSales = 0m;
            const string salesTodaySql = @"SELECT COALESCE(SUM(total_amount), 0)
                FROM order_history WHERE final_status = 'COMPLETED' AND DATE(completed_at) = CURDATE();";
            using (var cmd = new MySqlCommand(salesTodaySql, conn)) {
                todaysSales = Convert.ToDecimal(cmd.ExecuteScalar());
            }
            // 2. Active Orders in order_queue
            int activeOrdersCount = 0;
            const string activeQueueSql = "SELECT COUNT(*) FROM order_queue;";
            using (var cmd = new MySqlCommand(activeQueueSql, conn)) {
                activeOrdersCount = Convert.ToInt32(cmd.ExecuteScalar());
            }
            // 3. Completed Orders Today
            int completedTodayCount = 0;
            const string completedTodaySql = @"SELECT COUNT(*) FROM order_history
                WHERE final_status = 'COMPLETED' AND DATE(completed_at) = CURDATE();";
            using (var cmd = new MySqlCommand(completedTodaySql, conn)) {
                completedTodayCount = Convert.ToInt32(cmd.ExecuteScalar());
            }
            // 4. Low / Out-of-Stock Alerts
            int lowStockCount = 0;
            const string lowStockSql = @"SELECT COUNT(*) FROM products WHERE stock <= @threshold;";
            using (var cmd = new MySqlCommand(lowStockSql, conn)) {
                cmd.Parameters.AddWithValue("@threshold", lowStockThreshold);
                lowStockCount = Convert.ToInt32(cmd.ExecuteScalar());
            }
            // 5. Last 7 Days Sales Trend (including days with $0.00)
            var salesByDate = new Dictionary<DateTime, decimal>();
            DateTime startDay = DateTime.Today.AddDays(-6);
            for (int i = 0; i < 7; i++) {
                salesByDate[startDay.AddDays(i)] = 0m;
            }
            const string trendSql = @" SELECT DATE(completed_at) AS sale_day, COALESCE(SUM(total_amount), 0) AS day_total
                FROM order_history WHERE final_status = 'COMPLETED' AND DATE(completed_at) >= @startDate GROUP BY DATE(completed_at);";
            using (var cmd = new MySqlCommand(trendSql, conn)) {
                cmd.Parameters.AddWithValue("@startDate", startDay.ToString("yyyy-MM-dd"));
                using var reader = cmd.ExecuteReader();
                while (reader.Read()) {
                    DateTime day = reader.GetDateTime("sale_day").Date;
                    if (salesByDate.ContainsKey(day)) {
                        salesByDate[day] = reader.GetDecimal("day_total");
                    }
                }
            }
            var last7Days = new List<DailySalesPoint>();
            foreach (var kvp in salesByDate) {
                last7Days.Add(new DailySalesPoint {
                    Day = kvp.Key,
                    Label = kvp.Key.ToString("ddd"),
                    TotalSales = kvp.Value
                });
            }
            // 6. Recent Purchases / Order Activity Feed (combined latest from queue + history)
            var recentActivity = new List<RecentActivityEntry>();
            const string recentSql = @"SELECT * FROM (SELECT q.order_number, 'QUEUE' AS source_type, q.order_status AS status_label,
                COALESCE(SUM(qi.quantity), 0) AS item_qty, q.total_amount, q.created_at AS event_time
                FROM order_queue q LEFT JOIN order_queue_items qi ON qi.order_queue_id = q.id
                GROUP BY q.id, q.order_number, q.order_status, q.total_amount, q.created_at
                UNION ALL SELECT h.order_number, 'HISTORY' AS source_type, h.final_status AS status_label,
                COALESCE(SUM(hi.quantity), 0) AS item_qty, h.total_amount, h.completed_at AS event_time
                FROM order_history h LEFT JOIN order_history_items hi ON hi.order_history_id = h.id
                GROUP BY h.id, h.order_number, h.final_status, h.total_amount, h.completed_at) activity
                ORDER BY event_time DESC LIMIT 6;";
            using (var cmd = new MySqlCommand(recentSql, conn))
            using (var reader = cmd.ExecuteReader()) {
                while (reader.Read()) {
                    recentActivity.Add(new RecentActivityEntry {
                        OrderNumber = reader.GetString("order_number"),
                        Source = reader.GetString("source_type"),
                        Status = reader.GetString("status_label"),
                        ItemCount = Convert.ToInt32(reader.GetDecimal("item_qty")),
                        TotalAmount = reader.GetDecimal("total_amount"),
                        Timestamp = reader.GetDateTime("event_time")
                    });
                }
            }
            // 7. Top-Selling Items (all-time or last 7 days from completed order_history_items)
            var topItems = new List<TopSellingItemEntry>();
            const string topItemsSql = @"SELECT hi.product_name_snapshot, COALESCE(SUM(hi.quantity), 0) AS qty_sold,
                COALESCE(SUM(hi.line_total), 0) AS rev_total FROM order_history_items hi INNER JOIN order_history h
                ON h.id = hi.order_history_id WHERE h.final_status = 'COMPLETED' GROUP BY hi.product_name_snapshot
                ORDER BY qty_sold DESC, rev_total DESC LIMIT 5;";
            using (var cmd = new MySqlCommand(topItemsSql, conn))
            using (var reader = cmd.ExecuteReader()) {
                while (reader.Read()) {
                    topItems.Add(new TopSellingItemEntry {
                        ProductName = reader.GetString("product_name_snapshot"),
                        TotalQuantity = Convert.ToInt32(reader.GetDecimal("qty_sold")),
                        TotalRevenue = reader.GetDecimal("rev_total")
                    });
                }
            }
            return new DashboardSummaryData {
                TodaysSales = todaysSales,
                ActiveOrdersCount = activeOrdersCount,
                CompletedOrdersTodayCount = completedTodayCount,
                LowOrOutOfStockCount = lowStockCount,
                Last7DaysSales = last7Days,
                RecentActivity = recentActivity,
                TopSellingItems = topItems
            };
        }




    }
}