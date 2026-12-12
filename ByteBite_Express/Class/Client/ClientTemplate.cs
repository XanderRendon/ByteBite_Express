using System;
using System.Drawing;
using System.Globalization;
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
public class CartItemCard : Panel
{
    public int ItemId { get; }
    public double TotalPrice { get; }
    public event Action<int>? ItemSelected;
    public TableLayoutPanel table;
    public CartItemCard(int itemId, string name, double price, int quantity)
    {
        ItemId = itemId;
        TotalPrice = price * quantity;
        Height = 42;
        Margin = new Padding(4);
        Cursor = Cursors.Hand;
        BackColor = Color.FromArgb(230, 240, 230);

        table = new TableLayoutPanel {
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 4,
            Cursor = Cursors.Hand,
            Padding = new Padding(4, 4, 4, 4)
        };
        table.Paint += borderLine_Paint;
        table.ColumnStyles.Clear();
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));

        var quantityLabel = new Label {
            Text = quantity.ToString() + "x",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            ForeColor = Color.FromArgb(107, 89, 76),
            Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
        };
        table.Controls.Add(quantityLabel, 0, 0);

        var nameLabel = new Label {
            Text = name,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Cursor = Cursors.Hand,
            ForeColor = Color.FromArgb(107, 89, 76),
            Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
        };
        table.Controls.Add(nameLabel, 1, 0);

        var priceLabel = new Label {
            Text = (price * quantity).ToString("#,##0.00", CultureInfo.CurrentCulture) + " PHP",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            Cursor = Cursors.Hand,
            ForeColor = Color.FromArgb(107, 89, 76),
            Font = new Font("Bahnschrift SemiCondensed", 9F)
        };
        table.Controls.Add(priceLabel, 2, 0);
        Controls.Add(table);
        void OnClick(object? s, EventArgs e) => ItemSelected?.Invoke(ItemId);
        Click += OnClick;
        table.Click += OnClick;
        nameLabel.Click += OnClick;
        priceLabel.Click += OnClick;
    }
    public double GetTotalPrice() {
        return TotalPrice;
    }
    private void borderLine_Paint(object sender, PaintEventArgs e) {
        int w = table.ClientSize.Width - 2;
        int h = table.ClientSize.Height - 2;
        if (w <= 0 || h <= 0) return;
        using var borderPen = new Pen(Color.FromArgb(68, 86, 70), 2F) {
            Alignment = System.Drawing.Drawing2D.PenAlignment.Inset
        };
        e.Graphics.DrawRectangle(borderPen, 1, 1, w, h);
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
            SizeMode = PictureBoxSizeMode.StretchImage,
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