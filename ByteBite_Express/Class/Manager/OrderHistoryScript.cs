using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ByteBite_Express.Class.CustomComponent;

namespace ByteBite_Express
{
    public class OrderHistoryPanel : Panel
    {
        private enum HistoryViewOption
        {
            Date,
            NumberOfItems,
            Price,
            Cancelled,
            Completed
        }

        private Form? MainWindow;
        private TableLayoutPanel? MainPanel;
        private TableLayoutPanel? SubHeader;
        private ComboBox? historyOptionBox;
        private CustomFlowPanel? ItemListContainer;
        private TableLayoutPanel? mainTable;
        private TableLayoutPanel? subMainHeaderTable;

        public OrderHistoryPanel(Form mainWindow, TableLayoutPanel mainPanel, TableLayoutPanel subHeader)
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
            headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
            headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            SubHeader?.Controls.Add(headerTable, 1, 0);

            var subHeaderTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                Margin = new Padding(0, 0, 8, 0),
            };
            subHeaderTable.RowStyles.Clear();
            subHeaderTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
            subHeaderTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            subHeaderTable.ColumnStyles.Clear();
            subHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            headerTable.Controls.Add(subHeaderTable, 0, 0);

            var optionLabel = new Label
            {
                Text = "Filter / Sort By:",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = Color.FromArgb(43, 27, 18),
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
                Margin = Padding.Empty,
            };
            subHeaderTable.Controls.Add(optionLabel, 0, 0);

