using System.Diagnostics;
using MySql.Data.MySqlClient;
using static ByteBite_Express.DatabaseHelper;

namespace ByteBite_Express
{
    public partial class Form1 : Form
    {
        private readonly List<CategoryButtonTemplate> categoryButtons = new();
        private readonly List<MenuItemCard> menuCards = new();
        private readonly Color _normalBackColor = Color.FromArgb(250, 246, 218);
        private readonly Color _selectedBackColor = Color.FromArgb(217, 155, 130);
        private readonly Color _normalForeColor = Color.FromArgb(217, 155, 130);
        private readonly Color _selectedForeColor = Color.FromArgb(250, 246, 218);
        public Form1()
        {
            InitializeComponent();
            AppState.SelectedCategoryChanged += AppState.ClearSelectedItem;
            AppState.SelectedCategoryChanged += LoadItemsForSelectedCategory;
            AppState.SelectedItemChanged += LoadItemsForSelectedCategory;
            ItemDisplayTable.HorizontalScroll.Maximum = 0;
            ItemDisplayTable.AutoScroll = true;
            ItemDisplayTable.SizeChanged += (s, e) => CustomFunction.UpdateRowWidths(ItemDisplayTable);
            LoadCategoryButtons(CategoryBtnTable);
        }
        private void LoadCategoryButtons(TableLayoutPanel categoryTable) {
            CustomFunction.ClearColumnControls(categoryTable, 0);
            categoryButtons.Clear();

            categoryTable.SuspendLayout();
            try {
                using var conn = DatabaseHelper.GetConnection();
                conn.Open();
                const string sql = "SELECT id, category_name FROM categories ORDER BY id ASC LIMIT 6;";
                using var cmd = new MySqlCommand(sql, conn);
                using var reader = cmd.ExecuteReader();
                int rowIndex = 0;
                while (reader.Read() && rowIndex < 6) {
                    int catId = reader.GetInt32("id");
                    string catName = reader.GetString("category_name");

                    var btn = new CategoryButtonTemplate(catId, catName);
                    btn.ItemSelected += selectedId => {
                        AppState.SelectedCategoryValue = selectedId;
                        HighlightSelectedCategory(selectedId);
                    };
                    categoryButtons.Add(btn);
                    categoryTable.Controls.Add(btn, 0, rowIndex);
                    rowIndex++;
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Failed to load categories: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally {
                categoryTable.ResumeLayout();
            }
        }
        private void HighlightSelectedCategory(int selectedId) {
            Color normalBack = Color.FromArgb(219, 196, 165);
            Color selectedBack = Color.FromArgb(176, 60, 60);
            Color normalFore = Color.FromArgb(176, 60, 60);
            Color selectedFore = Color.FromArgb(250, 246, 238);
            foreach (var btn in categoryButtons) {
                btn.SetSelected(btn.CategoryId == selectedId, normalBack, selectedBack, normalFore, selectedFore);
            }
        }

        public void LoadItemsForSelectedCategory()
        {
            int selectedCategoryId = AppState.SelectedCategoryValue;
            menuCards.Clear();

            ItemDisplayTable.SuspendLayout();
            try
            {
                for (int i = ItemDisplayTable.Controls.Count - 1; i >= 0; i--)
                {
                    Control oldCtrl = ItemDisplayTable.Controls[i];
                    ItemDisplayTable.Controls.RemoveAt(i);
                    oldCtrl.Dispose();
                }

                var visibleItems = DatabaseHelper.FetchProducts(selectedCategoryId)
                    .Where(p => p.show_item)
                    .ToList();

                if (visibleItems.Count == 0) return;

                int rowWidth = Math.Max(
                    240,
                    ItemDisplayTable.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - 24
                );

                for (int i = 0; i < visibleItems.Count; i += 3)
                {
                    var rowTable = new TableLayoutPanel
                    {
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

                    for (int col = 0; col < 3 && (i + col) < visibleItems.Count; col++)
                    {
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
                        if (item.Available)
                        {
                            card.ItemSelected += (cId, iId) =>
                            {
                                AppState.SetSelectedItem(cId, iId);
                            };
                        }
                        menuCards.Add(card);
                        rowTable.Controls.Add(card, col, 0);
                    }

                    ItemDisplayTable.Controls.Add(rowTable);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load menu items: {ex.Message}", "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ItemDisplayTable.ResumeLayout();
            }
            Debug.WriteLine($"Loaded {menuCards.Count} menu items for category {selectedCategoryId}");
            Debug.WriteLine($"Flow size: {ItemDisplayTable.ClientSize}, Visible: {ItemDisplayTable.Visible}, Controls: {ItemDisplayTable.Controls.Count}");
            if (ItemDisplayTable.Controls.Count > 0)
            {
                var firstRow = ItemDisplayTable.Controls[0];
                Debug.WriteLine($"First row bounds: {firstRow.Bounds}, Visible: {firstRow.Visible}, Cards: {firstRow.Controls.Count}");
            }
            foreach (Control control in CustomFunction.GetAllChildControls(ItemDisplayTable))
            {
                if (control is MenuItemCard card)
                {
                    bool isSelected = AppState.IsItemSelected(card.CategoryId, card.ItemId);
                    card.SetSelected(isSelected, _normalBackColor, _selectedBackColor, _normalForeColor, _selectedForeColor);
                }
            }
        }
        private void SwitchWindow_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
        }
    }
}
