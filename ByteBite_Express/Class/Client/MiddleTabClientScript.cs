using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ByteBite_Express;
using ByteBite_Express.Class.CustomComponent;
using static ByteBite_Express.DatabaseHelper;

public class MiddleTabClientScript
{
    private Label? categoryDisplayLabel;
    private Label? numberOfItemsLabel;
    private readonly List<MenuItemCard> menuCards = new();
    private CustomFlowPanel itemDisplayPanel = new CustomFlowPanel();

    private static readonly Color CreamBg = Color.FromArgb(245, 238, 224);
    private static readonly Color CardSurface = Color.FromArgb(250, 246, 238);
    private static readonly Color EspressoInk = Color.FromArgb(43, 27, 18);
    private static readonly Color MutedInk = Color.FromArgb(110, 90, 75);
    private static readonly Color ChestnutBtn = Color.FromArgb(126, 59, 40);
    private static readonly Color TerracottaAccent = Color.FromArgb(217, 155, 130);
    private static readonly Color BorderWarm = Color.FromArgb(222, 212, 198);

    public void Run(CustomFlowPanel itemDisplayPanel, Label categoryDisplayLabel, Label numberOfItemsLabel)
    {
        this.itemDisplayPanel = itemDisplayPanel;
        this.categoryDisplayLabel = categoryDisplayLabel;
        this.numberOfItemsLabel = numberOfItemsLabel;

        this.itemDisplayPanel.BackColor = CreamBg;
        this.itemDisplayPanel.AutoScroll = true;
        this.itemDisplayPanel.SizeChanged += (_, _) => ResizeRows();

        StyleHeaderLabels();

        AppState.SelectedCategoryChanged -= AppState.ClearSelectedItem;
        AppState.SelectedCategoryChanged -= LoadItemsForSelectedCategory;
        AppState.SelectedItemChanged -= HighlightSelectedCards;

        AppState.SelectedCategoryChanged += AppState.ClearSelectedItem;
        AppState.SelectedCategoryChanged += LoadItemsForSelectedCategory;
        AppState.SelectedItemChanged += HighlightSelectedCards;

        LoadItemsForSelectedCategory();
    }

