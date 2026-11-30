using System;
using System.Diagnostics;
using ByteBite_Express;
using MySql.Data.MySqlClient;
using System.Drawing;
using System.Windows.Forms;
using MySqlX.XDevAPI.Relational;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class MenuManagementPanel: Panel
{
    private Form? MainWindow;
    private TableLayoutPanel? MainPanel;
    private TableLayoutPanel? SubHeader;
    private TouchTriggerButton? modifyCategoriesBtn;
    private FlowLayoutPanel? ItemListContainer;
    public MenuManagementPanel(Form mainWindow, TableLayoutPanel mainPanel, TableLayoutPanel subHeader) {
        MainWindow = mainWindow;
        MainPanel = mainPanel;
        SubHeader = subHeader;
        Dock = DockStyle.Fill;

        // HEADER PANEL =======================================================================
        var headerTable = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 3,
        };
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        SubHeader.Controls.Add(headerTable, 1, 0);

        var cantegoryOptionBox = new ComboBox {
            Dock = DockStyle.Fill,
        };
        headerTable.Controls.Add(cantegoryOptionBox, 0, 0);

        modifyCategoriesBtn = new TouchTriggerButton {
            Text = "Modify Categories",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(217, 155, 130),
        };
        modifyCategoriesBtn.Click += (_, _) => OpenCategoryPanel();
        headerTable.Controls.Add(modifyCategoriesBtn, 1, 0);

        var addNewProductBtn = new Button {
            Text = "Add product",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(217, 155, 130),
        };
        addNewProductBtn.Click += (_, _) => OpenAddProductPanel();
        headerTable.Controls.Add(addNewProductBtn, 2, 0);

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
        Debug.WriteLine(MainPanel.RowCount, " - Menu Management 44");
        Controls.Add(mainTable);

        var subMainHeaderTable = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 6,
            BackColor = Color.Red,
        };
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        mainTable.Controls.Add(subMainHeaderTable, 0, 0);

        var label1 = new Label {
            Text = "Product",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        subMainHeaderTable.Controls.Add(label1, 0, 0);

        var label2 = new Label {
            Text = "Category",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        subMainHeaderTable.Controls.Add(label2, 1, 0);

        var label3 = new Label {
            Text = "Price",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        subMainHeaderTable.Controls.Add(label3, 2, 0);

        var label4 = new Label {
            Text = "Stock",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        subMainHeaderTable.Controls.Add(label4, 3, 0);

        var label5 = new Label {
            Text = "Show on Kiosk",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        subMainHeaderTable.Controls.Add(label5, 4, 0);

        var label6 = new Label {
            Text = "Actions",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
        };
        subMainHeaderTable.Controls.Add(label6, 5, 0);

        ItemListContainer = new FlowLayoutPanel {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(10),
        };
        ItemListContainer.FlowDirection = FlowDirection.TopDown;
        ItemListContainer.WrapContents = false;
        ItemListContainer.AutoScroll = false;
        ItemListContainer.HorizontalScroll.Enabled = false;
        ItemListContainer.HorizontalScroll.Visible = false;
        ItemListContainer.HorizontalScroll.Maximum = 0;
        ItemListContainer.AutoScroll = true;
        ItemListContainer.SizeChanged += (s, e) => CustomFunction.UpdateRowWidths(ItemListContainer);
        mainTable.Controls.Add(ItemListContainer, 0, 1);
    }
    private void OpenCategoryPanel() {
        var window = new ModifyCategoriesPanel();
        MainWindow.Controls.Add(window);
        window.BringToFront();
        Debug.WriteLine($"Category: {AppState.SelectedItem[0]}, Item: {AppState.SelectedItem[1]}");
    }
    private void OpenAddProductPanel() {
        var window = new AddProductPanel();
        MainWindow.Controls.Add(window);
        window.BringToFront();
        Debug.WriteLine($"Category: {AppState.SelectedItem[0]}, Item: {AppState.SelectedItem[1]}");
    }

    public void LoadProducts()
    {
        if (ItemListContainer == null) return;

        ItemListContainer.SuspendLayout();
        ItemListContainer.Controls.Clear();

        try
        {
            var products = DatabaseHelper.FetchProducts();
            foreach (var item in products)
            {
                ItemListContainer.Controls.Add(CreateProductRow(item));
            }
            CustomFunction.UpdateRowWidths(ItemListContainer);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load products: {ex.Message}", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            ItemListContainer.ResumeLayout();
        }
    }

    private Control CreateProductRow(DatabaseHelper.ProductRowData item)
    {
        int rowWidth = Math.Max(
            300,
            (ItemListContainer?.ClientSize.Width ?? 600)
                - SystemInformation.VerticalScrollBarWidth
                - 28
        );

        var row = new TableLayoutPanel
        {
            Width = rowWidth,
            Height = 64,
            RowCount = 1,
            ColumnCount = 6,
            BackColor = Color.White,
            Margin = new Padding(0, 0, 0, 8),
            Padding = new Padding(6),
            Tag = item.Id,
        };

        float pct = 100F / 6F;
        for (int i = 0; i < 6; i++)
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, pct));

        // Col 0: Thumbnail + Product Name
        var productCell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
            Margin = Padding.Empty,
        };
        productCell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52F));
        productCell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        var thumb = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(245, 238, 224),
            Margin = new Padding(0, 2, 6, 2),
        };
        if (!string.IsNullOrWhiteSpace(item.ImagePath))
        {
            string fullPath = Path.IsPathRooted(item.ImagePath)
                ? item.ImagePath
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, item.ImagePath);
            if (File.Exists(fullPath))
                thumb.ImageLocation = fullPath;
        }

        var lblName = new Label
        {
            Text = item.ProductName,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(43, 27, 18),
            AutoEllipsis = true,
        };
        productCell.Controls.Add(thumb, 0, 0);
        productCell.Controls.Add(lblName, 1, 0);
        row.Controls.Add(productCell, 0, 0);

        // Col 1: Category
        row.Controls.Add(new Label
        {
            Text = item.CategoryName,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 10F),
        }, 1, 0);

        // Col 2: Price
        row.Controls.Add(new Label
        {
            Text = $"${item.Price:0.00}", // or "₱" if using pesos
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        }, 2, 0);

        // Col 3: Stock + Low / Out of Stock badge
        var stockPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = Padding.Empty,
            Padding = new Padding(4, 14, 4, 0),
        };
        stockPanel.Controls.Add(new Label
        {
            Text = $"{item.Stock} pcs",
            AutoSize = true,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
            ForeColor = item.Stock == 0 ? Color.FromArgb(190, 58, 58) : Color.FromArgb(43, 27, 18),
        });

        if (item.Stock == 0)
        {
            stockPanel.Controls.Add(new Label
            {
                Text = "Out of Stock",
                AutoSize = true,
                BackColor = Color.FromArgb(190, 58, 58),
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiCondensed", 8F, FontStyle.Bold),
                Padding = new Padding(4, 2, 4, 2),
                Margin = new Padding(4, 0, 0, 0),
            });
        }
        else if (item.Stock <= 5)
        {
            stockPanel.Controls.Add(new Label
            {
                Text = "Low",
                AutoSize = true,
                BackColor = Color.FromArgb(235, 175, 40),
                ForeColor = Color.FromArgb(43, 27, 18),
                Font = new Font("Bahnschrift SemiCondensed", 8F, FontStyle.Bold),
                Padding = new Padding(4, 2, 4, 2),
                Margin = new Padding(4, 0, 0, 0),
            });
        }
        row.Controls.Add(stockPanel, 3, 0);

        // Col 4: Show on Kiosk toggle
        var kioskToggle = new CheckBox
        {
            Checked = item.show_item,
            Appearance = Appearance.Button,
            Text = item.show_item ? "ON" : "OFF",
            TextAlign = ContentAlignment.MiddleCenter,
            Width = 54,
            Height = 28,
            BackColor = item.show_item ? Color.FromArgb(65, 125, 95) : Color.LightGray,
            ForeColor = item.show_item ? Color.White : Color.Black,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(12, 12, 0, 0),
        };
        kioskToggle.FlatAppearance.BorderSize = 0;
        kioskToggle.CheckedChanged += (_, _) => {
            bool nextState = kioskToggle.Checked;
            kioskToggle.Text = nextState ? "ON" : "OFF";
            kioskToggle.BackColor = nextState ? Color.FromArgb(65, 125, 95) : Color.LightGray;
            kioskToggle.ForeColor = nextState ? Color.White : Color.Black;
            DatabaseHelper.UpdateShowItemInDb(item.Id, nextState);
        };
        row.Controls.Add(kioskToggle, 4, 0);

        // Col 5: Actions (+ Restock, Edit, Delete)
        var actionsPanel = new FlowLayoutPanel {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Margin = Padding.Empty,
            Padding = new Padding(2, 12, 2, 0),
        };

        var btnRestock = new Button {
            Text = "+ Restock",
            Width = 64,
            Height = 28,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(245, 238, 224),
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
        };
        btnRestock.Click += (_, _) => {
            bool deleted = DatabaseHelper.RestockProduct(item.Id, item.Stock);
            if (deleted) {
                LoadProducts();
            }
        };

        var btnEdit = new Button
        {
            Text = "Edit",
            Width = 42,
            Height = 28,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(230, 224, 212),
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
        };
        btnEdit.Click += (_, _) => EditProductPriceOrStock(item);

        var btnDelete = new Button{
            Text = "Delete",
            Width = 50,
            Height = 28,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(190, 58, 58),
            ForeColor = Color.White,
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
        };
        btnDelete.Click += (_, _) => {
            bool deleted = DatabaseHelper.DeleteProduct(item.Id, item.ProductName);
            if (deleted) {
                LoadProducts();
            }
        };
        actionsPanel.Controls.Add(btnRestock);
        actionsPanel.Controls.Add(btnEdit);
        actionsPanel.Controls.Add(btnDelete);
        row.Controls.Add(actionsPanel, 5, 0);
        return row;
    }
    private void EditProductPriceOrStock(DatabaseHelper.ProductRowData item) {
        var editPanel = new AddProductPanel(item.Id);
        editPanel.ProductSaved += () => LoadProducts();
        MainWindow.Controls.Add(editPanel);
        editPanel.BringToFront();
    }
}