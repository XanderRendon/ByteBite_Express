using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ByteBite_Express;
using ByteBite_Express.Class.CustomComponent;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class MenuManagementPanel: Panel {
    public sealed class CategoryOptionItem {
        public int? CategoryId { get; init; }
        public string Name { get; init; } = string.Empty;
        public override string ToString() => Name;
    }
    private bool isLoadingCategories;
    private Form? MainWindow;
    private ComboBox? categoryOptionBox;
    private TableLayoutPanel? MainPanel;
    private TableLayoutPanel? SubHeader;
    private CustomButton? modifyCategoriesBtn;
    private CustomFlowPanel? ItemListContainer;
    private TableLayoutPanel? mainTable;
    private TableLayoutPanel? subMainHeaderTable;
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
            ColumnCount = 4,
        };
        headerTable.RowStyles.Clear();
        headerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerTable.ColumnStyles.Clear();
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        SubHeader.Controls.Add(headerTable, 1, 0);

        var subHeaderTable = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
        };
        subHeaderTable.RowStyles.Clear();
        subHeaderTable.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        subHeaderTable.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        subHeaderTable.ColumnStyles.Clear();
        subHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerTable.Controls.Add(subHeaderTable, 0, 0);

        var selectedCategoryLabel = new Label {
            Text = "Select Category:",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(43, 27, 18),
            Font = new Font("Bahnschrift SemiCondensed", 8F, FontStyle.Bold),
            //Margin = new Padding(15, 5, 15, 5),
        };
        subHeaderTable.Controls.Add(selectedCategoryLabel, 0, 0);

        var comboWrapper = new Panel {
            Dock = DockStyle.Fill,
            Padding = new Padding(0, 2, 0, 0),
        };
        subHeaderTable.Controls.Add(comboWrapper, 0, 1);

        categoryOptionBox = new ComboBox {
            Dock = DockStyle.Top,
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = new Font("Bahnschrift SemiCondensed", 8F, FontStyle.Bold),
            ForeColor = Color.FromArgb(43, 27, 18),
            BackColor = Color.FromArgb(250, 246, 238),
            FlatStyle = FlatStyle.Flat,
            //Margin = new Padding(4, 6, 8, 6),
        };
        categoryOptionBox.SelectedIndexChanged += CategoryOptionBox_SelectedIndexChanged;
        comboWrapper.Controls.Add(categoryOptionBox);

        modifyCategoriesBtn = new CustomButton {
            Text = "Modify Categories",
            Dock = DockStyle.Fill,
            BorderRadius = 10,
            BackColor = Color.FromArgb(126, 59, 40),
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        modifyCategoriesBtn.Click += (_, _) => OpenCategoryPanel();
        headerTable.Controls.Add(modifyCategoriesBtn, 1, 0);

        var addNewProductBtn = new CustomButton {
            Text = "+ Add product",
            Dock = DockStyle.Fill,
            BorderRadius = 10,
            BackColor = Color.FromArgb(126, 59, 40),
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        addNewProductBtn.Click += (_, _) => OpenAddProductPanel();
        headerTable.Controls.Add(addNewProductBtn, 2, 0);

        var refreshButton = new CustomButton {
            Text = "Refresh",
            Dock = DockStyle.Fill,
            BorderRadius = 10,
            BackColor = Color.FromArgb(126, 59, 40),
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        refreshButton.Click += (_, _) => LoadProducts();
        headerTable.Controls.Add(refreshButton, 3, 0);

        // MAIN PANEL =======================================================================
        mainTable = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            BackColor = Color.WhiteSmoke,
        };
        mainTable.Paint += border_Paint;
        mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
        mainTable.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));
        Controls.Add(mainTable);

        var Header1 = new Label {
            Text = "Product Catalog & Inventory Table",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = Color.FromArgb(43, 27, 18),
            Font = new Font("Bahnschrift SemiCondensed", 15F, FontStyle.Bold),
            Margin = new Padding(15, 5, 15, 5),
        };
        mainTable.Controls.Add(Header1, 0, 0);

        subMainHeaderTable = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 6,
            BackColor = Color.FromArgb(245, 238, 224),
            Padding = new Padding(3),
        };
        subMainHeaderTable.Paint += borderOnTopAndBottom_Paint;
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
        subMainHeaderTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        mainTable.Controls.Add(subMainHeaderTable, 0, 1);

        var label1 = new Label {
            Text = "Product",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Black,
            Font = new Font("Bahnschrift SemiCondensed", 12F, FontStyle.Bold),
        };
        subMainHeaderTable.Controls.Add(label1, 0, 0);

        var label2 = new Label {
            Text = "Category",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Black,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        subMainHeaderTable.Controls.Add(label2, 1, 0);

        var label3 = new Label {
            Text = "Price",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Black,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        subMainHeaderTable.Controls.Add(label3, 2, 0);

        var label4 = new Label {
            Text = "Stock",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Black,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        subMainHeaderTable.Controls.Add(label4, 3, 0);

        var label5 = new Label {
            Text = "Show on Kiosk",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Black,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        subMainHeaderTable.Controls.Add(label5, 4, 0);

        var label6 = new Label {
            Text = "Actions",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.Black,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        subMainHeaderTable.Controls.Add(label6, 5, 0);

        ItemListContainer = new CustomFlowPanel {
            Dock = DockStyle.Fill,
            //WrapContents = false,
            AutoScroll = true,
            //Padding = new Padding(10),
        };
        ItemListContainer.SizeChanged += (s, e) => CustomFunction.UpdateRowWidths(ItemListContainer);
        mainTable.Controls.Add(ItemListContainer, 0, 2);
        RefreshCatalog();
    }

    public void LoadCategoryOptions() {
        if (categoryOptionBox == null) return;
        int? previousCategoryId = (categoryOptionBox.SelectedItem as CategoryOptionItem)?.CategoryId;
        var options = new List<CategoryOptionItem>{new() { CategoryId = null, Name = "Show All" }};
        try {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            const string sql = "SELECT id, category_name FROM categories ORDER BY category_name ASC;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) {
                options.Add(new CategoryOptionItem {
                    CategoryId = reader.GetInt32("id"),
                    Name = reader.IsDBNull(reader.GetOrdinal("category_name"))? string.Empty: reader.GetString("category_name")
                });
            }
        }
        catch (Exception ex) {
            MessageBox.Show($"Failed to load categories: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        isLoadingCategories = true;
        try {
            categoryOptionBox.DataSource = null;
            categoryOptionBox.Items.Clear();
            foreach (var option in options) {
                categoryOptionBox.Items.Add(option);
            }
            if (categoryOptionBox.Items.Count > 0) {
                int selectedIndex = previousCategoryId.HasValue? options.FindIndex(o => o.CategoryId == previousCategoryId.Value): 0;
                categoryOptionBox.SelectedIndex = selectedIndex >= 0 ? selectedIndex : 0;
            }
        }
        finally {
            isLoadingCategories = false;
        }
    }

    private void CategoryOptionBox_SelectedIndexChanged(object? sender, EventArgs e) {
        if (isLoadingCategories) return;
        LoadProducts();
    }

    private void RefreshCatalog() {
        LoadCategoryOptions();
        LoadProducts();
    }



    private void OpenCategoryPanel() {
        using var modal = new ModifyCategoriesModal();
        modal.CategoriesChanged += LoadProducts;
        if (modal.ShowDialog(this) == DialogResult.OK) {
            RefreshCatalog();
        }
    }
    private void OpenAddProductPanel() {
        using var modal = new AddProductModal();
        modal.ProductSaved += LoadProducts;
        if (modal.ShowDialog(this) == DialogResult.OK){LoadProducts();}
    }

    public void LoadProducts() {
        if (ItemListContainer == null) return;
        ItemListContainer.SuspendLayout();
        ItemListContainer.Controls.Clear();
        try {
            var selectedFilter = categoryOptionBox?.SelectedItem as CategoryOptionItem;
            int? selectedCategoryId = selectedFilter?.CategoryId;
            var products = selectedCategoryId.HasValue? DatabaseHelper.FetchProducts(selectedCategoryId.Value): DatabaseHelper.FetchProducts();
            foreach (var item in products) {
                ItemListContainer.Controls.Add(CreateProductRow(item));
            }
            CustomFunction.UpdateRowWidths(ItemListContainer);
        }
        catch (Exception ex) {
            MessageBox.Show($"Failed to load products: {ex.Message}", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally {
            ItemListContainer.ResumeLayout();
        }
    }

    private Panel CreateProductRow(DatabaseHelper.ProductRowData item) {
        int rowWidth = Math.Max(300, ItemListContainer.ClientSize.Width - 30);
        var rowPanel = new Panel {
            Width = rowWidth,
            Height = 50,
            BackColor = Color.FromArgb(250, 250, 250),
        };

        var table = new TableLayoutPanel {
            RowCount = 1,
            ColumnCount = 7,
            Dock = DockStyle.Fill,
            //Tag = item.Id,
        };
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 17));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        rowPanel.Controls.Add(table);

        var image = new PictureBox {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.StretchImage,
        };
        if (!string.IsNullOrWhiteSpace(item.ImagePath)) {
            string fullPath = Path.IsPathRooted(item.ImagePath)? item.ImagePath
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, item.ImagePath);
            if (File.Exists(fullPath)) image.ImageLocation = fullPath;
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
            Text = item.Price.ToString("#,##0.00", CultureInfo.CurrentCulture) + " PHP",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        table.Controls.Add(priceLabel, 3, 0);

        var stockTable = new TableLayoutPanel {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
        };
        stockTable.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        stockTable.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        table.Controls.Add(stockTable, 4, 0);

        if (item.Stock > 10) {
            stockTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            stockTable.RowStyles.Add(new RowStyle(SizeType.Percent, 0));
            var stockLabel = new Label {
                Text = $"{item.Stock} pcs",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(43, 27, 18),
            };
            stockTable.Controls.Add(stockLabel, 0, 0);
        }
        else if (item.Stock > 1) {
            var stockLabel = new Label {
                Text = $"{item.Stock} pcs",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(190, 58, 58),
            };
            stockTable.Controls.Add(stockLabel, 0, 0);

            var stockPanel = new Label {
                Text = "Low Stock",
                BackColor = Color.FromArgb(235, 175, 40),
                ForeColor = Color.FromArgb(43, 27, 18),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 7.5F, FontStyle.Bold),
            };
            stockTable.Controls.Add(stockPanel, 0, 1);
        }
        else {
            stockTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            stockTable.RowStyles.Add(new RowStyle(SizeType.Percent, 0));
            
            var stockPanel = new Label {
                Text = "Out of Stock",
                BackColor = Color.FromArgb(190, 58, 58),
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
            };
            stockTable.Controls.Add(stockPanel, 0, 0);
        }

        bool isShown = item.show_item;
        var kioskToggle = new CustomButton {
            Text = isShown ? "ON" : "OFF",
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Fill,
            Margin = new Padding(35, 10, 35, 10),
            BackColor = isShown ? Color.FromArgb(65, 125, 95) : Color.LightGray,
            ForeColor = isShown ? Color.White : Color.Black,
            BorderRadius = 8,
            Tag = isShown,
        };
        kioskToggle.Click += (_, _) => {
            bool nextState = kioskToggle.Tag is not true;
            kioskToggle.Tag = nextState;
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

        var btnRestock = new CustomButton {
            Text = "+ Restock",
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ForeColor = Color.Black,
            BorderRadius = 8,
            BorderSize = 1,
            BorderColor = Color.DarkGray,
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
        };
        btnRestock.Click += (_, _) => {
            bool changed = DatabaseHelper.RestockProduct(item.Id, item.Stock);
            if (changed) {
                LoadProducts();
            }
        };
        actionsPanel.Controls.Add(btnRestock, 0, 0);

        var btnEdit = new CustomButton {
            Text = "Edit",
            Dock = DockStyle.Fill,
            BackColor = Color.Goldenrod,
            ForeColor = Color.White,
            BorderRadius = 8,
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
        };
        btnEdit.Click += (_, _) => EditProductPriceOrStock(item);
        actionsPanel.Controls.Add(btnEdit, 1, 0);

        var btnDelete = new CustomButton{
            Text = "Delete",
            Dock = DockStyle.Fill,
            BackColor = Color.DarkGray,
            ForeColor = Color.White,
            BorderRadius = 8,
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
        using var editModal = new AddProductModal(item.Id);
        editModal.ProductSaved += LoadProducts;
        editModal.ShowDialog(this);
    }

    private void border_Paint(object sender, PaintEventArgs e) {
        int w = mainTable.ClientSize.Width - 2;
        int h = mainTable.ClientSize.Height - 2;
        if (w <= 0 || h <= 0) return;
        using var borderPen = new Pen(Color.FromArgb(222, 212, 198), 2F) {
            Alignment = System.Drawing.Drawing2D.PenAlignment.Inset
        };
        e.Graphics.DrawRectangle(borderPen, 1, 1, w, h);
    }

    private void borderOnTopAndBottom_Paint(object sender, PaintEventArgs e) {
        int w = subMainHeaderTable.ClientSize.Width;
        int h = subMainHeaderTable.ClientSize.Height;
        if (w <= 0 || h <= 0) return;
        using var borderPen = new Pen(Color.FromArgb(222, 212, 198), 2F) {
            Alignment = System.Drawing.Drawing2D.PenAlignment.Inset
        };

        // Top line (y = 1 keeps a 2px stroke cleanly inside the top edge)
        e.Graphics.DrawLine(borderPen, 0, 1, w, 1);

        // Bottom line (y = h - 1 keeps a 2px stroke cleanly inside the bottom edge)
        e.Graphics.DrawLine(borderPen, 0, h - 1, w, h - 1);
    }
}