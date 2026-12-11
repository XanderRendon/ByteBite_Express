using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ByteBite_Express;

public class OrderHistoryPanel : Panel {
    private Form? MainWindow;
    private TableLayoutPanel? MainPanel;
    private TableLayoutPanel? SubHeader;
    private CustomFlowPanel? ItemListContainer;
    public OrderHistoryPanel(Form mainWindow, TableLayoutPanel mainPanel, TableLayoutPanel subHeader) {
        MainWindow = mainWindow;
        MainPanel = mainPanel;
        SubHeader = subHeader;
        Dock = DockStyle.Fill;

        // HEADER PANEL =======================================================================
        var headerTable = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
        };
        headerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        SubHeader?.Controls.Add(headerTable, 1, 0);

        var summaryLabel = new Label {
            Text = "Order History",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(43, 27, 18),
        };
        headerTable.Controls.Add(summaryLabel, 0, 0);

        var refreshBtn = new Button {
            Text = "Refresh History",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(217, 155, 130),
            ForeColor = Color.FromArgb(43, 27, 18),
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
        };
        refreshBtn.FlatAppearance.BorderSize = 0;
        refreshBtn.Click += (_, _) => LoadHistory();
        headerTable.Controls.Add(refreshBtn, 1, 0);

        // MAIN PANEL =======================================================================
        var mainTable = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            BackColor = Color.Black,
        };
        mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
        mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
        Controls.Add(mainTable);

        var subMainHeaderTable = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 5,
            BackColor = Color.Red,
        };
        subMainHeaderTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        mainTable.Controls.Add(subMainHeaderTable, 0, 0);

        var label1 = new Label { Text = "Order ID", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
        subMainHeaderTable.Controls.Add(label1, 0, 0);

        var label2 = new Label { Text = "Date &Time", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
        subMainHeaderTable.Controls.Add(label2, 1, 0);

        var label3 = new Label { Text = "Items", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
        subMainHeaderTable.Controls.Add(label3, 2, 0);

        var label4 = new Label { Text = "Total", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
        subMainHeaderTable.Controls.Add(label4, 3, 0);

        var label5 = new Label { Text = "Actions", Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter };
        subMainHeaderTable.Controls.Add(label5, 4, 0);

        ItemListContainer = new CustomFlowPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
        };
        ItemListContainer.SizeChanged += (_, _) => CustomFunction.UpdateRowWidths(ItemListContainer);
        mainTable.Controls.Add(ItemListContainer, 0, 1);

        LoadHistory();
    }

    public void LoadHistory() {
        if (ItemListContainer == null) return;
        ItemListContainer.SuspendLayout();
        ItemListContainer.Controls.Clear();
        try {
            var orders = DatabaseHelper.FetchOrderHistory();
            foreach (var order in orders) {
                ItemListContainer.Controls.Add(CreateHistoryRow(order));
            }
            CustomFunction.UpdateRowWidths(ItemListContainer);
        }
        catch (Exception ex) {
            MessageBox.Show($"Failed to load order history: {ex.Message}", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally {
            ItemListContainer.ResumeLayout();
        }
    }

    private Panel CreateHistoryRow(DatabaseHelper.OrderHistoryRowData order)
    {
        int rowWidth = Math.Max(300, (ItemListContainer?.ClientSize.Width ?? 400) - 30);

        string itemsSummary = string.Join(", ",
            order.Items.Select(i => $"{i.ProductName} x{i.Quantity}"));
        if (!string.IsNullOrWhiteSpace(order.CustomerNote))
        {
            itemsSummary = string.IsNullOrWhiteSpace(itemsSummary)
                ? $"Note: {order.CustomerNote}"
                : $"{itemsSummary} | Note: {order.CustomerNote}";
        }

        int rowHeight = string.IsNullOrWhiteSpace(order.CustomerNote) ? 54 : 68;

        var rowPanel = new Panel
        {
            Width = rowWidth,
            Height = rowHeight,
            Margin = new Padding(0, 0, 0, 6),
            Padding = new Padding(4),
            BackColor = Color.FromArgb(200, 200, 200),
        };

        var table = new TableLayoutPanel
        {
            RowCount = 1,
            ColumnCount = 6,
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(245, 238, 224),
        };
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
        rowPanel.Controls.Add(table);

        // Col 0: Order ID
        var orderIdLabel = new Label
        {
            Text = order.OrderNumber,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(43, 27, 18),
            AutoEllipsis = true,
        };
        table.Controls.Add(orderIdLabel, 0, 0);

        // Col 1: Date & Time (Completed timestamp)
        var dateLabel = new Label
        {
            Text = order.CompletedAt.ToString("yyyy-MM-dd HH:mm"),
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 9F),
            ForeColor = Color.FromArgb(43, 27, 18),
            AutoEllipsis = true,
        };
        table.Controls.Add(dateLabel, 1, 0);

        // Col 2: Items (and customer comment)
        var itemsLabel = new Label
        {
            Text = itemsSummary,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(4, 2, 4, 2),
            Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
            ForeColor = Color.FromArgb(43, 27, 18),
            AutoEllipsis = true,
        };
        table.Controls.Add(itemsLabel, 2, 0);

        // Col 3: Status
        bool isCancelled = string.Equals(order.FinalStatus, "CANCELLED", StringComparison.OrdinalIgnoreCase);
        var statusLabel = new Label
        {
            Text = order.FinalStatus,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
            ForeColor = isCancelled ? Color.FromArgb(190, 58, 58) : Color.FromArgb(65, 125, 95),
        };
        table.Controls.Add(statusLabel, 3, 0);

        // Col 4: Total
        var totalLabel = new Label
        {
            Text = $"${order.TotalAmount:0.00}",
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
            BackColor = Color.Transparent,
            RowCount = 1,
            ColumnCount = 2,
            Margin = new Padding(2),
        };
        actionsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        table.Controls.Add(actionsPanel, 5, 0);

        var btnDetails = new Button
        {
            Text = "Details",
            Dock = DockStyle.Fill,
            Margin = new Padding(2),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(217, 155, 130),
            ForeColor = Color.FromArgb(43, 27, 18),
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
        };
        btnDetails.FlatAppearance.BorderSize = 0;
        btnDetails.Click += (_, _) =>
        {
            using var detailsForm = new OrderHistoryDetailsForm(order);
            detailsForm.ShowDialog(MainWindow ?? FindForm());
        };
        actionsPanel.Controls.Add(btnDetails, 0, 0);

        var btnDelete = new Button
        {
            Text = "Delete",
            Dock = DockStyle.Fill,
            Margin = new Padding(2),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(190, 58, 58),
            ForeColor = Color.White,
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
        };
        btnDelete.FlatAppearance.BorderSize = 0;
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
}