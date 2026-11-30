using System;
using System.Drawing;
using System.Windows.Forms;
using ByteBite_Express;
using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

public class ModifyCategoriesPanel : Panel {
    //public event Action? Closed;
    public event Action CategoriesChanged;
    private readonly TextBox AddNewCategoryTextBox;
    private readonly FlowLayoutPanel CategoryListContainer;
    public ModifyCategoriesPanel()
    {
        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(100, 0, 0, 0);
        TabIndex = 1;

        var table = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            //BackColor = Color.Transparent,
            RowCount = 3,
            ColumnCount = 3,
        };
        table.RowStyles.Clear();
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        table.ColumnStyles.Clear();
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        Controls.Add(table);

        var popWindow = new Panel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            //Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(245, 238, 224),
            Margin = new Padding(20),
        };
        table.Controls.Add(popWindow, 1, 1);

        var table2 = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 5,
            ColumnCount = 1,
        };
        table2.RowStyles.Clear();
        table2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
        table2.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        table2.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
        table2.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        table2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
        popWindow.Controls.Add(table2);

        var headerTable = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
        };
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        table2.Controls.Add(headerTable, 0, 0);

        var headerLabel = new Label {
            Text = "Modify Categories",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 12F, FontStyle.Bold),
        };
        headerTable.Controls.Add(headerLabel, 0, 0);

        var addNewCategoryTable = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
        };
        addNewCategoryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
        addNewCategoryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        table2.Controls.Add(addNewCategoryTable, 0, 1);

        AddNewCategoryTextBox = new TextBox {
            Dock = DockStyle.Fill,
            Font = new Font("Bahnschrift SemiCondensed", 10F),
        };
        AddNewCategoryTextBox.KeyDown += AddNewCategoryTextBox_KeyDown;
        addNewCategoryTable.Controls.Add(AddNewCategoryTextBox, 0, 0);
        
        var AddNewCategoryBtn = new TouchTriggerButton {
            Text = "Add",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(217, 155, 130),
            ForeColor = Color.FromArgb(250, 246, 218),
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        AddNewCategoryBtn.Click += (_, _) => TryAddCategory();
        addNewCategoryTable.Controls.Add(AddNewCategoryBtn, 1, 0);

        var label1 = new Label {
            Text = "Existing Categories",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        table2.Controls.Add(label1, 0, 2);

        var existingCategoriesListBox = new ListBox {
            Dock = DockStyle.Fill,
            Font = new Font("Bahnschrift SemiCondensed", 10F),
        };

        CategoryListContainer = new FlowLayoutPanel {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            Padding = new Padding(10),
        };
        CategoryListContainer.FlowDirection = FlowDirection.TopDown;
        CategoryListContainer.WrapContents = false;
        CategoryListContainer.AutoScroll = false;
        CategoryListContainer.HorizontalScroll.Enabled = false;
        CategoryListContainer.HorizontalScroll.Visible = false;
        CategoryListContainer.HorizontalScroll.Maximum = 0;
        CategoryListContainer.AutoScroll = true;
        CategoryListContainer.SizeChanged += (s, e) => CustomFunction.UpdateRowWidths(CategoryListContainer);
        table2.Controls.Add(CategoryListContainer, 0, 3);

        var footerTable = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
        };
        footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85F));
        footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
        table2.Controls.Add(footerTable, 0, 4);

        var closeBtn = new TouchTriggerButton {
            Text = "Close",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(217, 155, 130),
            ForeColor = Color.FromArgb(250, 246, 218),
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        closeBtn.Click += (_, _) => CustomFunction.ClosePopup(this);
        footerTable.Controls.Add(closeBtn, 1, 0);

        LoadCategories();
    }
    private void AddNewCategoryTextBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true; // Prevents Windows "ding" sound on Enter
            TryAddCategory();
        }
    }

    private void TryAddCategory()
    {
        string categoryName = AddNewCategoryTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(categoryName))
        {
            MessageBox.Show("Please enter a category name first.", "Empty Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        DialogResult confirm = MessageBox.Show(
            $"Add category \"{categoryName}\"?",
            "Confirm New Category",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );
        if (confirm != DialogResult.Yes) return;
        try {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            const string sql = "INSERT INTO categories (category_name) VALUES (@category_name);";
            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@category_name", categoryName);
            cmd.ExecuteNonQuery();
            AddNewCategoryTextBox.Clear();
            LoadCategories();
        }
        catch (Exception ex) {
            MessageBox.Show($"Failed to save category: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public void LoadCategories() {
        CategoryListContainer.SuspendLayout();
        CategoryListContainer.Controls.Clear();
        try {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            const string sql = "SELECT id, category_name FROM categories ORDER BY id ASC;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read()) {
                int id = reader.GetInt32("id");
                string name = reader.IsDBNull(reader.GetOrdinal("category_name"))
                    ? string.Empty
                    : reader.GetString("category_name");
                AddCategoryRow(id, name);
            }
        }
        catch (Exception ex) {
            MessageBox.Show($"Failed to load categories: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally {
            CategoryListContainer.ResumeLayout();
        }
    }
    private void AddCategoryRow(int categoryId, string categoryName) {
        string currentName = categoryName;
        bool isEditing = false;

        Panel row = new Panel {
            Width = CustomFunction.GetSafeRowWidth(CategoryListContainer),
            Height = 42,
            Margin = new Padding(3, 0, 3, 6),
            Padding = new Padding(10, 6, 8, 6),
            BackColor = Color.FromArgb(40, 40, 46),
            Tag = categoryId
        };

        Label lblName = new Label {
            Text = currentName,
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };

        TextBox txtEdit = new TextBox {
            Text = currentName,
            Dock = DockStyle.Fill,
            Visible = false,
            Margin = new Padding(0, 4, 8, 0)
        };

        Button btnEdit = new Button {
            Text = "Edit",
            Width = 64,
            Dock = DockStyle.Right,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(62, 110, 200),
            Cursor = Cursors.Hand
        };
        btnEdit.FlatAppearance.BorderSize = 0;

        Panel spacer = new Panel {
            Width = 6,
            Dock = DockStyle.Right
        };

        Button btnDelete = new Button {
            Text = "Delete",
            Width = 68,
            Dock = DockStyle.Right,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(190, 58, 58),
            Cursor = Cursors.Hand
        };
        btnDelete.FlatAppearance.BorderSize = 0;

        void EnterEditMode() {
            isEditing = true;
            txtEdit.Text = currentName;
            lblName.Visible = false;
            txtEdit.Visible = true;
            btnEdit.Text = "Save";
            txtEdit.Focus();
            txtEdit.SelectAll();
        }

        void ExitEditMode() {
            isEditing = false;
            txtEdit.Visible = false;
            lblName.Visible = true;
            btnEdit.Text = "Edit";
        }

        void SaveEdit() {
            string newName = txtEdit.Text.Trim();
            if (string.IsNullOrWhiteSpace(newName)) {
                MessageBox.Show("Category name cannot be empty.", "Invalid Name",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdit.Focus();
                return;
            }
            if (newName == currentName) {
                ExitEditMode();
                return;
            }
            if (DatabaseHelper.UpdateCategoryInDb(categoryId, newName)) {
                currentName = newName;
                lblName.Text = currentName;
                ExitEditMode();
                CategoriesChanged?.Invoke(); // notify parent UI to refresh
            }
        }
        btnEdit.Click += (s, e) => {
            if (!isEditing)
                EnterEditMode();
            else
                SaveEdit();
        };

        txtEdit.KeyDown += (s, e) => {
            if (e.KeyCode == Keys.Enter) {
                e.SuppressKeyPress = true;
                SaveEdit();
            }
            else if (e.KeyCode == Keys.Escape) {
                e.SuppressKeyPress = true;
                ExitEditMode();
            }
        };

        btnDelete.Click += (s, e) => {
            DialogResult confirm = MessageBox.Show(
                $"Delete category \"{currentName}\"?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            if (DatabaseHelper.DeleteCategoryFromDb(categoryId)) {
                CategoryListContainer.Controls.Remove(row);
                row.Dispose();
                CustomFunction.UpdateRowWidths(CategoryListContainer);
                CategoriesChanged?.Invoke();
            }
        };
        // Add order matters for WinForms Dock: Fill controls first (front), Right controls last (edges)
        row.Controls.Add(lblName);
        row.Controls.Add(txtEdit);
        row.Controls.Add(btnEdit);
        row.Controls.Add(spacer);
        row.Controls.Add(btnDelete);
        CategoryListContainer.Controls.Add(row);
    }
}


public class AddProductPanel : Panel
{
    public event Action? ProductSaved;
    private readonly int? _editProductId;
    private readonly Label _headerLabel;
    private readonly TouchTriggerButton _saveBtn;
    private readonly TextBox EnterProductNameTextBox;
    private readonly TextBox AddPriceTextBox;
    private readonly TextBox AddStockTextBox;
    private readonly PictureBox AddImagePictureBox;
    private readonly FlowLayoutPanel CategoryListContainer;

    private int? _selectedCategoryId;
    private string? _sourceImagePath;
    private string? _existingImagePath;

    public AddProductPanel(int? editProductId = null)
    {
        _editProductId = editProductId;
        bool isEdit = _editProductId.HasValue;

        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(100, 0, 0, 0);
        TabIndex = 1;

        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 3,
        };
        table.RowStyles.Clear();
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        table.ColumnStyles.Clear();
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        Controls.Add(table);

        var popWindow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(245, 238, 224),
            RowCount = 4,
            ColumnCount = 1,
        };
        popWindow.RowStyles.Clear();
        popWindow.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        popWindow.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        popWindow.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        popWindow.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        table.Controls.Add(popWindow, 1, 1);

        var headerTable = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 1,
        };
        popWindow.Controls.Add(headerTable, 0, 0);

        _headerLabel = new Label
        {
            Text = isEdit ? "Edit Product" : "Add New Product",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Font = new Font("Bahnschrift SemiCondensed", 12F, FontStyle.Bold),
        };
        headerTable.Controls.Add(_headerLabel, 0, 0);

        EnterProductNameTextBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Bahnschrift SemiCondensed", 10F),
            PlaceholderText = "Product Name",
        };
        popWindow.Controls.Add(EnterProductNameTextBox, 0, 1);

        var AddItemTable = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
        };
        AddItemTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        AddItemTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        popWindow.Controls.Add(AddItemTable, 0, 2);

        var leftAddItemTable = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
        };
        leftAddItemTable.RowStyles.Clear();
        leftAddItemTable.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
        leftAddItemTable.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        leftAddItemTable.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        AddItemTable.Controls.Add(leftAddItemTable, 0, 0);

        var AddImageBtn = new TouchTriggerButton
        {
            Text = "Add Image",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(217, 155, 130),
            ForeColor = Color.FromArgb(250, 246, 218),
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        AddImageBtn.Click += (_, _) => PickImage();
        leftAddItemTable.Controls.Add(AddImageBtn, 0, 0);

        AddImagePictureBox = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = Color.FromArgb(250, 246, 218),
            Visible = false,
        };
        AddImagePictureBox.Click += (_, _) => PickImage();
        AddImageBtn.Controls.Add(AddImagePictureBox);

        AddPriceTextBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Bahnschrift SemiCondensed", 10F),
            PlaceholderText = "Price",
        };
        leftAddItemTable.Controls.Add(AddPriceTextBox, 0, 1);

        AddStockTextBox = new TextBox
        {
            Dock = DockStyle.Fill,
            Font = new Font("Bahnschrift SemiCondensed", 10F),
            PlaceholderText = "Stock Quantity",
        };
        leftAddItemTable.Controls.Add(AddStockTextBox, 0, 2);

        CategoryListContainer = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = false,
            Padding = new Padding(10),
            BackColor = Color.White,
        };
        CategoryListContainer.HorizontalScroll.Enabled = false;
        CategoryListContainer.HorizontalScroll.Visible = false;
        CategoryListContainer.HorizontalScroll.Maximum = 0;
        CategoryListContainer.AutoScroll = true;
        CategoryListContainer.SizeChanged += (_, _) => CustomFunction.UpdateRowWidths(CategoryListContainer);
        AddItemTable.Controls.Add(CategoryListContainer, 1, 0);

        var footerTable = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
        };
        footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 85F));
        footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
        popWindow.Controls.Add(footerTable, 0, 3);

        _saveBtn = new TouchTriggerButton
        {
            Text = isEdit ? "Save Changes" : "Add Product",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(217, 155, 130),
            ForeColor = Color.FromArgb(250, 246, 218),
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        _saveBtn.Click += (_, _) => SaveProduct();
        footerTable.Controls.Add(_saveBtn, 0, 0);

        var closeBtn = new TouchTriggerButton
        {
            Text = "Close",
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(217, 155, 130),
            ForeColor = Color.FromArgb(250, 246, 218),
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
        closeBtn.Click += (_, _) => CustomFunction.ClosePopup(this);
        footerTable.Controls.Add(closeBtn, 1, 0);

        LoadCategories();

        if (isEdit)
        {
            LoadProductForEdit(_editProductId!.Value);
        }
    }

    private void LoadCategories()
    {
        CategoryListContainer.SuspendLayout();
        CategoryListContainer.Controls.Clear();
        _selectedCategoryId = null;

        try
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string sql = "SELECT id, category_name FROM categories ORDER BY category_name ASC;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            int rowWidth = Math.Max(140, CategoryListContainer.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 28);

            while (reader.Read())
            {
                int id = reader.GetInt32("id");
                string categoryName = reader.GetString("category_name");

                var option = new RadioButton
                {
                    Text = categoryName,
                    Tag = id,
                    Width = rowWidth,
                    Height = 34,
                    Font = new Font("Bahnschrift SemiCondensed", 10F),
                    ForeColor = Color.FromArgb(43, 27, 18),
                    Appearance = Appearance.Button,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(8, 0, 0, 0),
                    Margin = new Padding(0, 0, 0, 6),
                };

                option.CheckedChanged += (_, _) =>
                {
                    if (option.Checked)
                    {
                        _selectedCategoryId = (int)option.Tag!;
                    }
                };

                CategoryListContainer.Controls.Add(option);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load categories: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            CategoryListContainer.ResumeLayout();
        }
    }

    private void LoadProductForEdit(int productId)
    {
        try
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            const string sql = @"
                SELECT product_name, category, price, stock, image_path
                FROM products
                WHERE id = @id;";

            using var cmd = new MySqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", productId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                MessageBox.Show("Product not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CustomFunction.ClosePopup(this);
                return;
            }

            EnterProductNameTextBox.Text = reader.GetString("product_name");
            AddPriceTextBox.Text = reader.GetDecimal("price").ToString("0.00");
            AddStockTextBox.Text = reader.GetInt32("stock").ToString();

            int? catId = reader.IsDBNull(reader.GetOrdinal("category"))
                ? null
                : reader.GetInt32("category");
            _selectedCategoryId = catId;

            foreach (Control ctrl in CategoryListContainer.Controls)
            {
                if (ctrl is RadioButton rb && rb.Tag is int rbId && catId.HasValue && rbId == catId.Value)
                {
                    rb.Checked = true;
                    break;
                }
            }

            _existingImagePath = reader.IsDBNull(reader.GetOrdinal("image_path"))
                ? null
                : reader.GetString("image_path");

            if (!string.IsNullOrWhiteSpace(_existingImagePath))
            {
                string fullPath = Path.IsPathRooted(_existingImagePath)
                    ? _existingImagePath
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _existingImagePath);

                if (File.Exists(fullPath))
                {
                    AddImagePictureBox.ImageLocation = fullPath;
                    AddImagePictureBox.Visible = true;
                }
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load product: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PickImage()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Select Product Image",
            Filter = "Image Files (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp",
            Multiselect = false,
        };

        if (dialog.ShowDialog() == DialogResult.OK)
        {
            _sourceImagePath = dialog.FileName;
            AddImagePictureBox.ImageLocation = _sourceImagePath;
            AddImagePictureBox.Visible = true;
        }
    }

    private string? SaveImageLocally()
    {
        if (string.IsNullOrWhiteSpace(_sourceImagePath) || !File.Exists(_sourceImagePath))
            return _existingImagePath;

        string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProductImages");
        Directory.CreateDirectory(imagesFolder);

        string ext = Path.GetExtension(_sourceImagePath);
        string fileName = $"{Guid.NewGuid():N}{ext}";
        string destFullPath = Path.Combine(imagesFolder, fileName);

        File.Copy(_sourceImagePath, destFullPath, overwrite: true);
        return Path.Combine("ProductImages", fileName);
    }

    public void SaveProduct()
    {
        string productName = EnterProductNameTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(productName))
        {
            MessageBox.Show("Please enter a product name.", "Missing Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!decimal.TryParse(AddPriceTextBox.Text.Trim(), out decimal price) || price < 0)
        {
            MessageBox.Show("Enter a valid price (0 or higher).", "Invalid Price", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(AddStockTextBox.Text.Trim(), out int stock) || stock < 0)
        {
            MessageBox.Show("Enter a valid stock quantity (0 or higher).", "Invalid Stock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            string? finalImagePath = SaveImageLocally();

            using var conn = DatabaseHelper.GetConnection();
            conn.Open();

            if (_editProductId.HasValue)
            {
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
                cmd.Parameters.AddWithValue("@id", _editProductId.Value);
                cmd.Parameters.AddWithValue("@product_name", productName);
                cmd.Parameters.AddWithValue("@category", _selectedCategoryId.HasValue ? _selectedCategoryId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@stock", stock);
                cmd.Parameters.AddWithValue("@available", stock > 0);
                cmd.Parameters.AddWithValue("@image_path", finalImagePath != null ? finalImagePath : DBNull.Value);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Product updated successfully.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                const string insertSql = @"
                    INSERT INTO products (product_name, category, price, stock, available, image_path)
                    VALUES (@product_name, @category, @price, @stock, @available, @image_path);";

                using var cmd = new MySqlCommand(insertSql, conn);
                cmd.Parameters.AddWithValue("@product_name", productName);
                cmd.Parameters.AddWithValue("@category", _selectedCategoryId.HasValue ? _selectedCategoryId.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@price", price);
                cmd.Parameters.AddWithValue("@stock", stock);
                cmd.Parameters.AddWithValue("@available", stock > 0);
                cmd.Parameters.AddWithValue("@image_path", finalImagePath != null ? finalImagePath : DBNull.Value);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Product saved successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            ProductSaved?.Invoke();
            CustomFunction.ClosePopup(this);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to save product: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}