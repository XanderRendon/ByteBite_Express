using System;
using System.Diagnostics;
using System.Windows.Forms;
using ByteBite_Express;
using MySql.Data.MySqlClient;
using static ByteBite_Express.DatabaseHelper;

public class MiddleTabClientScript {
    private Label? categoryDisplayLabel;
    private readonly List<MenuItemCard> menuCards = new();
    private CustomFlowPanel itemDisplayPanel = new CustomFlowPanel();
    private readonly Color _normalBackColor = Color.FromArgb(250, 246, 218);
    private readonly Color _selectedBackColor = Color.FromArgb(217, 155, 130);
    private readonly Color _normalForeColor = Color.FromArgb(217, 155, 130);
    private readonly Color _selectedForeColor = Color.FromArgb(250, 246, 218);
    public void Run(CustomFlowPanel itemDisplayPanel, Label categoryDisplayLabel) {
        this.itemDisplayPanel = itemDisplayPanel;
        this.categoryDisplayLabel = categoryDisplayLabel;
        itemDisplayPanel.SizeChanged += (s, e) => CustomFunction.UpdateRowWidths(itemDisplayPanel);
        AppState.SelectedCategoryChanged += AppState.ClearSelectedItem;
        AppState.SelectedCategoryChanged += LoadItemsForSelectedCategory;
        AppState.SelectedItemChanged += LoadItemsForSelectedCategory;
        LoadItemsForSelectedCategory();
    }
    public void LoadItemsForSelectedCategory() {
        int selectedCategoryId = AppState.SelectedCategoryValue;
        CategoryRowData? category = DatabaseHelper.FetchCategoryById(AppState.SelectedCategoryValue);
        if (category != null && categoryDisplayLabel != null) {
            categoryDisplayLabel.Text = category.CategoryName;
        }
        menuCards.Clear();

        itemDisplayPanel.SuspendLayout();
        try {
            for (int i = itemDisplayPanel.Controls.Count - 1; i >= 0; i--) {
                Control oldCtrl = itemDisplayPanel.Controls[i];
                itemDisplayPanel.Controls.RemoveAt(i);
                oldCtrl.Dispose();
            }

            var visibleItems = DatabaseHelper.FetchProducts(selectedCategoryId)
                .Where(p => p.show_item)
                .ToList();

            if (visibleItems.Count == 0) return;

            int rowWidth = Math.Max(240, itemDisplayPanel.ClientSize.Width - 16);

            for (int i = 0; i < visibleItems.Count; i += 3) {
                var rowTable = new TableLayoutPanel {
                    Width = rowWidth,
                    Height = 150,
                    RowCount = 1,
                    ColumnCount = 3,
                    Margin = new Padding(0, 0, 0, 8),
                    BackColor = Color.Transparent,
                };

                rowTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
                rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));
                rowTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333F));

                for (int col = 0; col < 3 && (i + col) < visibleItems.Count; col++) {
                    ProductRowData item = visibleItems[i + col];
                    int roundedPrice = Convert.ToInt32(Math.Round(item.Price));
                    int catId = item.CategoryId ?? selectedCategoryId;

                    var card = new MenuItemCard(
                        categoryId: catId,
                        itemId: item.Id,
                        name: item.ProductName,
                        price: roundedPrice,
                        imagePath: item.ImagePath,
                        isAvailable: item.Available
                    );
                    if (item.Available) {
                        card.ItemSelected += (cId, iId) => {OnCardSelected(cId, iId);};
                    }
                    menuCards.Add(card);
                    rowTable.Controls.Add(card, col, 0);
                }
                itemDisplayPanel.Controls.Add(rowTable);
            }
        }
        catch (Exception ex) {
            MessageBox.Show($"Failed to load menu items: {ex.Message}", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally {
            itemDisplayPanel.ResumeLayout();
        }
        Debug.WriteLine($"Loaded {menuCards.Count} menu items for category {selectedCategoryId}");
        Debug.WriteLine($"Flow size: {itemDisplayPanel.ClientSize}, Visible: {itemDisplayPanel.Visible}, Controls: {itemDisplayPanel.Controls.Count}");
        if (itemDisplayPanel.Controls.Count > 0) {
            var firstRow = itemDisplayPanel.Controls[0];
            Debug.WriteLine($"First row bounds: {firstRow.Bounds}, Visible: {firstRow.Visible}, Cards: {firstRow.Controls.Count}");
        }
        foreach (Control control in CustomFunction.GetAllChildControls(itemDisplayPanel)) {
            if (control is MenuItemCard card) {
                bool isSelected = AppState.IsItemSelected(card.CategoryId, card.ItemId);
                card.SetSelected(isSelected, _normalBackColor, _selectedBackColor, _normalForeColor, _selectedForeColor);
            }
        }
    }

    private void OnCardSelected(int categoryId, int itemId) {
        if (!DatabaseHelper.IsProductAvailable(itemId)) return;
        if (AppState.IsSameSelection(categoryId, itemId)) {
            Debug.WriteLine($"Item added to Cart: {AppState.SelectedItem[0]}, {AppState.SelectedItem[1]}");
            AppState.AddToCart(itemId, 1);
        }
        else {
            AppState.SetSelectedItem(categoryId, itemId);
            Debug.WriteLine($"Category: {AppState.SelectedItem[0]}, Item: {AppState.SelectedItem[1]}");
        }
    }
}