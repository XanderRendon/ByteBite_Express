using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ByteBite_Express
{
    public sealed class AddProductModal : Form
    {
        public event Action? ProductSaved;

        private readonly int? _editProductId;
        private readonly Label _headerLabel;
        private readonly Button _saveBtn;
        private readonly TextBox _nameBox;
        private readonly TextBox _priceBox;
        private readonly TextBox _stockBox;
        private readonly PictureBox _imagePreview;
        private readonly Label _noImageLabel;
        private readonly CustomFlowPanel _categoryListContainer;
        private readonly Label _statusLabel;

        private int? _selectedCategoryId;
        private string? _sourceImagePath;
        private string? _existingImagePath;

        private static readonly Color CreamBg = Color.FromArgb(245, 238, 224);
        private static readonly Color CardSurface = Color.FromArgb(250, 246, 238);
        private static readonly Color EspressoInk = Color.FromArgb(43, 27, 18);
        private static readonly Color MutedInk = Color.FromArgb(115, 95, 80);
        private static readonly Color TerracottaAccent = Color.FromArgb(217, 155, 130);
        private static readonly Color ConfirmBrown = Color.FromArgb(128, 74, 48);
        private static readonly Color CrimsonRemove = Color.FromArgb(190, 58, 58);
        private static readonly Color DividerColor = Color.FromArgb(222, 212, 198);

        public AddProductModal(int? editProductId = null)
        {
            _editProductId = editProductId;
            bool isEdit = _editProductId.HasValue;

            Text = isEdit ? "Edit Product" : "Add New Product";
            Size = new Size(680, 540);
            MinimumSize = new Size(560, 460);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = CardSurface;
            KeyPreview = true;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(20, 16, 20, 16),
                RowCount = 5,
                ColumnCount = 1,
                BackColor = CardSurface,
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));  // Top bar
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));  // Product name
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Image + Price/Stock + Categories
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));  // Validation/status message
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));  // Footer buttons
            root.Paint += (_, e) =>
            {
                using var borderPen = new Pen(DividerColor, 2F);
                e.Graphics.DrawRectangle(borderPen, 1, 1, root.Width - 2, root.Height - 2);
            };
            Controls.Add(root);

            // 1. Top Bar: Title + Close (X)
            var topBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Margin = new Padding(0, 0, 0, 6),
            };
            topBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 88F));
            topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            root.Controls.Add(topBar, 0, 0);

            _headerLabel = new Label
            {
                Text = isEdit ? "Edit Product" : "Add New Product",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 13F, FontStyle.Bold),
                ForeColor = EspressoInk,
            };
            topBar.Controls.Add(_headerLabel, 0, 0);

            var closeBtn = new Button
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
            closeBtn.FlatAppearance.BorderSize = 0;
            closeBtn.FlatAppearance.MouseOverBackColor = CreamBg;
            closeBtn.Click += (_, _) => CancelAndClose();
            topBar.Controls.Add(closeBtn, 1, 0);

            // 2. Product Name Field
            root.Controls.Add(CreateLabeledField("Product Name", "Enter product name", out _nameBox, isNumeric: false), 0, 1);

            // 3. Main Body: Left (Image + Price/Stock) | Right (Categories)
            var bodyGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Margin = new Padding(0, 6, 0, 4),
            };
            bodyGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bodyGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            bodyGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            root.Controls.Add(bodyGrid, 0, 2);

            // Left Column: Image card + image buttons + price & stock row
            var leftColumn = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 1,
                Margin = new Padding(0, 0, 10, 0),
            };
            leftColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Preview area
            leftColumn.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F)); // Pick / Remove image
            leftColumn.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F)); // Price & Stock
            bodyGrid.Controls.Add(leftColumn, 0, 0);

            var imageFrame = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = CreamBg,
                Margin = new Padding(0, 0, 0, 6),
            };
            imageFrame.Paint += (_, e) =>
            {
                using var pen = new Pen(DividerColor, 1F);
                e.Graphics.DrawRectangle(pen, 0, 0, imageFrame.Width - 1, imageFrame.Height - 1);
            };
            leftColumn.Controls.Add(imageFrame, 0, 0);

            _noImageLabel = new Label
            {
                Text = "No Image Selected",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F),
                ForeColor = MutedInk,
                Cursor = Cursors.Hand,
            };
            _noImageLabel.Click += (_, _) => PickImage();
            imageFrame.Controls.Add(_noImageLabel);

            _imagePreview = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = CreamBg,
                Visible = false,
                Cursor = Cursors.Hand,
            };
            _imagePreview.Click += (_, _) => PickImage();
            imageFrame.Controls.Add(_imagePreview);

            // Image action buttons
            var imageActions = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Margin = new Padding(0, 0, 0, 6),
            };
            imageActions.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            imageActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            imageActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            leftColumn.Controls.Add(imageActions, 0, 1);

            var chooseImageBtn = new Button
            {
                Text = "Choose Image",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 4, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = TerracottaAccent,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            chooseImageBtn.FlatAppearance.BorderSize = 0;
            chooseImageBtn.Click += (_, _) => PickImage();
            imageActions.Controls.Add(chooseImageBtn, 0, 0);

            var clearImageBtn = new Button
            {
                Text = "Clear",
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 0, 0, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = CreamBg,
                ForeColor = CrimsonRemove,
                Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            clearImageBtn.FlatAppearance.BorderColor = DividerColor;
            clearImageBtn.FlatAppearance.BorderSize = 1;
            clearImageBtn.Click += (_, _) => ClearSelectedImage();
            imageActions.Controls.Add(clearImageBtn, 1, 0);

            // Price & Stock side-by-side
            var priceStockRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
            };
            priceStockRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            priceStockRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            priceStockRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            leftColumn.Controls.Add(priceStockRow, 0, 2);

            var priceField = CreateLabeledField("Price", "0.00", out _priceBox, isNumeric: true);
            priceField.Margin = new Padding(0, 0, 5, 0);
            priceStockRow.Controls.Add(priceField, 0, 0);

            var stockField = CreateLabeledField("Stock Qty", "0", out _stockBox, isNumeric: true);
            stockField.Margin = new Padding(5, 0, 0, 0);
            priceStockRow.Controls.Add(stockField, 1, 0);

            // Right Column: Category Selector
            var categoryPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                Margin = new Padding(6, 0, 0, 0),
            };
            categoryPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            categoryPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            bodyGrid.Controls.Add(categoryPanel, 1, 0);

            categoryPanel.Controls.Add(new Label
            {
                Text = "Category",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = EspressoInk,
            }, 0, 0);

            _categoryListContainer = new CustomFlowPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(8),
                BackColor = CreamBg,
            };
            _categoryListContainer.Paint += (_, e) =>
            {
                using var pen = new Pen(DividerColor, 1F);
                e.Graphics.DrawRectangle(pen, 0, 0, _categoryListContainer.Width - 1, _categoryListContainer.Height - 1);
            };
            _categoryListContainer.SizeChanged += (_, _) => SyncCategoryRowWidths();
            categoryPanel.Controls.Add(_categoryListContainer, 0, 1);

            // 4. Status / Validation Label
            _statusLabel = new Label
            {
                Text = string.Empty,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
                ForeColor = CrimsonRemove,
            };
            root.Controls.Add(_statusLabel, 0, 3);

            // 5. Footer Buttons: Cancel | Save Changes / Add Product
            var footer = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Margin = new Padding(0, 4, 0, 0),
            };
            footer.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            footer.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            root.Controls.Add(footer, 0, 4);

            var cancelBtn = new Button
            {
                Text = "Cancel",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 6, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = CardSurface,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            cancelBtn.FlatAppearance.BorderColor = DividerColor;
            cancelBtn.FlatAppearance.BorderSize = 1;
            cancelBtn.Click += (_, _) => CancelAndClose();
            footer.Controls.Add(cancelBtn, 0, 0);

            _saveBtn = new Button
            {
                Text = isEdit ? "✓  SAVE CHANGES" : "✓  ADD PRODUCT",
                Dock = DockStyle.Fill,
                Margin = new Padding(6, 2, 0, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = ConfirmBrown,
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            _saveBtn.FlatAppearance.BorderSize = 0;
            _saveBtn.Click += (_, _) => HandleSaveClick();
            footer.Controls.Add(_saveBtn, 1, 0);

            AcceptButton = _saveBtn;
            CancelButton = cancelBtn;

            LoadCategories();

            if (isEdit)
            {
                LoadProductForEdit(_editProductId!.Value);
            }
        }

        private static Panel CreateLabeledField(string labelText, string placeholder, out TextBox textBox, bool isNumeric)
        {
            var container = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 2),
            };

            var lbl = new Label
            {
                Text = labelText,
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = EspressoInk,
            };

            var boxWrapper = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                Padding = new Padding(10, 7, 10, 6),
                BackColor = CreamBg,
            };
            boxWrapper.Paint += (_, e) =>
            {
                using var pen = new Pen(DividerColor, 1F);
                e.Graphics.DrawRectangle(pen, 0, 0, boxWrapper.Width - 1, boxWrapper.Height - 1);
            };

            textBox = new TextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = CreamBg,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 10F),
                PlaceholderText = placeholder,
            };

            if (isNumeric)
            {
                textBox.KeyPress += (_, e) =>
                {
                    if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar) || e.KeyChar == '.')
                        return;
                    e.Handled = true;
                };
            }

            boxWrapper.Controls.Add(textBox);
            container.Controls.Add(boxWrapper);
            container.Controls.Add(lbl);

            return container;
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            SyncCategoryRowWidths();
            _nameBox.Focus();
        }

        private void SyncCategoryRowWidths()
        {
            if (_categoryListContainer.IsDisposed) return;
            int rowWidth = Math.Max(120, _categoryListContainer.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 20);
            foreach (Control ctrl in _categoryListContainer.Controls)
            {
                ctrl.Width = rowWidth;
            }
            CustomFunction.UpdateRowWidths(_categoryListContainer);
        }

        private void LoadCategories()
        {
            _categoryListContainer.SuspendLayout();
            _categoryListContainer.Controls.Clear();
            _selectedCategoryId = null;

            try
            {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();

                const string sql = "SELECT id, category_name FROM categories ORDER BY category_name ASC;";
                using var cmd = new MySqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();

                int rowWidth = Math.Max(120, _categoryListContainer.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 20);

                while (reader.Read())
                {
                    int id = reader.GetInt32("id");
                    string categoryName = reader.GetString("category_name");

                    var option = new RadioButton
                    {
                        Text = categoryName,
                        Tag = id,
                        Width = rowWidth,
                        Height = 36,
                        Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                        Appearance = Appearance.Button,
                        FlatStyle = FlatStyle.Flat,
                        TextAlign = ContentAlignment.MiddleLeft,
                        Padding = new Padding(10, 0, 0, 0),
                        Margin = new Padding(0, 0, 0, 6),
                        BackColor = CardSurface,
                        ForeColor = EspressoInk,
                        Cursor = Cursors.Hand,
                    };
                    option.FlatAppearance.BorderColor = DividerColor;
                    option.FlatAppearance.BorderSize = 1;
                    option.FlatAppearance.CheckedBackColor = TerracottaAccent;

                    option.CheckedChanged += (_, _) =>
                    {
                        if (option.Checked)
                        {
                            _selectedCategoryId = (int)option.Tag!;
                            option.BackColor = TerracottaAccent;
                            option.ForeColor = EspressoInk;
                        }
                        else
                        {
                            option.BackColor = CardSurface;
                            option.ForeColor = EspressoInk;
                        }
                    };

                    _categoryListContainer.Controls.Add(option);
                }
            }
            catch (Exception ex)
            {
                _statusLabel.Text = $"Failed to load categories: {ex.Message}";
            }
            finally
            {
                _categoryListContainer.ResumeLayout();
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
                    CancelAndClose();
                    return;
                }

                _nameBox.Text = reader.GetString("product_name");
                _priceBox.Text = reader.GetDecimal("price").ToString("0.00");
                _stockBox.Text = reader.GetInt32("stock").ToString();

                int? catId = reader.IsDBNull(reader.GetOrdinal("category"))
                    ? null
                    : reader.GetInt32("category");
                _selectedCategoryId = catId;

                foreach (Control ctrl in _categoryListContainer.Controls)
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
                        ShowImagePreview(fullPath);
                    }
                }
            }
            catch (Exception ex)
            {
                _statusLabel.Text = $"Failed to load product: {ex.Message}";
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

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                _sourceImagePath = dialog.FileName;
                ShowImagePreview(_sourceImagePath);
            }
        }

        private void ClearSelectedImage()
        {
            _sourceImagePath = null;
            _existingImagePath = null;
            _imagePreview.ImageLocation = null;
            _imagePreview.Visible = false;
            _noImageLabel.Visible = true;
        }

        private void ShowImagePreview(string path)
        {
            _imagePreview.ImageLocation = path;
            _imagePreview.Visible = true;
            _noImageLabel.Visible = false;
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

        private void HandleSaveClick()
        {
            _statusLabel.Text = string.Empty;

            string? finalImagePath = SaveImageLocally();
            SaveProduct(_nameBox.Text, _priceBox.Text, _stockBox.Text, finalImagePath, _selectedCategoryId, _editProductId);
        }

        public void SaveProduct(string nameText, string priceText, string stockText, string? finalImagePath, int? selectedCategoryId, int? editProductId)
        {
            bool success = DatabaseHelper.SaveProduct(nameText, priceText, stockText, finalImagePath, selectedCategoryId, editProductId);
            if (success)
            {
                Debug.WriteLine("Product saved successfully.");
                ProductSaved?.Invoke();
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                _statusLabel.Text = "Could not save product. Please check all fields.";
            }
        }

        private void CancelAndClose()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}