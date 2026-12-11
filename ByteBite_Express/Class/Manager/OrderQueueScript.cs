using System;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ByteBite_Express;

public class OrderQueuePanel : Panel
{
    private Form? MainWindow;
    private TableLayoutPanel? MainPanel;
    private TableLayoutPanel? SubHeader;
    private TouchTriggerButton? modifyCategoriesBtn;
    private CustomFlowPanel? ItemListContainer;

    public OrderQueuePanel(Form mainWindow, TableLayoutPanel mainPanel, TableLayoutPanel subHeader)
    {
        MainWindow = mainWindow;
        MainPanel = mainPanel;
        SubHeader = subHeader;
        Dock = DockStyle.Fill;

        // HEADER PANEL =======================================================================
        var headerTable = new TableLayoutPanel
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 3,
        };
        headerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        SubHeader?.Controls.Add(headerTable, 1, 0);

        var cantegoryOptionBox = new ComboBox
        {
            Dock = DockStyle.Fill,
        };
        headerTable.Controls.Add(cantegoryOptionBox, 0, 0);

        modifyCategoriesBtn = new TouchTriggerButton
        {
            Text = "Modify Categories",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(217, 155, 130),
        };
        modifyCategoriesBtn.Click += (_, _) => OpenCategoryPanel();
        headerTable.Controls.Add(modifyCategoriesBtn, 1, 0);

        var addNewProductBtn = new Button
        {
            Text = "Add product",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(217, 155, 130),
        };
        addNewProductBtn.Click += (_, _) => OpenAddProductPanel();
        headerTable.Controls.Add(addNewProductBtn, 2, 0);

        // MAIN PANEL =======================================================================
        var mainTable = new TableLayoutPanel
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            BackColor = Color.Black,
        };
        mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
        mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
        if (MainPanel != null)
            Debug.WriteLine(MainPanel.RowCount, " - Order Queue 44");
        Controls.Add(mainTable);

        var subMainHeaderTable = new TableLayoutPanel
        {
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

        LoadOrders();
    }

    private void OpenCategoryPanel()
    {
        if (MainWindow == null) return;
        var window = new ModifyCategoriesPanel();
        MainWindow.Controls.Add(window);
        window.BringToFront();
    }

    private void OpenAddProductPanel()
    {
        if (MainWindow == null) return;
        var window = new AddProductPanel();
        MainWindow.Controls.Add(window);
        window.BringToFront();
    }

    public void LoadOrders()
    {
        if (ItemListContainer == null) return;

        ItemListContainer.SuspendLayout();
        ItemListContainer.Controls.Clear();

        try
        {
            var orders = DatabaseHelper.FetchOrderQueue();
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
            ColumnCount = 5,
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(245, 238, 224),
        };
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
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

        // Col 1: Date & Time
        var dateLabel = new Label
        {
            Text = order.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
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

        // Col 3: Total
        var totalLabel = new Label
        {
            Text = $"${order.TotalAmount:0.00}",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(43, 27, 18),
        };
        table.Controls.Add(totalLabel, 3, 0);

        // Col 4: Actions (Complete & Remove only)
        var actionsPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            //BackColor = Color.Transparent,
            RowCount = 1,
            ColumnCount = 3,
            Margin = new Padding(2),
        };
        actionsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
        table.Controls.Add(actionsPanel, 4, 0);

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
        btnDetails.Click += (_, _) => OpenOrderDetails(order);
        actionsPanel.Controls.Add(btnDetails, 0, 0);

        var btnComplete = new Button
        {
            Text = "Complete",
            Dock = DockStyle.Fill,
            Margin = new Padding(2),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(65, 125, 95),
            ForeColor = Color.White,
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
        };
        btnComplete.FlatAppearance.BorderSize = 0;
        btnComplete.Click += (_, _) => {
            try {
                if (DatabaseHelper.CompleteOrderToHistory(order.Id)) {
                    LoadOrders();
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Failed to complete order: {ex.Message}", "Order Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };
        actionsPanel.Controls.Add(btnComplete, 1, 0);
        var btnRemove = new Button {
            Text = "Remove",
            Dock = DockStyle.Fill,
            Margin = new Padding(2),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(190, 58, 58),
            ForeColor = Color.White,
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
        };
        btnRemove.FlatAppearance.BorderSize = 0;
        btnRemove.Click += (_, _) => {
            try {
                if (DatabaseHelper.RemoveOrderFromQueue(order.Id)) {
                    LoadOrders();
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Failed to remove order: {ex.Message}", "Order Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        };
        actionsPanel.Controls.Add(btnRemove, 2, 0);
        return rowPanel;
    }
    private void OpenOrderDetails(DatabaseHelper.OrderQueueRowData order) {
        using var detailsForm = new OrderDetailsForm(order);
        detailsForm.ShowDialog(MainWindow ?? FindForm());
    }
}