    private void StyleHeaderLabels()
    {
        if (categoryDisplayLabel != null)
        {
            categoryDisplayLabel.ForeColor = EspressoInk;
            categoryDisplayLabel.Font = new Font("Bahnschrift SemiCondensed", 15F, FontStyle.Bold);
        }

        if (numberOfItemsLabel != null)
        {
            numberOfItemsLabel.ForeColor = MutedInk;
            numberOfItemsLabel.Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Regular);
        }
    }

    private void ResizeRows()
    {
        CustomFunction.UpdateRowWidths(itemDisplayPanel);
        int rowWidth = Math.Max(260, itemDisplayPanel.ClientSize.Width - 20);
        foreach (Control ctrl in itemDisplayPanel.Controls)
        {
            if (ctrl is TableLayoutPanel row)
            {
                row.Width = rowWidth;
            }
        }
    }

    public void LoadItemsForSelectedCategory()
    {
        int selectedCategoryId = AppState.SelectedCategoryValue;
        CategoryRowData? category = DatabaseHelper.FetchCategoryById(selectedCategoryId);
        string categoryName = category?.CategoryName ?? "Menu";

        if (categoryDisplayLabel != null)
        {
            categoryDisplayLabel.Text = categoryName;
        }

        menuCards.Clear();

        itemDisplayPanel.SuspendLayout();
        try
        {
            for (int i = itemDisplayPanel.Controls.Count - 1; i >= 0; i--)
            {
                Control oldCtrl = itemDisplayPanel.Controls[i];
                itemDisplayPanel.Controls.RemoveAt(i);
                oldCtrl.Dispose();
            }

            var visibleItems = DatabaseHelper.FetchProducts(selectedCategoryId)
                .Where(p => p.show_item)
                .ToList();

            if (numberOfItemsLabel != null)
            {
                numberOfItemsLabel.Text = visibleItems.Count == 1
                    ? "Showing 1 item"
                    : $"Showing {visibleItems.Count} items";
            }

            if (visibleItems.Count == 0)
            {
                var emptyLabel = new Label
                {
                    Text = "No items available in this category.",
                    AutoSize = true,
                    ForeColor = MutedInk,
                    Font = new Font("Bahnschrift SemiCondensed", 10.5F, FontStyle.Bold),
                    Margin = new Padding(8, 12, 8, 8),
                };
                itemDisplayPanel.Controls.Add(emptyLabel);
                return;
            }

            int rowWidth = Math.Max(260, itemDisplayPanel.ClientSize.Width - 20);

            for (int i = 0; i < visibleItems.Count; i += 3)
            {
                var rowTable = new TableLayoutPanel
                {
                    Width = rowWidth,
                    Height = 250,
                    RowCount = 1,
                    ColumnCount = 3,
                    Margin = new Padding(0, 0, 0, 12),
                    BackColor = Color.Transparent,
                };

                rowTable.RowStyles.Clear();
                rowTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                rowTable.ColumnStyles.Clear();
                rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
                rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
                rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));

                for (int col = 0; col < 3 && (i + col) < visibleItems.Count; col++)
                {
                    ProductRowData item = visibleItems[i + col];
                    int catId = item.CategoryId ?? selectedCategoryId;
                    string tagText = string.IsNullOrWhiteSpace(item.CategoryName)
                        ? categoryName
                        : item.CategoryName;

                    var card = new MenuItemCard(
                        categoryId: catId,
                        itemId: item.Id,
                        name: item.ProductName,
                        price: item.Price,
                        tagText: tagText,
                        imagePath: item.ImagePath,
                        isAvailable: item.Available
                    );

                    card.ItemSelected += (_, iId) => OnCardSelected(iId);
                    card.AddClicked += (_, iId) => OnAddClicked(iId);

                    menuCards.Add(card);
                    rowTable.Controls.Add(card, col, 0);
                }

                itemDisplayPanel.Controls.Add(rowTable);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load menu items: {ex.Message}", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            itemDisplayPanel.ResumeLayout();
            HighlightSelectedCards();
        }

        if (itemDisplayPanel.Controls.Count > 0)
        {
            var firstRow = itemDisplayPanel.Controls[0];
            Debug.WriteLine($"First row bounds: {firstRow.Bounds}, Visible: {firstRow.Visible}, Cards: {firstRow.Controls.Count}");
        }
    }

    private void HighlightSelectedCards()
    {
        foreach (var card in menuCards)
        {
            bool isSelected = AppState.IsItemSelected(card.ItemId);
            card.SetSelected(isSelected);
        }
    }

    private void OnCardSelected(int itemId)
    {
        if (!DatabaseHelper.IsProductAvailable(itemId)) return;
        AppState.SetSelectedItem(itemId);
    }

    private void OnAddClicked(int itemId)
    {
        if (!DatabaseHelper.IsProductAvailable(itemId)) return;
        AppState.SetSelectedItem(itemId);
        AppState.AddToCart(itemId, 1);
    }
}

public class MenuItemCard : Panel
{
    public int CategoryId { get; }
    public int ItemId { get; }
    public bool IsAvailable { get; }
    public PictureBox IconBox { get; }

    public event Action<int, int>? ItemSelected;
    public event Action<int, int>? AddClicked;

    private static readonly Color CardSurface = Color.FromArgb(250, 246, 238);
    private static readonly Color SelectedSurface = Color.FromArgb(255, 251, 244);
    private static readonly Color UnavailableSurface = Color.FromArgb(236, 230, 218);
    private static readonly Color PhotoPlaceholderBg = Color.FromArgb(238, 230, 216);
    private static readonly Color EspressoInk = Color.FromArgb(43, 27, 18);
    private static readonly Color MutedInk = Color.FromArgb(110, 90, 75);
    private static readonly Color ChestnutBtn = Color.FromArgb(126, 59, 40);
    private static readonly Color TerracottaAccent = Color.FromArgb(217, 155, 130);
    private static readonly Color BorderWarm = Color.FromArgb(222, 212, 198);

    private readonly CustomButton _addButton;
    private readonly Label _nameLabel;
    private readonly Label _priceLabel;
    private readonly Label _metaLabel;
    private bool _isSelected;

