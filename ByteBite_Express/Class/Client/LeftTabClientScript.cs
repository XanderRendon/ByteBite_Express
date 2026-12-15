using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ByteBite_Express;
using ByteBite_Express.Class.CustomComponent;
using MySql.Data.MySqlClient;

public class LeftTabClientScript
{
    private CustomFlowPanel categoryBtnTable = new CustomFlowPanel();
    private readonly List<CategoryButtonEntry> categoryButtons = new();

    private static readonly Color NormalBack = Color.FromArgb(250, 246, 238);     // CardSurface
    private static readonly Color SelectedBack = Color.FromArgb(126, 59, 40);    // ChestnutBtn
    private static readonly Color NormalFore = Color.FromArgb(43, 27, 18);      // EspressoInk
    private static readonly Color SelectedFore = Color.FromArgb(250, 246, 238);  // CardSurface

    private sealed class CategoryButtonEntry
    {
        public int CategoryId { get; init; }
        public CustomButton Button { get; init; } = null!;
    }

    public void Run(CustomFlowPanel categoryBtnTable)
    {
        this.categoryBtnTable = categoryBtnTable;
        this.categoryBtnTable.AutoScroll = true;
        this.categoryBtnTable.SizeChanged -= CategoryBtnTable_SizeChanged;
        this.categoryBtnTable.SizeChanged += CategoryBtnTable_SizeChanged;

        LoadCategoryButtons();
    }

    private void CategoryBtnTable_SizeChanged(object? sender, EventArgs e)
    {
        ResizeCategoryButtons();
    }

    private void ResizeCategoryButtons()
    {
        int targetWidth = Math.Max(100, categoryBtnTable.ClientSize.Width - 16);
        foreach (var entry in categoryButtons)
        {
            entry.Button.Width = targetWidth;
        }
    }

    private void LoadCategoryButtons()
    {
        categoryBtnTable.SuspendLayout();
        categoryBtnTable.Controls.Clear();
        categoryButtons.Clear();

        try
        {
            var categories = DatabaseHelper.FetchCategoriesOrderById();
            int buttonWidth = Math.Max(100, categoryBtnTable.ClientSize.Width - 16);

            foreach (var cat in categories)
            {
                int catId = cat.Id;
                string catName = string.IsNullOrWhiteSpace(cat.CategoryName)
                    ? "Uncategorized"
                    : cat.CategoryName;

                var btn = new CustomButton
                {
                    Text = catName,
                    Width = buttonWidth,
                    Height = 46,
                    Margin = new Padding(4, 4, 4, 4),
                    BorderRadius = 10,
                    BackColor = NormalBack,
                    ForeColor = NormalFore,
                    Font = new Font("Bahnschrift SemiCondensed", 10.5F, FontStyle.Bold),
                };

                btn.Click += (_, _) =>
                {
                    AppState.SelectedCategoryValue = catId;
                    HighlightSelectedCategory(catId);
                };

                categoryButtons.Add(new CategoryButtonEntry
                {
                    CategoryId = catId,
                    Button = btn
                });

                categoryBtnTable.Controls.Add(btn);
            }

            if (categoryButtons.Count > 0)
            {
                int activeId = AppState.SelectedCategoryValue is int currentId && currentId > 0
                    ? currentId
                    : categoryButtons[0].CategoryId;

                AppState.SelectedCategoryValue = activeId;
                HighlightSelectedCategory(activeId);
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
            ResizeCategoryButtons();
        }
    }

    private void HighlightSelectedCategory(int selectedId)
    {
        foreach (var entry in categoryButtons)
        {
            bool isSelected = entry.CategoryId == selectedId;
            entry.Button.BackColor = isSelected ? SelectedBack : NormalBack;
            entry.Button.ForeColor = isSelected ? SelectedFore : NormalFore;
            entry.Button.Invalidate();
        }
    }
}
