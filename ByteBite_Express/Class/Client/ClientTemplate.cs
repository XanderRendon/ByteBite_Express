using System;
using System.Drawing;
using System.Windows.Forms;

public class CategoryButtonTemplate : TouchTriggerButton {
    public int CategoryId { get;}
    public event Action<int>? ItemSelected;
    public CategoryButtonTemplate(int id, string name) {
        CategoryId = id;
        Text = name;
        Dock = DockStyle.Fill;
        BackColor = Color.FromArgb(219, 196, 165);
        ForeColor = Color.FromArgb(176, 60, 60);
        void OnClick(object? s, EventArgs e) => ItemSelected?.Invoke(CategoryId);
        Click += OnClick;
    }
    public void SetSelected(bool isSelected, Color normalBack, Color selectedBack, Color normalFore, Color selectedFore) {
        Color cardBack = isSelected ? selectedBack : normalBack;
        Color textColor = isSelected ? selectedFore : normalFore;
        BackColor = cardBack;
        ForeColor = textColor;
    }
}
public class MenuItemCard : Panel
{
    public int CategoryId { get; }
    public int ItemId { get; }
    public bool IsAvailable { get; }
    public PictureBox IconBox { get; }
    public event Action<int, int>? ItemSelected;

    public MenuItemCard(int categoryId, int itemId, string name, int price, string? imagePath, bool isAvailable = true)
    {
        CategoryId = categoryId;
        ItemId = itemId;
        IsAvailable = isAvailable;

        Color cardBack = isAvailable
            ? Color.FromArgb(250, 246, 218)
            : Color.FromArgb(226, 220, 206); // slightly muted when unavailable
        Color labelBack = isAvailable
            ? Color.FromArgb(250, 246, 238)
            : Color.FromArgb(216, 210, 196);
        Color textColor = isAvailable
            ? Color.FromArgb(43, 27, 18)
            : Color.FromArgb(130, 122, 114);

        Dock = DockStyle.Fill;
        Margin = new Padding(4);
        BackColor = cardBack;
        ForeColor = textColor;
        Cursor = isAvailable ? Cursors.Hand : Cursors.Default;

        var table = new TableLayoutPanel
        {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            Cursor = isAvailable ? Cursors.Hand : Cursors.Default
        };

        IconBox = new PictureBox
        {
            SizeMode = PictureBoxSizeMode.Zoom,
            Dock = DockStyle.Fill,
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

        var nameLabel = new Label
        {
            Text = name,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = isAvailable ? Cursors.Hand : Cursors.Default,
            BackColor = labelBack,
            ForeColor = textColor,
            Font = new Font("Bahnschrift SemiCondensed", 8F, FontStyle.Bold),
        };

        var priceLabel = new Label
        {
            Text = isAvailable ? price.ToString() : "Unavailable",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = isAvailable ? Cursors.Hand : Cursors.Default,
            BackColor = labelBack,
            ForeColor = textColor,
            Font = new Font("Bahnschrift SemiCondensed", 7F)
        };

        table.RowStyles.Clear();
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));

        table.Controls.Add(IconBox);
        table.Controls.Add(nameLabel);
        table.Controls.Add(priceLabel);
        Controls.Add(table);

        if (isAvailable)
        {
            void OnClick(object? s, EventArgs e) => ItemSelected?.Invoke(CategoryId, ItemId);
            Click += OnClick;
            table.Click += OnClick;
            IconBox.Click += OnClick;
            nameLabel.Click += OnClick;
            priceLabel.Click += OnClick;
        }
    }

    public void SetSelected(bool isSelected, Color normalBack, Color selectedBack, Color normalFore, Color selectedFore)
    {
        if (!IsAvailable) return;

        Color cardBack = isSelected ? selectedBack : normalBack;
        Color textColor = isSelected ? selectedFore : normalFore;

        BackColor = cardBack;
        ForeColor = textColor;

        foreach (Control child in CustomFunction.GetAllChildControls(this))
        {
            if (child is Label lbl)
            {
                lbl.BackColor = cardBack;
                lbl.ForeColor = textColor;
            }
        }
    }
}