    public MenuItemCard(
        int categoryId,
        int itemId,
        string name,
        decimal price,
        string tagText,
        string? imagePath,
        bool isAvailable = true)
    {
        CategoryId = categoryId;
        ItemId = itemId;
        IsAvailable = isAvailable;

        Dock = DockStyle.Fill;
        Margin = new Padding(6);
        BackColor = isAvailable ? CardSurface : UnavailableSurface;
        ForeColor = isAvailable ? EspressoInk : MutedInk;
        Cursor = isAvailable ? Cursors.Hand : Cursors.Default;

        Paint += OnPaintCardBorder;

        var cardGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 4,
            ColumnCount = 1,
            Padding = new Padding(8, 8, 8, 8),
            BackColor = Color.Transparent,
        };
        cardGrid.RowStyles.Clear();
        cardGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 54F));
        cardGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        cardGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        cardGrid.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        cardGrid.ColumnStyles.Clear();
        cardGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        // 1. Top image area
        IconBox = new PictureBox
        {
            Dock = DockStyle.Fill,
            SizeMode = PictureBoxSizeMode.Zoom,
            BackColor = PhotoPlaceholderBg,
            Margin = new Padding(0, 0, 0, 6),
            Cursor = isAvailable ? Cursors.Hand : Cursors.Default,
        };

        if (!string.IsNullOrWhiteSpace(imagePath))
        {
            string fullPath = Path.IsPathRooted(imagePath)
                ? imagePath
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imagePath);

            if (File.Exists(fullPath))
            {
                IconBox.ImageLocation = fullPath;
            }
        }

        cardGrid.Controls.Add(IconBox, 0, 0);

        // 2. Title (left) + Price (right) row
        var titlePriceRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
        };
        titlePriceRow.RowStyles.Clear();
        titlePriceRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        titlePriceRow.ColumnStyles.Clear();
        titlePriceRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        titlePriceRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

        _nameLabel = new Label
        {
            Text = name,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = isAvailable ? EspressoInk : MutedInk,
            Font = new Font("Bahnschrift SemiCondensed", 10.5F, FontStyle.Bold),
            AutoEllipsis = true,
            Margin = Padding.Empty,
            Cursor = isAvailable ? Cursors.Hand : Cursors.Default,
        };

        _priceLabel = new Label
        {
            Text = $"{price.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleRight,
            ForeColor = isAvailable ? EspressoInk : MutedInk,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
            AutoEllipsis = true,
            Margin = Padding.Empty,
            Cursor = isAvailable ? Cursors.Hand : Cursors.Default,
        };

        titlePriceRow.Controls.Add(_nameLabel, 0, 0);
        titlePriceRow.Controls.Add(_priceLabel, 1, 0);
        cardGrid.Controls.Add(titlePriceRow, 0, 1);

        // 3. Rating / Category metadata row
        _metaLabel = new Label
        {
            Text = $"★ 4.8 • {tagText}",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = MutedInk,
            Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
            AutoEllipsis = true,
            Margin = new Padding(0, 0, 0, 4),
            Cursor = isAvailable ? Cursors.Hand : Cursors.Default,
        };
        cardGrid.Controls.Add(_metaLabel, 0, 2);

        // 4. Full-width "+ Add" button
        _addButton = new CustomButton
        {
            Text = isAvailable ? "+ Add" : "Unavailable",
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 2, 0, 0),
            BorderRadius = 8,
            BackColor = isAvailable ? ChestnutBtn : TerracottaAccent,
            ForeColor = isAvailable ? Color.White : EspressoInk,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
            Enabled = isAvailable,
        };
        _addButton.Click += (_, _) =>
        {
            if (IsAvailable)
            {
                AddClicked?.Invoke(CategoryId, ItemId);
            }
        };
        cardGrid.Controls.Add(_addButton, 0, 3);

        Controls.Add(cardGrid);

        if (isAvailable)
        {
            void OnCardClick(object? sender, EventArgs e) => ItemSelected?.Invoke(CategoryId, ItemId);
            Click += OnCardClick;
            cardGrid.Click += OnCardClick;
            titlePriceRow.Click += OnCardClick;
            IconBox.Click += OnCardClick;
            _nameLabel.Click += OnCardClick;
            _priceLabel.Click += OnCardClick;
            _metaLabel.Click += OnCardClick;
        }
    }

    public void SetSelected(bool isSelected)
    {
        _isSelected = isSelected && IsAvailable;
        BackColor = !IsAvailable
            ? UnavailableSurface
            : (_isSelected ? SelectedSurface : CardSurface);

        _nameLabel.ForeColor = IsAvailable ? EspressoInk : MutedInk;
        _priceLabel.ForeColor = IsAvailable ? EspressoInk : MutedInk;
        _metaLabel.ForeColor = _isSelected ? ChestnutBtn : MutedInk;
        Invalidate();
    }

    private void OnPaintCardBorder(object? sender, PaintEventArgs e)
    {
        int w = ClientSize.Width - 2;
        int h = ClientSize.Height - 2;
        if (w <= 0 || h <= 0) return;

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        Color borderCol = _isSelected ? ChestnutBtn : BorderWarm;
        float thickness = _isSelected ? 2.5F : 1.5F;

        using var pen = new Pen(borderCol, thickness)
        {
            Alignment = PenAlignment.Inset
        };
        e.Graphics.DrawRectangle(pen, 1, 1, w, h);
    }
}