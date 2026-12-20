//private const string ConnectionString = "Server=localhost;Port=3306;Database=counterflow;Uid=root;Pwd=IMGODasdf1234_15;";
using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using ByteBite_Express.MySQLstatements;
using MySql.Data.MySqlClient;

namespace ByteBite_Express
{
    public static class DatabaseHelper
    {
        // Replace with your connection string / config helper
        private static string ConnectionString =>
            Environment.GetEnvironmentVariable("BYTEBITE_MYSQL_CONN")
            ?? "Server=localhost;Database=counterflow;Uid=root;Pwd=IMGODasdf1234_15;";

        private static MySqlConnection GetOpenConnection()
        {
            var conn = new MySqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        private static int RequireUserId()
        {
            if (AppState.ActiveUserId <= 0)
                throw new InvalidOperationException("No active manager account is logged in.");
            return AppState.ActiveUserId;
        }

        private static void AddUserId(MySqlCommand cmd, int userId)
        {
            cmd.Parameters.AddWithValue("@userId", userId);
        }
        // ------------------ AUTHENTICATION ---------------------
       

        public static string HashPasswordSha256(string plainPassword)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(plainPassword));
            return Convert.ToHexString(bytes).ToLowerInvariant();
        }

        public static int? AuthenticateManager(string email, string plainPassword)
        {
            string sql = SqlLoader.Load("Auth/AuthenticateManager.sql");
            //string passwordHash = HashPasswordSha256(plainPassword);
            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@email", email.Trim());
            cmd.Parameters.AddWithValue("@passwordHash", plainPassword);

            object? result = cmd.ExecuteScalar();
            if (result == null || result == DBNull.Value) return null;

            int userId = Convert.ToInt32(result);
            return userId > 0 ? userId : null;
        }

        public static (bool Success, int? UserId, string ErrorMessage) RegisterManagerAccount(
            string storeName,
            string email,
            string plainPassword)
        {
            string cleanStoreName = storeName.Trim();
            string cleanEmail = email.Trim();

            string checkSql = SqlLoader.Load("Auth/CheckEmailExists.sql");
            using var conn = GetOpenConnection();

            using (var checkCmd = new MySqlCommand(checkSql, conn))
            {
                checkCmd.Parameters.AddWithValue("@email", cleanEmail);
                long exists = Convert.ToInt64(checkCmd.ExecuteScalar() ?? 0L);
                if (exists > 0)
                    return (false, null, "An account with that email already exists.");
            }

            string insertSql = SqlLoader.Load("Auth/CreateManagerAccount.sql");
            //string passwordHash = HashPasswordSha256(plainPassword);

            using var insertCmd = new MySqlCommand(insertSql, conn);
            insertCmd.Parameters.AddWithValue("@storeName", cleanStoreName);
            insertCmd.Parameters.AddWithValue("@email", cleanEmail);
            insertCmd.Parameters.AddWithValue("@passwordHash", plainPassword);

            object? newId = insertCmd.ExecuteScalar();
            if (newId == null || newId == DBNull.Value)
                return (false, null, "Could not create account.");
            int userId = Convert.ToInt32(newId);
            return userId > 0 ? (true, userId, string.Empty): (false, null, "Could not create account.");
    }

    // ---------------- MODELS ----------------

    public sealed class CategoryRowData
        {
            public int Id { get; set; }
            public string CategoryName { get; set; } = string.Empty;
        }

        public sealed class ProductRowData
        {
            public int Id { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public int? CategoryId { get; set; }
            public string CategoryName { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int Stock { get; set; }
            public bool Available { get; set; }
            public bool show_item { get; set; }
            public string? ImagePath { get; set; }
        }

        public sealed class ProductEditData
        {
            public string ProductName { get; set; } = string.Empty;
            public int? CategoryId { get; set; }
            public decimal Price { get; set; }
            public int Stock { get; set; }
            public string? ImagePath { get; set; }
        }

        // ---------------- CATEGORIES ----------------
        public static List<CategoryRowData> FetchCategories()
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Categories/FetchCategoriesByUser.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            AddUserId(cmd, userId);

            var list = new List<CategoryRowData>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CategoryRowData
                {
                    Id = reader.GetInt32("id"),
                    CategoryName = reader.GetString("category_name")
                });
            }

