using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ByteBite_Express;
using ByteBite_Express.Class.CustomComponent;

namespace ByteBite_Express
{
    public class OrderQueuePanel : Panel
    {
        private enum OrderSortOption
        {
            Date,
            NumberOfItems,
            Price
        }

        private Form? MainWindow;
        private TableLayoutPanel? MainPanel;
        private TableLayoutPanel? SubHeader;
        private ComboBox? sortOptionBox;
        private CustomFlowPanel? ItemListContainer;
        private TableLayoutPanel? mainTable;
        private TableLayoutPanel? subMainHeaderTable;

        public OrderQueuePanel(Form mainWindow, TableLayoutPanel mainPanel, TableLayoutPanel subHeader)
        {
            MainWindow = mainWindow;
            MainPanel = mainPanel;
            SubHeader = subHeader;
            Dock = DockStyle.Fill;

            // HEADER PANEL =======================================================================
            var headerTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Margin = new Padding(8, 4, 8, 4),
            };
            headerTable.RowStyles.Clear();
            headerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerTable.ColumnStyles.Clear();
            headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            SubHeader?.Controls.Add(headerTable, 1, 0);

            var sortGroupTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                Margin = new Padding(0, 0, 8, 0),
            };
            sortGroupTable.RowStyles.Clear();
            sortGroupTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            sortGroupTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            sortGroupTable.ColumnStyles.Clear();
            sortGroupTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerTable.Controls.Add(sortGroupTable, 0, 0);

            var sortLabel = new Label
            {
                Text = "Sort By:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(43, 27, 18),
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
                Margin = Padding.Empty,
            };
            sortGroupTable.Controls.Add(sortLabel, 0, 0);

