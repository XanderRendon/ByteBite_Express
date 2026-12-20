using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using ByteBite_Express;

public sealed class OrderDetailsForm : Form
{
    public OrderDetailsForm(DatabaseHelper.OrderQueueRowData order)
    {
        Text = $"Order Details - {order.OrderNumber}";
        Size = new Size(460, 420);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        BackColor = Color.FromArgb(245, 238, 224);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(14),
            RowCount = 4,
            ColumnCount = 1,
        };
        root.RowStyles.Add(new RowStyle(SizeType.Percent,15F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
        Controls.Add(root);

        // Header info: Order ID, Date & Time, Status
        var headerLabel = new Label
        {
            Text = $"Order: {order.OrderNumber}   |   Status: {order.Status}\n" +
                   $"Date & Time: {order.CreatedAt:yyyy-MM-dd HH:mm:ss}",
            AutoSize = true,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 8),
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
            ForeColor = Color.FromArgb(43, 27, 18),
        };
        root.Controls.Add(headerLabel, 0, 0);

        // Customer comment box
        string noteText = string.IsNullOrWhiteSpace(order.CustomerNote)
            ? "(No customer comment)"
            : order.CustomerNote.Trim();

        var noteBox = new TextBox
        {
            Text = $"Customer Comment:\r\n{noteText}",
            ReadOnly = true,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            Height = 72,
            Dock = DockStyle.Top,
            Margin = new Padding(0, 0, 0, 8),
            BackColor = Color.FromArgb(250, 246, 238),
            ForeColor = Color.FromArgb(43, 27, 18),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Bahnschrift SemiCondensed", 9.5F),
        };
        root.Controls.Add(noteBox, 0, 1);

        // Line items breakdown
        var itemsGrid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            RowHeadersVisible = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.FromArgb(250, 246, 238),
            BorderStyle = BorderStyle.FixedSingle,
            Font = new Font("Bahnschrift SemiCondensed", 9.5F),
        };
        itemsGrid.Columns.Add("Item", "Item");
        itemsGrid.Columns.Add("Qty", "Qty");
        itemsGrid.Columns.Add("UnitPrice", "Unit Price");
        itemsGrid.Columns.Add("LineTotal", "Subtotal");

        itemsGrid.Columns["Qty"].FillWeight = 20;
        itemsGrid.Columns["UnitPrice"].FillWeight = 25;
        itemsGrid.Columns["LineTotal"].FillWeight = 25;
        itemsGrid.Columns["Item"].FillWeight = 50;

        foreach (var item in order.Items)
        {
            itemsGrid.Rows.Add(
                item.ProductName,
                $"{item.Quantity}x",
                $"{item.UnitPrice.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP",
                $"{item.LineTotal.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP"
            );
        }
        root.Controls.Add(itemsGrid, 0, 2);

        // Footer: Total + Close button
        var footerPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
            Margin = new Padding(0, 8, 0, 0),
        };
        footerPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        footerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        footerPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        root.Controls.Add(footerPanel, 0, 3);

        var totalLabel = new Label
        {
            Text = $"Total: {order.TotalAmount.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 11F, FontStyle.Bold),
            ForeColor = Color.FromArgb(43, 27, 18),
        };
        footerPanel.Controls.Add(totalLabel, 0, 0);

        var closeBtn = new Button
        {
            Text = "Close",
            Dock = DockStyle.Fill,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(107, 89, 76),
            ForeColor = Color.White,
            Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
        };
        closeBtn.FlatAppearance.BorderSize = 0;
        closeBtn.Click += (_, _) => Close();
        footerPanel.Controls.Add(closeBtn, 1, 0);
    }
}