            return list;
        }
        public static bool InsertCategory(string categoryName)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Categories/InsertCategory.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            AddUserId(cmd, userId);
            cmd.Parameters.AddWithValue("@category_name", categoryName);

            return cmd.ExecuteNonQuery() > 0;
        }

        public static List<CategoryRowData> FetchCategoriesOrderById()
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Categories/FetchCategoriesOrderById.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            AddUserId(cmd, userId);

            var list = new List<CategoryRowData>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new CategoryRowData
                {
                    Id = reader.GetInt32("id"),
                    CategoryName = reader.IsDBNull(reader.GetOrdinal("category_name"))
                        ? string.Empty
                        : reader.GetString("category_name")
                });
            }

            return list;
        }

        public static CategoryRowData? FetchCategoryById(int categoryId)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Categories/FetchCategoryById.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", categoryId);
            AddUserId(cmd, userId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new CategoryRowData
            {
                Id = reader.GetInt32("id"),
                CategoryName = reader.GetString("category_name")
            };
        }

        public static bool UpdateCategoryInDb(int categoryId, string categoryName)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Categories/UpdateCategoryInDb.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", categoryId);
            cmd.Parameters.AddWithValue("@category_name", categoryName);
            AddUserId(cmd, userId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool DeleteCategoryFromDb(int categoryId)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Categories/DeleteCategoryFromDb.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", categoryId);
            AddUserId(cmd, userId);

            return cmd.ExecuteNonQuery() > 0;
        }

        // ---------------- PRODUCTS ----------------

        public static List<ProductRowData> FetchProducts(int? categoryId = null)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Products/FetchProductsCore.sql").TrimEnd();

            // Replace placeholder or inject filter before ORDER BY
            if (categoryId.HasValue)
            {
                string filterClause = " AND p.category = @categoryId ";
                int orderIdx = sql.LastIndexOf("ORDER BY", StringComparison.OrdinalIgnoreCase);
                sql = orderIdx >= 0
                    ? sql.Insert(orderIdx, filterClause)
                    : sql + filterClause;
            }

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            AddUserId(cmd, userId);
            if (categoryId.HasValue)
            {
                cmd.Parameters.AddWithValue("@categoryId", categoryId.Value);
            }

            var list = new List<ProductRowData>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ProductRowData
                {
                    Id = reader.GetInt32("id"),
                    ProductName = reader.GetString("product_name"),
                    CategoryId = reader.IsDBNull(reader.GetOrdinal("category_id"))
                        ? null
                        : reader.GetInt32("category_id"),
                    CategoryName = reader.IsDBNull(reader.GetOrdinal("category_name"))
                        ? string.Empty
                        : reader.GetString("category_name"),
                    Price = reader.GetDecimal("price"),
                    Stock = reader.GetInt32("stock"),
                    Available = reader.GetBoolean("available"),
                    show_item = reader.GetBoolean("show_item"),
                    ImagePath = reader.IsDBNull(reader.GetOrdinal("image_path"))
                        ? null
                        : reader.GetString("image_path")
                });
            }

            return list;
        }

        public static ProductEditData? FetchProductForEdit(int productId)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Products/LoadProductForEdit.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", productId);
            AddUserId(cmd, userId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return null;

            return new ProductEditData
            {
                ProductName = reader.GetString("product_name"),
                CategoryId = reader.IsDBNull(reader.GetOrdinal("category"))
                    ? null
                    : reader.GetInt32("category"),
                Price = reader.GetDecimal("price"),
                Stock = reader.GetInt32("stock"),
                ImagePath = reader.IsDBNull(reader.GetOrdinal("image_path"))
                    ? null
                    : reader.GetString("image_path")
            };
        }

        public static bool UpdateAvailableInDb(int productId, bool available)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Products/UpdateAvailableInDb.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", productId);
            cmd.Parameters.AddWithValue("@available", available);
            AddUserId(cmd, userId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool UpdateShowItemInDb(int productId, bool showItem)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Products/UpdateShowItemInDb.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", productId);
            cmd.Parameters.AddWithValue("@show_item", showItem);
            AddUserId(cmd, userId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool RestockProduct(int productId)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Products/RestockProduct.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", productId);
            AddUserId(cmd, userId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool DeleteProduct(int productId)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Products/DeleteProduct.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", productId);
            AddUserId(cmd, userId);

            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool SaveProduct(
            int? productId,
            string productName,
            int? categoryId,
            decimal price,
            int stock,
            bool available,
            string? imagePath)
        {
            int userId = RequireUserId();
            bool isUpdate = productId.HasValue && productId.Value > 0;
            string sql = SqlLoader.Load(isUpdate
                ? "Products/SaveProduct_Update.sql"
                : "Products/SaveProduct_Insert.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);

            if (isUpdate)
            {
                cmd.Parameters.AddWithValue("@id", productId!.Value);
            }

            AddUserId(cmd, userId);
            cmd.Parameters.AddWithValue("@product_name", productName);
            cmd.Parameters.AddWithValue("@category", (object?)categoryId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@stock", stock);
            cmd.Parameters.AddWithValue("@available", available);
            cmd.Parameters.AddWithValue("@image_path", (object?)imagePath ?? DBNull.Value);

            return cmd.ExecuteNonQuery() > 0;
        }

        public static bool IsProductAvailable(int productId)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Products/IsProductAvailable.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", productId);
            AddUserId(cmd, userId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return false;

            bool available = reader.GetBoolean("available");
            int stock = reader.GetInt32("stock");
            return available && stock > 0;
        }

        // ---------------- ORDER QUEUE & HISTORY ----------------

        public sealed class OrderQueueItemData
        {
            public int Id { get; set; }
            public int OrderQueueId { get; set; }
            public int? ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
            public decimal LineTotal { get; set; }
        }

        public sealed class OrderQueueRowData
        {
            public int Id { get; set; }
            public string OrderNumber { get; set; } = string.Empty;
            public string? CustomerNote { get; set; }
            public string Status { get; set; } = string.Empty;
            public decimal TotalAmount { get; set; }
            public DateTime CreatedAt { get; set; }
            public List<OrderQueueItemData> Items { get; set; } = new();
        }

        public static List<OrderQueueRowData> FetchOrderQueue()
        {
            int userId = RequireUserId();
            string queueSql = SqlLoader.Load("OrderQueue/FetchOrderQueue.sql");
            string itemsSql = SqlLoader.Load("OrderQueue/FetchOrderQueueItems.sql");

            using var conn = GetOpenConnection();
            var orders = new List<OrderQueueRowData>();

            using (var cmd = new MySqlCommand(queueSql, conn))
            {
                AddUserId(cmd, userId);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    orders.Add(new OrderQueueRowData
                    {
                        Id = reader.GetInt32("id"),
                        OrderNumber = reader.GetString("order_number"),
                        CustomerNote = reader.IsDBNull(reader.GetOrdinal("customer_note"))
                            ? null
                            : reader.GetString("customer_note"),
                        Status = reader.IsDBNull(reader.GetOrdinal("order_status"))
                            ? string.Empty
                            : reader.GetString("order_status"),
                        TotalAmount = reader.IsDBNull(reader.GetOrdinal("total_amount"))
                            ? 0m
                            : reader.GetDecimal("total_amount"),
                        CreatedAt = reader.IsDBNull(reader.GetOrdinal("created_at"))
                            ? DateTime.MinValue
                            : reader.GetDateTime("created_at")
                    });
                }
            }

            foreach (var order in orders)
            {
                using var itemCmd = new MySqlCommand(itemsSql, conn);
                itemCmd.Parameters.AddWithValue("@orderQueueId", order.Id);

                using var itemReader = itemCmd.ExecuteReader();
                while (itemReader.Read())
                {
                    order.Items.Add(new OrderQueueItemData
                    {
                        Id = itemReader.GetInt32("id"),
                        OrderQueueId = itemReader.GetInt32("order_queue_id"),
                        ProductId = itemReader.IsDBNull(itemReader.GetOrdinal("product_id"))
                            ? null
                            : itemReader.GetInt32("product_id"),
                        ProductName = itemReader.IsDBNull(itemReader.GetOrdinal("product_name_snapshot"))
                            ? string.Empty
                            : itemReader.GetString("product_name_snapshot"),
                        UnitPrice = itemReader.IsDBNull(itemReader.GetOrdinal("unit_price"))
                            ? 0m
                            : itemReader.GetDecimal("unit_price"),
                        Quantity = itemReader.IsDBNull(itemReader.GetOrdinal("quantity"))
                            ? 0
                            : itemReader.GetInt32("quantity"),
                        LineTotal = itemReader.IsDBNull(itemReader.GetOrdinal("line_total"))
                            ? 0m
                            : itemReader.GetDecimal("line_total")
                    });
                }
            }

            return orders;
        }

        public sealed class OrderHistoryItemData
        {
            public int Id { get; set; }
            public int OrderHistoryId { get; set; }
            public int? ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public decimal UnitPrice { get; set; }
            public int Quantity { get; set; }
            public decimal LineTotal { get; set; }
        }

        public sealed class OrderHistoryRowData
        {
            public int Id { get; set; }
            public string OrderNumber { get; set; } = string.Empty;
            public string? CustomerNote { get; set; }
            public string FinalStatus { get; set; } = string.Empty;
            public decimal TotalAmount { get; set; }
            public DateTime OrderedAt { get; set; }
            public DateTime CompletedAt { get; set; }
            public List<OrderHistoryItemData> Items { get; set; } = new();
        }

        public static List<OrderHistoryRowData> FetchOrderHistory()
        {
            int userId = RequireUserId();
            string historySql = SqlLoader.Load("OrderHistory/FetchOrderHistory.sql");
            string itemsSql = SqlLoader.Load("OrderHistory/FetchOrderHistoryItems.sql");

            using var conn = GetOpenConnection();
            var orders = new List<OrderHistoryRowData>();

            using (var cmd = new MySqlCommand(historySql, conn))
            {
                AddUserId(cmd, userId);

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    orders.Add(new OrderHistoryRowData
                    {
                        Id = reader.GetInt32("id"),
                        OrderNumber = reader.GetString("order_number"),
                        CustomerNote = reader.IsDBNull(reader.GetOrdinal("customer_note"))? null: reader.GetString("customer_note"),
                        FinalStatus = reader.IsDBNull(reader.GetOrdinal("final_status"))? string.Empty: reader.GetString("final_status"),
                        TotalAmount = reader.IsDBNull(reader.GetOrdinal("total_amount"))? 0m: reader.GetDecimal("total_amount"),
                        OrderedAt = reader.IsDBNull(reader.GetOrdinal("ordered_at"))? DateTime.MinValue: reader.GetDateTime("ordered_at"),
                        CompletedAt = reader.IsDBNull(reader.GetOrdinal("completed_at"))? DateTime.MinValue: reader.GetDateTime("completed_at")
                    });
                }
            }

            foreach (var order in orders)
            {
                using var itemCmd = new MySqlCommand(itemsSql, conn);
                itemCmd.Parameters.AddWithValue("@orderHistoryId", order.Id);

                using var itemReader = itemCmd.ExecuteReader();
                while (itemReader.Read())
                {
                    order.Items.Add(new OrderHistoryItemData
                    {
                        Id = itemReader.GetInt32("id"),
                        OrderHistoryId = itemReader.GetInt32("order_history_id"),
                        ProductId = itemReader.IsDBNull(itemReader.GetOrdinal("product_id"))
                            ? null
                            : itemReader.GetInt32("product_id"),
                        ProductName = itemReader.IsDBNull(itemReader.GetOrdinal("product_name_snapshot"))
                            ? string.Empty
                            : itemReader.GetString("product_name_snapshot"),
                        UnitPrice = itemReader.IsDBNull(itemReader.GetOrdinal("unit_price"))
                            ? 0m
                            : itemReader.GetDecimal("unit_price"),
                        Quantity = itemReader.IsDBNull(itemReader.GetOrdinal("quantity"))
                            ? 0
                            : itemReader.GetInt32("quantity"),
                        LineTotal = itemReader.IsDBNull(itemReader.GetOrdinal("line_total"))
                            ? 0m
                            : itemReader.GetDecimal("line_total")
                    });
                }
            }
            return orders;
        }


        public static string SubmitOrderToQueue(string orderNumber, string? customerNote, List<(int ProductId, int Quantity)> items)
        {
            int userId = RequireUserId();

            string selectSql = SqlLoader.Load("OrderQueue/SubmitOrderToQueue_SelectProductForUpdate.sql");
            string insertOrderSql = SqlLoader.Load("OrderQueue/SubmitOrderToQueue_InsertOrder.sql");
            string insertItemSql = SqlLoader.Load("OrderQueue/SubmitOrderToQueue_InsertItem.sql");
            string deductStockSql = SqlLoader.Load("OrderQueue/SubmitOrderToQueue_DeductStock.sql");

            using var conn = GetOpenConnection();
            using var tx = conn.BeginTransaction();

            try
            {
                decimal totalAmount = 0m;
                var resolvedLines = new List<(int ProductId, string Name, decimal UnitPrice, int Qty, decimal LineTotal)>();

                foreach (var (productId, qty) in items)
                {
                    if (qty <= 0) continue;

                    using var selCmd = new MySqlCommand(selectSql, conn, tx);
                    selCmd.Parameters.AddWithValue("@id", productId);
                    AddUserId(selCmd, userId);

                    using var reader = selCmd.ExecuteReader();
                    if (!reader.Read())
                        throw new InvalidOperationException($"Product #{productId} not found for current account.");

                    string name = reader.GetString("product_name");
                    decimal unitPrice = reader.GetDecimal("price");
                    int stock = reader.GetInt32("stock");
                    bool available = reader.GetBoolean("available");
                    reader.Close();

                    if (!available || stock < qty)
                        throw new InvalidOperationException($"Insufficient stock for '{name}'.");

                    decimal lineTotal = unitPrice * qty;
                    totalAmount += lineTotal;
                    resolvedLines.Add((productId, name, unitPrice, qty, lineTotal));
                }

                using var orderCmd = new MySqlCommand(insertOrderSql, conn, tx);
                AddUserId(orderCmd, userId);
                orderCmd.Parameters.AddWithValue("@order_number", orderNumber);
                orderCmd.Parameters.AddWithValue("@customer_note", (object?)customerNote ?? DBNull.Value);
                orderCmd.Parameters.AddWithValue("@total_amount", totalAmount);

                long queueOrderId = Convert.ToInt64(orderCmd.ExecuteScalar()!);

                foreach (var line in resolvedLines)
                {
                    using var itemCmd = new MySqlCommand(insertItemSql, conn, tx);
                    itemCmd.Parameters.AddWithValue("@order_queue_id", queueOrderId);
                    itemCmd.Parameters.AddWithValue("@product_id", line.ProductId);
                    itemCmd.Parameters.AddWithValue("@product_name_snapshot", line.Name);
                    itemCmd.Parameters.AddWithValue("@unit_price", line.UnitPrice);
                    itemCmd.Parameters.AddWithValue("@quantity", line.Qty);
                    itemCmd.Parameters.AddWithValue("@line_total", line.LineTotal);
                    itemCmd.ExecuteNonQuery();

                    using var stockCmd = new MySqlCommand(deductStockSql, conn, tx);
                    stockCmd.Parameters.AddWithValue("@qty", line.Qty);
                    stockCmd.Parameters.AddWithValue("@id", line.ProductId);
                    AddUserId(stockCmd, userId);
                    stockCmd.ExecuteNonQuery();
                }

                tx.Commit();
                return orderNumber;
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static bool CompleteOrderToHistory(int queueId)
        {
            MoveQueueOrderToHistory(
                queueId,
                "OrderQueue/CompleteOrderToHistory_InsertHistory.sql",
                "OrderQueue/CompleteOrderToHistory_InsertHistoryItems.sql",
                "OrderQueue/CompleteOrderToHistory_DeleteQueue.sql");
            return true;
        }

        public static bool RemoveOrderFromQueue(int queueId)
        {
            MoveQueueOrderToHistory(
                queueId,
                "OrderQueue/RemoveOrderFromQueue_InsertHistory.sql",
                "OrderQueue/RemoveOrderFromQueue_InsertHistoryItems.sql",
                "OrderQueue/RemoveOrderFromQueue_DeleteQueue.sql");
            return true;
        }

        private static void MoveQueueOrderToHistory(int queueId, string insertHistoryFile, string insertItemsFile, string deleteQueueFile)
        {
            int userId = RequireUserId();

            string insertHistorySql = SqlLoader.Load(insertHistoryFile);
            string insertItemsSql = SqlLoader.Load(insertItemsFile);
            string deleteQueueSql = SqlLoader.Load(deleteQueueFile);

            using var conn = GetOpenConnection();
            using var tx = conn.BeginTransaction();

            try
            {
                using (var cmd1 = new MySqlCommand(insertHistorySql, conn, tx))
                {
                    cmd1.Parameters.AddWithValue("@queueId", queueId);
                    AddUserId(cmd1, userId);
                    int affected = cmd1.ExecuteNonQuery();
                    if (affected == 0)
                        throw new InvalidOperationException("Order not found in queue for current account.");
                }

                // Runs on the same connection/transaction so LAST_INSERT_ID() matches the inserted order_history row
                using (var cmd2 = new MySqlCommand(insertItemsSql, conn, tx))
                {
                    cmd2.Parameters.AddWithValue("@queueId", queueId);
                    AddUserId(cmd2, userId);
                    cmd2.ExecuteNonQuery();
                }

                using (var cmd3 = new MySqlCommand(deleteQueueSql, conn, tx))
                {
                    cmd3.Parameters.AddWithValue("@queueId", queueId);
                    AddUserId(cmd3, userId);
                    cmd3.ExecuteNonQuery();
                }

                tx.Commit();
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        public static bool DeleteOrderHistory(int historyId)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("OrderHistory/DeleteOrderHistory.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@historyId", historyId);
            AddUserId(cmd, userId);

            return cmd.ExecuteNonQuery() > 0;
        }

        // ---------------- DASHBOARD SCALARS ----------------

        public sealed class DailySalesPoint
        {
            private static readonly string[] CustomDayLabels =
            {"Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"};
            public DateTime SaleDay { get; set; }
            public decimal DayTotal { get; set; }
            public decimal TotalSales => DayTotal;
            public string Label => SaleDay == DateTime.MinValue
                ? string.Empty
                : CustomDayLabels[(int)SaleDay.DayOfWeek];
        }

        public sealed class RecentActivityEntry
        {
            public string OrderNumber { get; set; } = string.Empty;
            public string SourceType { get; set; } = string.Empty;
            public string Status { get; set; } = string.Empty;
            public int ItemCount { get; set; }
            public decimal TotalAmount { get; set; }
            public DateTime Timestamp { get; set; }
        }

        public sealed class TopSellingItemEntry
        {
            public string ProductName { get; set; } = string.Empty;
            public int TotalQuantity { get; set; }
            public decimal TotalRevenue { get; set; }
        }

        public sealed class DashboardSummaryData
        {
            public decimal TodaysSales { get; set; }
            public int ActiveOrdersCount { get; set; }
            public int CompletedOrdersTodayCount { get; set; }
            public int LowOrOutOfStockCount { get; set; }
            public List<DailySalesPoint> Last7DaysSales { get; set; } = new();
            public List<RecentActivityEntry> RecentActivity { get; set; } = new();
            public List<TopSellingItemEntry> TopSellingItems { get; set; } = new();
        }

        public static DashboardSummaryData FetchDashboardSummary(int lowStockThreshold = 5)
        {
            int userId = RequireUserId();

            string todaysSalesSql = SqlLoader.Load("Dashboard/Dashboard_TodaysSales.sql");
            string activeOrdersSql = SqlLoader.Load("Dashboard/Dashboard_ActiveOrders.sql");
            string completedTodaySql = SqlLoader.Load("Dashboard/Dashboard_CompletedToday.sql");
            string lowStockSql = SqlLoader.Load("Dashboard/Dashboard_LowStock.sql");
            string last7DaysSql = SqlLoader.Load("Dashboard/Dashboard_Last7DaysTrend.sql");
            string recentActivitySql = SqlLoader.Load("Dashboard/Dashboard_RecentActivity.sql");
            string topSellingSql = SqlLoader.Load("Dashboard/Dashboard_TopSellingItems.sql");

            using var conn = GetOpenConnection();

            var summary = new DashboardSummaryData
            {
                TodaysSales = ExecuteScalarDecimal(conn, todaysSalesSql, userId),
                ActiveOrdersCount = ExecuteScalarInt(conn, activeOrdersSql, userId),
                CompletedOrdersTodayCount = ExecuteScalarInt(conn, completedTodaySql, userId)
            };

            // Low / out of stock count
            using (var lowCmd = new MySqlCommand(lowStockSql, conn))
            {
                AddUserId(lowCmd, userId);
                lowCmd.Parameters.AddWithValue("@threshold", lowStockThreshold);
                object? val = lowCmd.ExecuteScalar();
                summary.LowOrOutOfStockCount = val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
            }

            // Last 7 days trend (includes today + prior 6 days = 7 days total)
            DateTime startDate = DateTime.Today.AddDays(-6);
            using (var trendCmd = new MySqlCommand(last7DaysSql, conn))
            {
                AddUserId(trendCmd, userId);
                trendCmd.Parameters.AddWithValue("@startDate", startDate.Date);

                using var reader = trendCmd.ExecuteReader();
                while (reader.Read())
                {
                    summary.Last7DaysSales.Add(new DailySalesPoint
                    {
                        SaleDay = reader.GetDateTime("sale_day"),
                        DayTotal = reader.IsDBNull(reader.GetOrdinal("day_total")) ? 0m : reader.GetDecimal("day_total")
                    });
                }
            }

            // Recent activity (up to 6 rows)
            using (var actCmd = new MySqlCommand(recentActivitySql, conn))
            {
                AddUserId(actCmd, userId);

                using var reader = actCmd.ExecuteReader();
                while (reader.Read())
                {
                    summary.RecentActivity.Add(new RecentActivityEntry
                    {
                        OrderNumber = reader.GetString("order_number"),
                        SourceType = reader.GetString("source_type"),
                        Status = reader.GetString("status_label"),
                        ItemCount = reader.IsDBNull(reader.GetOrdinal("item_qty")) ? 0 : reader.GetInt32("item_qty"),
                        TotalAmount = reader.IsDBNull(reader.GetOrdinal("total_amount")) ? 0m : reader.GetDecimal("total_amount"),
                        Timestamp = reader.IsDBNull(reader.GetOrdinal("event_time")) ? DateTime.MinValue : reader.GetDateTime("event_time")
                    });
                }
            }

            // Top selling items (up to 5 rows)
            using (var topCmd = new MySqlCommand(topSellingSql, conn))
            {
                AddUserId(topCmd, userId);

                using var reader = topCmd.ExecuteReader();
                while (reader.Read())
                {
                    summary.TopSellingItems.Add(new TopSellingItemEntry
                    {
                        ProductName = reader.GetString("product_name_snapshot"),
                        TotalQuantity = reader.IsDBNull(reader.GetOrdinal("qty_sold")) ? 0 : reader.GetInt32("qty_sold"),
                        TotalRevenue = reader.IsDBNull(reader.GetOrdinal("rev_total")) ? 0m : reader.GetDecimal("rev_total")
                    });
                }
            }

            return summary;
        }

        private static decimal ExecuteScalarDecimal(MySqlConnection conn, string sql, int userId)
        {
            using var cmd = new MySqlCommand(sql, conn);
            AddUserId(cmd, userId);
            object? val = cmd.ExecuteScalar();
            return val == null || val == DBNull.Value ? 0m : Convert.ToDecimal(val);
        }

        private static int ExecuteScalarInt(MySqlConnection conn, string sql, int userId)
        {
            using var cmd = new MySqlCommand(sql, conn);
            AddUserId(cmd, userId);
            object? val = cmd.ExecuteScalar();
            return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
        }


        public static decimal GetTodaysSales()
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Dashboard/Dashboard_TodaysSales.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            AddUserId(cmd, userId);

            object? val = cmd.ExecuteScalar();
            return val == null || val == DBNull.Value ? 0m : Convert.ToDecimal(val);
        }

        public static int GetActiveOrdersCount()
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Dashboard/Dashboard_ActiveOrders.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            AddUserId(cmd, userId);

            object? val = cmd.ExecuteScalar();
            return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
        }

        public static int GetCompletedTodayCount()
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Dashboard/Dashboard_CompletedToday.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            AddUserId(cmd, userId);

            object? val = cmd.ExecuteScalar();
            return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
        }

        public static int GetLowStockCount(int threshold = 5)
        {
            int userId = RequireUserId();
            string sql = SqlLoader.Load("Dashboard/Dashboard_LowStock.sql");

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            AddUserId(cmd, userId);
            cmd.Parameters.AddWithValue("@threshold", threshold);

            object? val = cmd.ExecuteScalar();
            return val == null || val == DBNull.Value ? 0 : Convert.ToInt32(val);
        }
        public static List<DailySalesPoint> FetchLast7DaysSales(DateTime? anchorDay = null)
        {
            int userId = RequireUserId();
            DateTime endDay = (anchorDay ?? DateTime.Today).Date;
            DateTime startDay = endDay.AddDays(-6);

            string sql = SqlLoader.Load("Dashboard/Dashboard_Last7DaysTrend.sql");
            var rawPoints = new List<DailySalesPoint>();

            using var conn = GetOpenConnection();
            using var cmd = new MySqlCommand(sql, conn);
            AddUserId(cmd, userId);
            cmd.Parameters.AddWithValue("@startDate", startDay);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                rawPoints.Add(new DailySalesPoint
                {
                    SaleDay = reader.IsDBNull(reader.GetOrdinal("sale_day"))
                        ? DateTime.MinValue
                        : reader.GetDateTime("sale_day"),
                    DayTotal = reader.IsDBNull(reader.GetOrdinal("day_total"))
                        ? 0m
                        : reader.GetDecimal("day_total")
                });
            }

            return BuildLast7DaysTrend(rawPoints, endDay);
        }
        public static List<DailySalesPoint> BuildLast7DaysTrend(IEnumerable<DailySalesPoint> dbRows, DateTime? anchorDay = null)
        {
            // Pass DateTime.Today by default; pass a specific Tuesday if testing a fixed date
            DateTime endDay = (anchorDay ?? DateTime.Today).Date;
            DateTime startDay = endDay.AddDays(-6);

            var totalsByDay = dbRows
                .GroupBy(r => r.SaleDay.Date)
                .ToDictionary(g => g.Key, g => g.Sum(r => r.DayTotal));

            var result = new List<DailySalesPoint>(7);
            for (int offset = 0; offset < 7; offset++)
            {
                DateTime currentDay = startDay.AddDays(offset);
                totalsByDay.TryGetValue(currentDay, out decimal dayTotal);

                result.Add(new DailySalesPoint
                {
                    SaleDay = currentDay,
                    DayTotal = dayTotal
                });
            }

            return result;
        }
    }
}