            sortOptionBox = new ComboBox
            {
                Dock = DockStyle.Top,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 27, 18),
                BackColor = Color.FromArgb(250, 246, 238),
                FlatStyle = FlatStyle.Flat,
                Margin = Padding.Empty,
            };
            sortOptionBox.Items.AddRange(new object[]
            {
                "Date",
                "Number of Items",
                "Price"
            });
            sortOptionBox.SelectedIndex = 0;
            sortOptionBox.SelectedIndexChanged += (_, _) => LoadOrders();
            sortGroupTable.Controls.Add(sortOptionBox, 0, 1);

            var refreshButton = new CustomButton
            {
                Text = "Refresh",
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 4, 0, 4),
                BorderRadius = 10,
                BackColor = Color.FromArgb(126, 59, 40),
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
            };
            refreshButton.Click += (_, _) => LoadOrders();
            headerTable.Controls.Add(refreshButton, 1, 0);

            // MAIN PANEL =======================================================================
            mainTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                BackColor = Color.WhiteSmoke,
            };
            mainTable.Paint += border_Paint;
            mainTable.RowStyles.Clear();
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));
            if (MainPanel != null)
                Debug.WriteLine(MainPanel.RowCount, " - Order Queue 44");
            Controls.Add(mainTable);

            var headerTitle = new Label
            {
                Text = "Active Order Queue",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(43, 27, 18),
                Font = new Font("Bahnschrift SemiCondensed", 15F, FontStyle.Bold),
                Margin = new Padding(15, 5, 15, 5),
            };
            mainTable.Controls.Add(headerTitle, 0, 0);

            subMainHeaderTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 5,
                BackColor = Color.FromArgb(245, 238, 224),
                Padding = new Padding(3),
            };
            subMainHeaderTable.Paint += borderOnTopAndBottom_Paint;
            subMainHeaderTable.RowStyles.Clear();
            subMainHeaderTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            subMainHeaderTable.ColumnStyles.Clear();
            subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
            mainTable.Controls.Add(subMainHeaderTable, 0, 1);

            subMainHeaderTable.Controls.Add(CreateColumnHeader("Order ID", 11F), 0, 0);
            subMainHeaderTable.Controls.Add(CreateColumnHeader("Date & Time", 10F), 1, 0);
            subMainHeaderTable.Controls.Add(CreateColumnHeader("Items", 10F), 2, 0);
            subMainHeaderTable.Controls.Add(CreateColumnHeader("Total", 10F), 3, 0);
            subMainHeaderTable.Controls.Add(CreateColumnHeader("Actions", 10F), 4, 0);

            ItemListContainer = new CustomFlowPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
            };
            ItemListContainer.SizeChanged += (_, _) => CustomFunction.UpdateRowWidths(ItemListContainer);
            mainTable.Controls.Add(ItemListContainer, 0, 2);

            LoadOrders();
        }

        private static Label CreateColumnHeader(string text, float fontSize)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = Color.FromArgb(43, 27, 18),
                Font = new Font("Bahnschrift SemiCondensed", fontSize, FontStyle.Bold),
            };
        }

        private OrderSortOption GetSelectedSortOption()
        {
            return sortOptionBox?.SelectedIndex switch
            {
                1 => OrderSortOption.NumberOfItems,
                2 => OrderSortOption.Price,
                _ => OrderSortOption.Date
            };
        }

        private static int GetTotalItemCount(DatabaseHelper.OrderQueueRowData order)
        {
            return order.Items?.Sum(i => i.Quantity) ?? 0;
        }

        public void LoadOrders()
        {
            if (ItemListContainer == null) return;

            ItemListContainer.SuspendLayout();
            ItemListContainer.Controls.Clear();

            try
            {
                IEnumerable<DatabaseHelper.OrderQueueRowData> orders = DatabaseHelper.FetchOrderQueue();

                orders = GetSelectedSortOption() switch
                {
                    OrderSortOption.NumberOfItems => orders.OrderByDescending(GetTotalItemCount).ThenByDescending(o => o.CreatedAt),
                    OrderSortOption.Price => orders.OrderByDescending(o => o.TotalAmount).ThenByDescending(o => o.CreatedAt),
                    _ => orders.OrderByDescending(o => o.CreatedAt)
                };

                foreach (var order in orders)
                {
                    ItemListContainer.Controls.Add(CreateOrderRow(order));
                }

                CustomFunction.UpdateRowWidths(ItemListContainer);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load order queue: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ItemListContainer.ResumeLayout();
            }
        }

        private Panel CreateOrderRow(DatabaseHelper.OrderQueueRowData order)
        {
            int rowWidth = Math.Max(300, (ItemListContainer?.ClientSize.Width ?? 400) - 30);
            int totalItems = GetTotalItemCount(order);

            var rowPanel = new Panel
            {
                Width = rowWidth,
                Height = 52,
                BackColor = Color.FromArgb(250, 250, 250),
            };

            var table = new TableLayoutPanel
            {
                RowCount = 1,
                ColumnCount = 5,
                Dock = DockStyle.Fill,
            };
            table.RowStyles.Clear();
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            table.ColumnStyles.Clear();
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
            rowPanel.Controls.Add(table);

            // Col 0: Order ID
            var orderIdLabel = new Label
            {
                Text = order.OrderNumber,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 27, 18),
                AutoEllipsis = true,
            };
            table.Controls.Add(orderIdLabel, 0, 0);

            // Col 1: Date & Time
            var dateLabel = new Label
            {
                Text = order.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F),
                ForeColor = Color.FromArgb(43, 27, 18),
                AutoEllipsis = true,
            };
            table.Controls.Add(dateLabel, 1, 0);

            // Col 2: Number of Items only
            var itemsCountLabel = new Label
            {
                Text = totalItems == 1 ? "1 item" : $"{totalItems} items",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 27, 18),
            };
            table.Controls.Add(itemsCountLabel, 2, 0);

            // Col 3: Total (PHP with commas)
            var totalLabel = new Label
            {
                Text = $"{order.TotalAmount.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 27, 18),
            };
            table.Controls.Add(totalLabel, 3, 0);

            // Col 4: Actions
            var actionsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 3,
                Padding = new Padding(4, 8, 4, 8),
            };
            actionsPanel.RowStyles.Clear();
            actionsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            actionsPanel.ColumnStyles.Clear();
            actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
            table.Controls.Add(actionsPanel, 4, 0);

            var btnDetails = new CustomButton
            {
                Text = "Details",
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 0, 2, 0),
                BackColor = Color.FromArgb(217, 155, 130),
                ForeColor = Color.FromArgb(43, 27, 18),
                BorderRadius = 8,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
            };
            btnDetails.Click += (_, _) => OpenOrderDetails(order);
            actionsPanel.Controls.Add(btnDetails, 0, 0);

            var btnComplete = new CustomButton
            {
                Text = "Complete",
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 0, 2, 0),
                BackColor = Color.FromArgb(65, 125, 95),
                ForeColor = Color.White,
                BorderRadius = 8,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
            };
            btnComplete.Click += (_, _) =>
            {
                try
                {
                    if (DatabaseHelper.CompleteOrderToHistory(order.Id))
                    {
                        LoadOrders();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to complete order: {ex.Message}", "Order Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            actionsPanel.Controls.Add(btnComplete, 1, 0);

            var btnRemove = new CustomButton
            {
                Text = "Remove",
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 0, 2, 0),
                BackColor = Color.FromArgb(190, 58, 58),
                ForeColor = Color.White,
                BorderRadius = 8,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
            };
            btnRemove.Click += (_, _) =>
            {
                try
                {
                    if (DatabaseHelper.RemoveOrderFromQueue(order.Id))
                    {
                        LoadOrders();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to remove order: {ex.Message}", "Order Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            actionsPanel.Controls.Add(btnRemove, 2, 0);

            return rowPanel;
        }

        private void OpenOrderDetails(DatabaseHelper.OrderQueueRowData order)
        {
            using var detailsForm = new OrderDetailsForm(order);
            detailsForm.ShowDialog(MainWindow ?? FindForm());
        }

        private void border_Paint(object? sender, PaintEventArgs e)
        {
            if (mainTable == null) return;
            int w = mainTable.ClientSize.Width - 2;
            int h = mainTable.ClientSize.Height - 2;
            if (w <= 0 || h <= 0) return;

            using var borderPen = new Pen(Color.FromArgb(222, 212, 198), 2F)
            {
                Alignment = System.Drawing.Drawing2D.PenAlignment.Inset
            };
            e.Graphics.DrawRectangle(borderPen, 1, 1, w, h);
        }

        private void borderOnTopAndBottom_Paint(object? sender, PaintEventArgs e)
        {
            if (subMainHeaderTable == null) return;
            int w = subMainHeaderTable.ClientSize.Width;
            int h = subMainHeaderTable.ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            using var borderPen = new Pen(Color.FromArgb(222, 212, 198), 2F)
            {
                Alignment = System.Drawing.Drawing2D.PenAlignment.Inset
            };
            e.Graphics.DrawLine(borderPen, 0, 1, w, 1);
            e.Graphics.DrawLine(borderPen, 0, h - 1, w, h - 1);
        }
    }
}