using System;
using System.Drawing;
using System.Windows.Forms;
using ByteBite_Express;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;

public class ModifyCategoriesPanel : Panel {
    public event Action? Closed;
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
        CategoryListContainer.SizeChanged += (s, e) => UpdateRowWidths();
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
        closeBtn.Click += (_, _) => ClosePopup();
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
    public void ClosePopup() {
        Closed?.Invoke();
        Visible = false;
        if (Parent != null) {
            Parent.Controls.Remove(this);
        }
        Dispose();
    }
    private void AddCategoryRow(int categoryId, string categoryName)
    {
        string currentName = categoryName;
        bool isEditing = false;

        Panel row = new Panel
        {
            Width = GetSafeRowWidth(),
            Height = 42,
            Margin = new Padding(3, 0, 3, 6),
            Padding = new Padding(10, 6, 8, 6),
            BackColor = Color.FromArgb(40, 40, 46),
            Tag = categoryId
        };

        Label lblName = new Label
        {
            Text = currentName,
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            TextAlign = ContentAlignment.MiddleLeft,
            AutoEllipsis = true
        };

        TextBox txtEdit = new TextBox
        {
            Text = currentName,
            Dock = DockStyle.Fill,
            Visible = false,
            Margin = new Padding(0, 4, 8, 0)
        };

        Button btnEdit = new Button
        {
            Text = "Edit",
            Width = 64,
            Dock = DockStyle.Right,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(62, 110, 200),
            Cursor = Cursors.Hand
        };
        btnEdit.FlatAppearance.BorderSize = 0;

        Panel spacer = new Panel
        {
            Width = 6,
            Dock = DockStyle.Right
        };

        Button btnDelete = new Button
        {
            Text = "Delete",
            Width = 68,
            Dock = DockStyle.Right,
            FlatStyle = FlatStyle.Flat,
            ForeColor = Color.White,
            BackColor = Color.FromArgb(190, 58, 58),
            Cursor = Cursors.Hand
        };
        btnDelete.FlatAppearance.BorderSize = 0;

        void EnterEditMode()
        {
            isEditing = true;
            txtEdit.Text = currentName;
            lblName.Visible = false;
            txtEdit.Visible = true;
            btnEdit.Text = "Save";
            txtEdit.Focus();
            txtEdit.SelectAll();
        }

        void ExitEditMode()
        {
            isEditing = false;
            txtEdit.Visible = false;
            lblName.Visible = true;
            btnEdit.Text = "Edit";
        }

        void SaveEdit()
        {
            string newName = txtEdit.Text.Trim();

            if (string.IsNullOrWhiteSpace(newName))
            {
                MessageBox.Show("Category name cannot be empty.", "Invalid Name",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEdit.Focus();
                return;
            }

            if (newName == currentName)
            {
                ExitEditMode();
                return;
            }

            if (UpdateCategoryInDb(categoryId, newName))
            {
                currentName = newName;
                lblName.Text = currentName;
                ExitEditMode();
                CategoriesChanged?.Invoke(); // notify parent UI to refresh
            }
        }

        btnEdit.Click += (s, e) =>
        {
            if (!isEditing)
                EnterEditMode();
            else
                SaveEdit();
        };

        txtEdit.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                SaveEdit();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                ExitEditMode();
            }
        };

        btnDelete.Click += (s, e) =>
        {
            DialogResult confirm = MessageBox.Show(
                $"Delete category \"{currentName}\"?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirm != DialogResult.Yes) return;

            if (DeleteCategoryFromDb(categoryId))
            {
                CategoryListContainer.Controls.Remove(row);
                row.Dispose();
                UpdateRowWidths();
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
    private bool UpdateCategoryInDb(int categoryId, string newName)
    {
        try
        {
            using (var conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "UPDATE categories SET category_name = @category_name WHERE id = @id";

                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@category_name", newName);
                    cmd.Parameters.AddWithValue("@id", categoryId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
        catch (MySqlException ex) when (ex.Number == 1062)
        {
            MessageBox.Show("A category with that name already exists.", "Duplicate Category",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to update category: {ex.Message}", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private bool DeleteCategoryFromDb(int categoryId) {
        try {
            using (var conn = DatabaseHelper.GetConnection()){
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
    private int GetSafeRowWidth() {
        // ClientSize.Width shrinks automatically once the vertical scrollbar appears
        int scrollbarAllowance = CategoryListContainer.VerticalScroll.Visible
            ? 0
            : SystemInformation.VerticalScrollBarWidth;

        return Math.Max(
            100,
            CategoryListContainer.ClientSize.Width
                - scrollbarAllowance
                - CategoryListContainer.Padding.Horizontal
                - 6 // accounts for 3px left + 3px right row margin
        );
    }
    private void UpdateRowWidths() {
        int width = GetSafeRowWidth();
        foreach (Control ctrl in CategoryListContainer.Controls) {
            ctrl.Width = width;
        }
    }
}
