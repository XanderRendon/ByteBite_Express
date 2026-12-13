using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ByteBite_Express
{
    public sealed class ModifyCategoriesModal : Form
    {
        public event Action? CategoriesChanged;

        private sealed class CategoryRowEntry
        {
            public int Id { get; init; }
            public string OriginalName { get; set; } = string.Empty;
            public Panel RowPanel { get; init; } = null!;
            public TextBox NameBox { get; init; } = null!;
            public Button SaveBtn { get; init; } = null!;
            public Button DeleteBtn { get; init; } = null!;
        }

        private readonly List<CategoryRowEntry> _rows = new();
        private readonly TextBox _newCategoryBox;
        private readonly CustomFlowPanel _categoryListContainer;
        private readonly Label _statusLabel;

        private static readonly Color CreamBg = Color.FromArgb(245, 238, 224);
        private static readonly Color CardSurface = Color.FromArgb(250, 246, 238);
        private static readonly Color EspressoInk = Color.FromArgb(43, 27, 18);
        private static readonly Color WarmBrownInk = Color.FromArgb(107, 89, 76);
        private static readonly Color MutedInk = Color.FromArgb(115, 95, 80);
        private static readonly Color ConfirmBrown = Color.FromArgb(128, 74, 48);
        private static readonly Color SageSaveBg = Color.FromArgb(146, 166, 142);
        private static readonly Color MutedDeleteBg = Color.FromArgb(120, 114, 108);
        private static readonly Color CrimsonError = Color.FromArgb(190, 58, 58);
        private static readonly Color DividerColor = Color.FromArgb(222, 212, 198);

        public ModifyCategoriesModal()
        {
            Text = "Manage Categories";
            Size = new Size(640, 560);
            MinimumSize = new Size(500, 420);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = CardSurface;
            KeyPreview = true;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(22, 18, 22, 18),
                RowCount = 6,
                ColumnCount = 1,
                BackColor = CardSurface,
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));  // Header
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));  // "+ Add New Category" label
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));  // Input + "+ Add" button
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));  // "Existing Categories" label
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Scrollable list
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));  // Status + Footer buttons
            root.Paint += (_, e) =>
            {
                using var borderPen = new Pen(DividerColor, 2F);
                e.Graphics.DrawRectangle(borderPen, 1, 1, root.Width - 2, root.Height - 2);
            };
            Controls.Add(root);

            // 1. Top Header: Manage Categories | X
            var headerBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
            };
            headerBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            headerBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 88F));
            headerBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            root.Controls.Add(headerBar, 0, 0);

            headerBar.Controls.Add(new Label
            {
                Text = "Manage Categories",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 14F, FontStyle.Bold),
                ForeColor = EspressoInk,
            }, 0, 0);

            var closeXBtn = new Button
            {
                Text = "✕",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            closeXBtn.FlatAppearance.BorderSize = 0;
            closeXBtn.FlatAppearance.MouseOverBackColor = CreamBg;
            closeXBtn.Click += (_, _) => CancelAndClose();
            headerBar.Controls.Add(closeXBtn, 1, 0);

            // 2. "+ Add New Category" label
            root.Controls.Add(new Label
            {
                Text = "+ Add New Category",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                ForeColor = EspressoInk,
            }, 0, 1);

            // 3. Input + "+ Add" Button
            var addRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Margin = new Padding(0, 2, 0, 4),
            };
            addRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            addRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 82F));
            addRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
            root.Controls.Add(addRow, 0, 2);

            var inputWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 8, 0),
                Padding = new Padding(10, 7, 10, 6),
                BackColor = CreamBg,
            };
            inputWrapper.Paint += (_, e) =>
            {
                using var pen = new Pen(DividerColor, 1F);
                e.Graphics.DrawRectangle(pen, 0, 0, inputWrapper.Width - 1, inputWrapper.Height - 1);
            };
            addRow.Controls.Add(inputWrapper, 0, 0);

            _newCategoryBox = new TextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = CreamBg,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 10F),
                PlaceholderText = "Enter new category name...",
            };
            _newCategoryBox.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    TryAddCategory();
                }
            };
            inputWrapper.Controls.Add(_newCategoryBox);

            var addBtn = new Button
            {
                Text = "+ Add",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = ConfirmBrown,
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            addBtn.FlatAppearance.BorderSize = 0;
            addBtn.Click += (_, _) => TryAddCategory();
            addRow.Controls.Add(addBtn, 1, 0);

            // 4. "Existing Categories" label
            root.Controls.Add(new Label
            {
                Text = "Existing Categories",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Padding = new Padding(0, 0, 0, 4),
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                ForeColor = EspressoInk,
            }, 0, 3);

            // 5. Existing Categories Scrollable List
            _categoryListContainer = new CustomFlowPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(4, 2, 4, 2),
                BackColor = CardSurface,
            };
            _categoryListContainer.SizeChanged += (_, _) => SyncRowWidths();
            root.Controls.Add(_categoryListContainer, 0, 4);

            // 6. Footer Row: Status + Close | Save All Changes
            var footerBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 3,
                Margin = new Padding(0, 8, 0, 0),
            };
            footerBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footerBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            footerBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            footerBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            root.Controls.Add(footerBar, 0, 5);

            _statusLabel = new Label
            {
                Text = string.Empty,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
                ForeColor = CrimsonError,
            };
            footerBar.Controls.Add(_statusLabel, 0, 0);

            var closeBtn = new Button
            {
                Text = "Close",
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 2, 6, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = CardSurface,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            closeBtn.FlatAppearance.BorderColor = DividerColor;
            closeBtn.FlatAppearance.BorderSize = 1;
            closeBtn.Click += (_, _) => CancelAndClose();
            footerBar.Controls.Add(closeBtn, 1, 0);

            var saveAllBtn = new Button
            {
                Text = "Save All Changes",
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 2, 0, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = SageSaveBg,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            saveAllBtn.FlatAppearance.BorderSize = 0;
            saveAllBtn.Click += (_, _) => SaveAllAndClose();
            footerBar.Controls.Add(saveAllBtn, 2, 0);

            CancelButton = closeBtn;
            LoadCategories();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SyncRowWidths();
            _newCategoryBox.Focus();
        }

        private void SyncRowWidths()
        {
            if (_categoryListContainer.IsDisposed) return;
            int rowWidth = Math.Max(140, _categoryListContainer.ClientSize.Width - 12);
            foreach (var entry in _rows)
            {
                if (!entry.RowPanel.IsDisposed)
                    entry.RowPanel.Width = rowWidth;
            }
            CustomFunction.UpdateRowWidths(_categoryListContainer);
        }

        private void TryAddCategory()
        {
            _statusLabel.Text = string.Empty;
            string categoryName = _newCategoryBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(categoryName))
            {
                _statusLabel.Text = "Please enter a category name first.";
                _newCategoryBox.Focus();
                return;
            }

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                const string sql = "INSERT INTO categories (category_name) VALUES (@category_name);";
                using var cmd = new MySqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@category_name", categoryName);
                cmd.ExecuteNonQuery();

                _newCategoryBox.Clear();
                LoadCategories();
                CategoriesChanged?.Invoke();
            }
            catch (Exception ex)
            {
                _statusLabel.Text = $"Failed to save category: {ex.Message}";
            }
        }

        public void LoadCategories()
        {
            _categoryListContainer.SuspendLayout();
            try
            {
                for (int i = _categoryListContainer.Controls.Count - 1; i >= 0; i--)
                {
                    Control old = _categoryListContainer.Controls[i];
                    _categoryListContainer.Controls.RemoveAt(i);
                    old.Dispose();
                }
                _rows.Clear();

                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                const string sql = "SELECT id, category_name FROM categories ORDER BY id ASC;";
                using var cmd = new MySqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();

                int rowWidth = Math.Max(140, _categoryListContainer.ClientSize.Width - 12);

                while (reader.Read())
                {
                    int id = reader.GetInt32("id");
                    string name = reader.IsDBNull(reader.GetOrdinal("category_name"))
                        ? string.Empty
                        : reader.GetString("category_name");

                    AddCategoryRow(id, name, rowWidth);
                }
            }
            catch (Exception ex)
            {
                _statusLabel.Text = $"Failed to load categories: {ex.Message}";
            }
            finally
            {
                _categoryListContainer.ResumeLayout();
                SyncRowWidths();
            }
        }

        private void AddCategoryRow(int categoryId, string categoryName, int rowWidth)
        {
            var row = new Panel
            {
                Width = rowWidth,
                Height = 38,
                Margin = new Padding(0, 0, 0, 8),
                BackColor = CardSurface,
                Tag = categoryId,
            };

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 3,
            };
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            table.ColumnStyles.Clear();
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            row.Controls.Add(table);

            var boxWrapper = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 8, 2),
                Padding = new Padding(10, 6, 10, 5),
                BackColor = CreamBg,
            };
            boxWrapper.Paint += (_, e) =>
            {
                using var pen = new Pen(DividerColor, 1F);
                e.Graphics.DrawRectangle(pen, 0, 0, boxWrapper.Width - 1, boxWrapper.Height - 1);
            };
            table.Controls.Add(boxWrapper, 0, 0);

            var txtName = new TextBox
            {
                Text = categoryName,
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = CreamBg,
                ForeColor = WarmBrownInk,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
            };
            boxWrapper.Controls.Add(txtName);

            var btnSave = new Button
            {
                Text = "Save",
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 3, 4, 3),
                FlatStyle = FlatStyle.Flat,
                BackColor = CardSurface,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            btnSave.FlatAppearance.BorderColor = DividerColor;
            btnSave.FlatAppearance.BorderSize = 1;
            table.Controls.Add(btnSave, 1, 0);

            var btnDelete = new Button
            {
                Text = "Delete",
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 3, 0, 3),
                FlatStyle = FlatStyle.Flat,
                BackColor = MutedDeleteBg,
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            btnDelete.FlatAppearance.BorderSize = 0;
            table.Controls.Add(btnDelete, 2, 0);

            var entry = new CategoryRowEntry
            {
                Id = categoryId,
                OriginalName = categoryName,
                RowPanel = row,
                NameBox = txtName,
                SaveBtn = btnSave,
                DeleteBtn = btnDelete,
            };
            _rows.Add(entry);

            btnSave.Click += (_, _) =>
            {
                _statusLabel.Text = string.Empty;
                string updatedName = txtName.Text.Trim();
                if (string.IsNullOrWhiteSpace(updatedName))
                {
                    _statusLabel.Text = "Category name cannot be empty.";
                    txtName.Focus();
                    return;
                }

                if (updatedName == entry.OriginalName) return;

                if (DatabaseHelper.UpdateCategoryInDb(entry.Id, updatedName))
                {
                    entry.OriginalName = updatedName;
                    txtName.Text = updatedName;
                    CategoriesChanged?.Invoke();
                }
                else
                {
                    _statusLabel.Text = $"Could not update \"{updatedName}\".";
                }
            };

            txtName.KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    btnSave.PerformClick();
                }
            };

            btnDelete.Click += (_, _) =>
            {
                _statusLabel.Text = string.Empty;
                DialogResult confirm = MessageBox.Show(
                    this,
                    $"Delete category \"{entry.OriginalName}\"?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm != DialogResult.Yes) return;

                if (DatabaseHelper.DeleteCategoryFromDb(entry.Id))
                {
                    _rows.Remove(entry);
                    _categoryListContainer.Controls.Remove(row);
                    row.Dispose();
                    SyncRowWidths();
                    CategoriesChanged?.Invoke();
                }
                else
                {
                    _statusLabel.Text = $"Failed to delete \"{entry.OriginalName}\".";
                }
            };

            _categoryListContainer.Controls.Add(row);
        }

        private void SaveAllAndClose()
        {
            _statusLabel.Text = string.Empty;
            bool anyUpdated = false;

            foreach (var entry in _rows)
            {
                string updatedName = entry.NameBox.Text.Trim();
                if (string.IsNullOrWhiteSpace(updatedName))
                {
                    _statusLabel.Text = "Category name cannot be empty.";
                    entry.NameBox.Focus();
                    return;
                }

                if (updatedName != entry.OriginalName)
                {
                    if (!DatabaseHelper.UpdateCategoryInDb(entry.Id, updatedName))
                    {
                        _statusLabel.Text = $"Failed to update \"{updatedName}\".";
                        return;
                    }
                    entry.OriginalName = updatedName;
                    anyUpdated = true;
                }
            }

            if (anyUpdated)
            {
                CategoriesChanged?.Invoke();
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelAndClose()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}