            historyOptionBox = new ComboBox
            {
                Dock = DockStyle.Top,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 27, 18),
                BackColor = Color.FromArgb(250, 246, 238),
                FlatStyle = FlatStyle.Flat,
                Margin = Padding.Empty,
            };
            historyOptionBox.Items.AddRange(new object[]
            {
                "Date",
                "Number of Items",
                "Price",
                "Cancelled",
                "Completed"
            });
            historyOptionBox.SelectedIndex = 0;
            historyOptionBox.SelectedIndexChanged += (_, _) => LoadHistory();
            subHeaderTable.Controls.Add(historyOptionBox, 0, 1);

            var refreshBtn = new CustomButton
            {
                Text = "Refresh History",
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 4, 0, 4),
                BorderRadius = 10,
                BackColor = Color.FromArgb(126, 59, 40),
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
            };
            refreshBtn.Click += (_, _) => LoadHistory();
            headerTable.Controls.Add(refreshBtn, 1, 0);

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
            Controls.Add(mainTable);

            var headerTitle = new Label
            {
                Text = "Order History & Records",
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
                ColumnCount = 6,
                BackColor = Color.FromArgb(245, 238, 224),
                Padding = new Padding(3),
            };
            subMainHeaderTable.Paint += borderOnTopAndBottom_Paint;
            subMainHeaderTable.RowStyles.Clear();
            subMainHeaderTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            subMainHeaderTable.ColumnStyles.Clear();
            subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            mainTable.Controls.Add(subMainHeaderTable, 0, 1);

            subMainHeaderTable.Controls.Add(CreateColumnHeader("Order ID", 11F), 0, 0);
            subMainHeaderTable.Controls.Add(CreateColumnHeader("Date & Time", 10F), 1, 0);
            subMainHeaderTable.Controls.Add(CreateColumnHeader("Items", 10F), 2, 0);
            subMainHeaderTable.Controls.Add(CreateColumnHeader("Status", 10F), 3, 0);
            subMainHeaderTable.Controls.Add(CreateColumnHeader("Total", 10F), 4, 0);
            subMainHeaderTable.Controls.Add(CreateColumnHeader("Actions", 10F), 5, 0);

            ItemListContainer = new CustomFlowPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
            };
            ItemListContainer.SizeChanged += (_, _) => CustomFunction.UpdateRowWidths(ItemListContainer);
            mainTable.Controls.Add(ItemListContainer, 0, 2);

            LoadHistory();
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

        private HistoryViewOption GetSelectedOption()
        {
            return historyOptionBox?.SelectedIndex switch
            {
                1 => HistoryViewOption.NumberOfItems,
                2 => HistoryViewOption.Price,
                3 => HistoryViewOption.Cancelled,
                4 => HistoryViewOption.Completed,
                _ => HistoryViewOption.Date
            };
        }

        private static int GetTotalItemCount(DatabaseHelper.OrderHistoryRowData order)
        {
            return order.Items?.Sum(i => i.Quantity) ?? 0;
        }

        public void LoadHistory()
        {
            if (ItemListContainer == null) return;

            ItemListContainer.SuspendLayout();
            ItemListContainer.Controls.Clear();

            try
            {
                IEnumerable<DatabaseHelper.OrderHistoryRowData> orders = DatabaseHelper.FetchOrderHistory();
                HistoryViewOption option = GetSelectedOption();

                orders = option switch
                {
                    HistoryViewOption.Cancelled => orders
                        .Where(o => string.Equals(o.FinalStatus, "CANCELLED", StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(o => o.CompletedAt),

                    HistoryViewOption.Completed => orders
                        .Where(o => string.Equals(o.FinalStatus, "COMPLETED", StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(o => o.CompletedAt),

                    HistoryViewOption.NumberOfItems => orders
                        .OrderByDescending(GetTotalItemCount)
                        .ThenByDescending(o => o.CompletedAt),

                    HistoryViewOption.Price => orders
                        .OrderByDescending(o => o.TotalAmount)
                        .ThenByDescending(o => o.CompletedAt),

                    _ => orders.OrderByDescending(o => o.CompletedAt)
                };

                foreach (var order in orders)
                {
                    ItemListContainer.Controls.Add(CreateHistoryRow(order));
                }

                CustomFunction.UpdateRowWidths(ItemListContainer);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load order history: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ItemListContainer.ResumeLayout();
            }
        }

        private Panel CreateHistoryRow(DatabaseHelper.OrderHistoryRowData order)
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
                ColumnCount = 6,
                Dock = DockStyle.Fill,
            };
            table.RowStyles.Clear();
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            table.ColumnStyles.Clear();
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 16F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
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
                Text = order.CompletedAt.ToString("yyyy-MM-dd HH:mm"),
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

            // Col 3: Status
            bool isCancelled = string.Equals(order.FinalStatus, "CANCELLED", StringComparison.OrdinalIgnoreCase);
            var statusLabel = new Label
            {
                Text = order.FinalStatus,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = isCancelled ? Color.FromArgb(190, 58, 58) : Color.FromArgb(65, 125, 95),
            };
            table.Controls.Add(statusLabel, 3, 0);

            // Col 4: Total (PHP)
            var totalLabel = new Label
            {
                Text = $"{order.TotalAmount.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 27, 18),
            };
            table.Controls.Add(totalLabel, 4, 0);

            // Col 5: Actions (Details & Delete)
            var actionsPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Padding = new Padding(4, 8, 4, 8),
            };
            actionsPanel.RowStyles.Clear();
            actionsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            actionsPanel.ColumnStyles.Clear();
            actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            table.Controls.Add(actionsPanel, 5, 0);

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
            btnDetails.Click += (_, _) =>
            {
                using var detailsForm = new OrderHistoryDetailsForm(order);
                detailsForm.ShowDialog(MainWindow ?? FindForm());
            };
            actionsPanel.Controls.Add(btnDetails, 0, 0);

            var btnDelete = new CustomButton
            {
                Text = "Delete",
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 0, 2, 0),
                BackColor = Color.FromArgb(190, 58, 58),
                ForeColor = Color.White,
                BorderRadius = 8,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
            };
            btnDelete.Click += (_, _) =>
            {
                try
                {
                    if (DatabaseHelper.DeleteOrderHistory(order.Id))
                    {
                        LoadHistory();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to delete history record: {ex.Message}", "Delete Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            actionsPanel.Controls.Add(btnDelete, 1, 0);

            return rowPanel;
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