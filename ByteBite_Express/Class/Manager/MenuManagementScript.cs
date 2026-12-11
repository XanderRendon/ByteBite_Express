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
    private CustomFlowPanel? ItemListContainer;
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

        ItemListContainer = new CustomFlowPanel {
            Dock = DockStyle.Fill,
            //WrapContents = false,
            AutoScroll = true,
            //Padding = new Padding(10),
        };
        ItemListContainer.SizeChanged += (s, e) => CustomFunction.UpdateRowWidths(ItemListContainer);
        mainTable.Controls.Add(ItemListContainer, 0, 1);
        LoadProducts();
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

    private Panel CreateProductRow(DatabaseHelper.ProductRowData item) {
        int rowWidth = Math.Max(300, ItemListContainer.ClientSize.Width - 30);
        var rowPanel = new Panel {
            Width = rowWidth,
            Height = 50,
            BackColor = Color.FromArgb(200, 200, 200),
        };


        var table = new TableLayoutPanel {
            RowCount = 1,
            ColumnCount = 7,
            Dock = DockStyle.Fill,
            //Tag = item.Id,
        };
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
        rowPanel.Controls.Add(table);

        var image = new PictureBox {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.StretchImage,
        };
        if (!string.IsNullOrWhiteSpace(item.ImagePath)) {
            string fullPath = Path.IsPathRooted(item.ImagePath)
                ? item.ImagePath
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, item.ImagePath);
            if (File.Exists(fullPath))
                image.ImageLocation = fullPath;
        }
        table.Controls.Add(image, 0, 0);

        var nameLabel = new Label {
            Text = item.ProductName,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(43, 27, 18),
        };
        table.Controls.Add(nameLabel, 1, 0);

        var categoryLabel = new Label {
            Text = item.CategoryName,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 10F),
        };
        table.Controls.Add(categoryLabel, 2, 0);

        var priceLabel = new Label {
            Text = $"${item.Price:0.00}",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        table.Controls.Add(priceLabel, 3, 0);

        var stockTable = new TableLayoutPanel {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
        };
        stockTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
        stockTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));
        table.Controls.Add(stockTable, 4, 0);

        if (item.Stock > 10) {
            stockTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            stockTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 0));
            var stockLabel = new Label {
                Text = $"{item.Stock} pcs",
                Dock = DockStyle.Fill,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 27, 18),
            };
            stockTable.Controls.Add(stockLabel, 0, 0);
        }
        else if (item.Stock > 1) {
            var stockLabel = new Label {
                Text = $"{item.Stock} pcs",
                Dock = DockStyle.Fill,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(190, 58, 58),
            };
            stockTable.Controls.Add(stockLabel, 0, 0);

            var stockPanel = new Label {
                Text = "Low Stock",
                BackColor = Color.FromArgb(235, 175, 40),
                ForeColor = Color.FromArgb(43, 27, 18),
                Dock = DockStyle.Fill,
                Font = new Font("Bahnschrift SemiCondensed", 8F, FontStyle.Bold),
            };
            stockTable.Controls.Add(stockPanel, 1, 0);
        }
        else {
            stockTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            stockTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 0));
            
            var stockPanel = new Label {
                Text = "Out of Stock",
                BackColor = Color.FromArgb(190, 58, 58),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                Font = new Font("Bahnschrift SemiCondensed", 8F, FontStyle.Bold),
            };
            stockTable.Controls.Add(stockPanel, 0, 0);
        }

        var kioskToggle = new CheckBox {
            Checked = item.show_item,
            Appearance = Appearance.Button,
            Text = item.show_item ? "ON" : "OFF",
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            BackColor = item.show_item ? Color.FromArgb(65, 125, 95) : Color.LightGray,
            ForeColor = item.show_item ? Color.White : Color.Black,
        };
        kioskToggle.FlatAppearance.BorderSize = 0;
        kioskToggle.CheckedChanged += (_, _) => {
            bool nextState = kioskToggle.Checked;
            kioskToggle.Text = nextState ? "ON" : "OFF";
            kioskToggle.BackColor = nextState ? Color.FromArgb(65, 125, 95) : Color.LightGray;
            kioskToggle.ForeColor = nextState ? Color.White : Color.Black;
            DatabaseHelper.UpdateShowItemInDb(item.Id, nextState);
        };
        table.Controls.Add(kioskToggle, 5, 0);

        var actionsPanel = new TableLayoutPanel {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 3,
        };
        actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        actionsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
        table.Controls.Add(actionsPanel, 6, 0);

        var btnRestock = new Button {
            Text = "+ Restock",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(245, 238, 224),
            ForeColor = Color.White,
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
        };
        btnRestock.Click += (_, _) => {
            bool changed = DatabaseHelper.RestockProduct(item.Id, item.Stock);
            if (changed) {
                LoadProducts();
            }
        };
        actionsPanel.Controls.Add(btnRestock, 0, 0);

        var btnEdit = new Button {
            Text = "Edit",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(230, 224, 212),
            ForeColor = Color.White,
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
        };
        btnEdit.Click += (_, _) => EditProductPriceOrStock(item);
        actionsPanel.Controls.Add(btnEdit, 1, 0);

        var btnDelete = new Button{
            Text = "Delete",
            Dock = DockStyle.Fill,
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
        actionsPanel.Controls.Add(btnDelete, 2, 0);
        return rowPanel;
    }
    private void EditProductPriceOrStock(DatabaseHelper.ProductRowData item) {
        var editPanel = new AddProductPanel(item.Id);
        editPanel.ProductSaved += () => LoadProducts();
        MainWindow.Controls.Add(editPanel);
        editPanel.BringToFront();
    }
}