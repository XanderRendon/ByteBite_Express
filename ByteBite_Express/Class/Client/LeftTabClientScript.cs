using System;
using System.Drawing;
using System.Windows.Forms;
using ByteBite_Express;
using MySql.Data.MySqlClient;
using static ByteBite_Express.DatabaseHelper;

public class LeftTabClientScript
{
    private TableLayoutPanel categoryBtnTable = new TableLayoutPanel();
    private readonly List<CategoryButtonTemplate> categoryButtons = new();
    public void Run(TableLayoutPanel categoryBtnTable) {
        this.categoryBtnTable = categoryBtnTable;
        LoadCategoryButtons();
    }
    private void LoadCategoryButtons()
    {
        CustomFunction.ClearColumnControls(categoryBtnTable, 0);
        categoryButtons.Clear();

        categoryBtnTable.SuspendLayout();
        try
        {
            using var conn = DatabaseHelper.GetConnection();
            conn.Open();
            const string sql = "SELECT id, category_name FROM categories ORDER BY id ASC LIMIT 6;";
            using var cmd = new MySqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            int rowIndex = 0;
            while (reader.Read() && rowIndex < 6)
            {
                int catId = reader.GetInt32("id");
                string catName = reader.GetString("category_name");

                var btn = new CategoryButtonTemplate(catId, catName);
                btn.ItemSelected += selectedId => {
                    AppState.SelectedCategoryValue = selectedId;
                    HighlightSelectedCategory(selectedId);
                };
                categoryButtons.Add(btn);
                categoryBtnTable.Controls.Add(btn, 0, rowIndex);
                rowIndex++;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load categories: {ex.Message}", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            categoryBtnTable.ResumeLayout();
        }
    }
    private void HighlightSelectedCategory(int selectedId)
    {
        Color normalBack = Color.FromArgb(219, 196, 165);
        Color selectedBack = Color.FromArgb(176, 60, 60);
        Color normalFore = Color.FromArgb(176, 60, 60);
        Color selectedFore = Color.FromArgb(250, 246, 238);
        foreach (var btn in categoryButtons) {
            btn.SetSelected(btn.CategoryId == selectedId, normalBack, selectedBack, normalFore, selectedFore);
        }
    }
}

