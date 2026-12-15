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



