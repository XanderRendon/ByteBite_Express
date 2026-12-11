using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using ByteBite_Express;
using static ByteBite_Express.DatabaseHelper;

public sealed class DashboardPanel : Panel {
    // Hook these up in your manager view when you want custom actions or tab switches
    public event Action? ActiveOrdersClicked;
    public event Action? CompletedOrdersClicked;
    public event Action? LowStockAlertClicked;
    public event Action? OpenPurchaseHistoryClicked;
    private readonly Form? _mainWindow;
    private readonly TableLayoutPanel? _mainPanel;
    private readonly TableLayoutPanel? _subHeader;
    private Label _todaysSalesValue = null!;
    private Button _activeOrdersBtn = null!;
    private Button _completedTodayBtn = null!;
    private Button _lowStockBtn = null!;
    private Panel _chartCanvas = null!;
    private FlowLayoutPanel _recentFeedContainer = null!;
    private FlowLayoutPanel _topItemsContainer = null!;
    private List<DailySalesPoint> _salesTrend = new();
    private static readonly Color CreamBg = Color.FromArgb(245, 238, 224);
    private static readonly Color CardSurface = Color.FromArgb(250, 246, 238);
    private static readonly Color EspressoInk = Color.FromArgb(43, 27, 18);
    private static readonly Color TerracottaAccent = Color.FromArgb(217, 155, 130);
    private static readonly Color SageAccent = Color.FromArgb(65, 125, 95);
    private static readonly Color CrimsonAlert = Color.FromArgb(190, 58, 58);
    private static readonly Color BorderWarm = Color.FromArgb(210, 195, 175);
    public DashboardPanel(Form? mainWindow, TableLayoutPanel? mainPanel, TableLayoutPanel? subHeader) {
        _mainWindow = mainWindow;
        _mainPanel = mainPanel;
        _subHeader = subHeader;
        Dock = DockStyle.Fill;
        BackColor = CreamBg;
        BuildSubHeader();
        BuildLayout();
        RefreshDashboard();
    }
    private void BuildSubHeader() {
        if (_subHeader == null) return;
        var headerTable = new TableLayoutPanel {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
            BackColor = Color.Transparent,
        };
        headerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        var titleLabel = new Label {
            Text = "Manager Dashboard — Daily Overview",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 11.5F, FontStyle.Bold),
            ForeColor = EspressoInk,
        };
        headerTable.Controls.Add(titleLabel, 0, 0);
        var refreshBtn = new Button {
            Text = "Refresh",
            Dock = DockStyle.Fill,
            Margin = new Padding(4),
            FlatStyle = FlatStyle.Flat,
            BackColor = TerracottaAccent,
            ForeColor = EspressoInk,
            Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
        };
        refreshBtn.FlatAppearance.BorderSize = 0;
        refreshBtn.Click += (_, _) => RefreshDashboard();
        headerTable.Controls.Add(refreshBtn, 1, 0);

        if (_subHeader.ColumnCount > 1)
        {
            _subHeader.Controls.Add(headerTable, 1, 0);
        }
    }

    private void BuildLayout()
    {
        var rootGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            RowCount = 1,
            ColumnCount = 2,
            BackColor = CreamBg,
        };
        rootGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        rootGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        Controls.Add(rootGrid);

        // LEFT COLUMN: KPI Row + Sales Trend Chart + Top-Selling Items
        var leftCol = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            Margin = new Padding(0, 0, 8, 0),
        };
        leftCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 104F));
        leftCol.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        leftCol.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        rootGrid.Controls.Add(leftCol, 0, 0);

        // 1. Top KPI Summary Cards (4 tiles: Today's Sales, Active Orders btn, Completed Today btn, Stock Alert btn)
        var kpiGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 4,
            Margin = new Padding(0, 0, 0, 8),
        };
        kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        for (int i = 0; i < 4; i++)
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        leftCol.Controls.Add(kpiGrid, 0, 0);

        // Today's Sales card
        var salesCard = CreateKpiCardContainer(BorderWarm, CardSurface);
        var salesStack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            Padding = new Padding(8, 6, 8, 6),
        };
        salesStack.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        salesStack.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        salesCard.Controls.Add(salesStack);

        salesStack.Controls.Add(new Label
        {
            Text = "Today's Sales",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(110, 90, 75),
        }, 0, 0);

        _todaysSalesValue = new Label
        {
            Text = "$0.00",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 15F, FontStyle.Bold),
            ForeColor = EspressoInk,
            AutoEllipsis = true,
        };
        salesStack.Controls.Add(_todaysSalesValue, 0, 1);
        kpiGrid.Controls.Add(salesCard, 0, 0);

        // Active Orders button card
        _activeOrdersBtn = CreateKpiActionButton(
            "Active Orders", "0", SageAccent, Color.White,
            () => ActiveOrdersClicked?.Invoke());
        kpiGrid.Controls.Add(_activeOrdersBtn, 1, 0);

        // Completed Orders Today button card
        _completedTodayBtn = CreateKpiActionButton(
            "Completed Today", "0", TerracottaAccent, EspressoInk,
            () => CompletedOrdersClicked?.Invoke());
        kpiGrid.Controls.Add(_completedTodayBtn, 2, 0);

        // Low / Out-of-Stock Alerts button card
        _lowStockBtn = CreateKpiActionButton(
            "Low / Out of Stock", "0", CrimsonAlert, Color.White,
            () => LowStockAlertClicked?.Invoke());
        kpiGrid.Controls.Add(_lowStockBtn, 3, 0);

        // 2. Sales Trend Chart Card (Last 7 Days)
        var chartCard = CreateSectionCard("Sales Trend (Last 7 Days)", null, null, out var chartBody);
        _chartCanvas = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = CardSurface,
        };
        _chartCanvas.Paint += OnPaintSalesChart;
        _chartCanvas.Resize += (_, _) => _chartCanvas.Invalidate();
        chartBody.Controls.Add(_chartCanvas);
        leftCol.Controls.Add(chartCard, 0, 1);

        // 3. Top-Selling Items Card
        var topItemsCard = CreateSectionCard("Top-Selling Items", null, null, out var topItemsBody);
        _topItemsContainer = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = CardSurface,
        };
        topItemsBody.Controls.Add(_topItemsContainer);
        leftCol.Controls.Add(topItemsCard, 0, 2);

        // RIGHT COLUMN: Recent Purchases / Order Activity Feed
        var recentCard = CreateSectionCard(
            "Recent Purchases",
            "View History →",
            () => OpenPurchaseHistoryClicked?.Invoke(),
            out var recentBody);

        _recentFeedContainer = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = CardSurface,
        };
        recentBody.Controls.Add(_recentFeedContainer);
        rootGrid.Controls.Add(recentCard, 1, 0);
    }

    private Panel CreateKpiCardContainer(Color borderColor, Color backColor)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(4),
            BackColor = backColor,
        };
        panel.Paint += (s, e) =>
        {
            using var pen = new Pen(borderColor, 1.5F);
            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);
            e.Graphics.DrawRectangle(pen, rect);
        };
        return panel;
    }

    private Button CreateKpiActionButton(
        string title, string valueText, Color backColor, Color foreColor, Action onClick)
    {
        var btn = new Button
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(4),
            FlatStyle = FlatStyle.Flat,
            BackColor = backColor,
            ForeColor = foreColor,
            Text = $"{title}\n{valueText}",
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 11.5F, FontStyle.Bold),
            Cursor = Cursors.Hand,
        };
        btn.FlatAppearance.BorderSize = 0;
        btn.Click += (_, _) => onClick();
        return btn;
    }

    private Panel CreateSectionCard(
        string title, string? linkText, Action? onLinkClick, out Panel bodyPanel)
    {
        var card = CreateKpiCardContainer(BorderWarm, CardSurface);
        card.Margin = new Padding(4);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            Padding = new Padding(10, 8, 10, 8),
        };
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        card.Controls.Add(grid);

        var headerRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
        };
        headerRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        grid.Controls.Add(headerRow, 0, 0);

        headerRow.Controls.Add(new Label
        {
            Text = title,
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 11F, FontStyle.Bold),
            ForeColor = EspressoInk,
        }, 0, 0);

        if (!string.IsNullOrWhiteSpace(linkText) && onLinkClick != null)
        {
            var link = new LinkLabel
            {
                Text = linkText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                LinkColor = EspressoInk,
                ActiveLinkColor = CrimsonAlert,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            link.LinkClicked += (_, _) => onLinkClick();
            headerRow.Controls.Add(link, 1, 0);
        }

        bodyPanel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = CardSurface,
        };
        grid.Controls.Add(bodyPanel, 0, 1);

        return card;
    }

    public void RefreshDashboard()
    {
        try
        {
            DashboardSummaryData data = DatabaseHelper.FetchDashboardSummary();

            _todaysSalesValue.Text = $"${data.TodaysSales:0.00}";
            _activeOrdersBtn.Text = $"Active Orders\n{data.ActiveOrdersCount}";
            _completedTodayBtn.Text = $"Completed Today\n{data.CompletedOrdersTodayCount}";
            _lowStockBtn.Text = $"Low / Out of Stock\n{data.LowOrOutOfStockCount}";

            _salesTrend = data.Last7DaysSales;
            _chartCanvas.Invalidate();

            PopulateRecentActivity(data.RecentActivity);
            PopulateTopSellingItems(data.TopSellingItems);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load dashboard summary: {ex.Message}", "Database Error",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PopulateRecentActivity(List<RecentActivityEntry> entries)
    {
        _recentFeedContainer.SuspendLayout();
        _recentFeedContainer.Controls.Clear();

        if (entries.Count == 0)
        {
            _recentFeedContainer.Controls.Add(new Label
            {
                Text = "No recent order activity yet.",
                AutoSize = true,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F),
                ForeColor = Color.FromArgb(110, 90, 75),
                Margin = new Padding(4),
            });
        }
        else
        {
            int itemWidth = Math.Max(180, _recentFeedContainer.ClientSize.Width - 24);
            foreach (var entry in entries)
            {
                var row = new Panel
                {
                    Width = itemWidth,
                    Height = 52,
                    Margin = new Padding(0, 0, 0, 6),
                    BackColor = CreamBg,
                    Padding = new Padding(8, 4, 8, 4),
                };

                var lbl = new Label
                {
                    Dock = DockStyle.Fill,
                    Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                    ForeColor = EspressoInk,
                    Text = $"{entry.OrderNumber} • {entry.Status} (${entry.TotalAmount:0.00})\n" +
                           $"{entry.ItemCount} item(s)  •  {entry.Timestamp:MMM dd HH:mm}",
                };
                row.Controls.Add(lbl);
                _recentFeedContainer.Controls.Add(row);
            }
        }

        _recentFeedContainer.ResumeLayout();
    }

    private void PopulateTopSellingItems(List<TopSellingItemEntry> items)
    {
        _topItemsContainer.SuspendLayout();
        _topItemsContainer.Controls.Clear();

        if (items.Count == 0)
        {
            _topItemsContainer.Controls.Add(new Label
            {
                Text = "No completed sales recorded yet.",
                AutoSize = true,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F),
                ForeColor = Color.FromArgb(110, 90, 75),
                Margin = new Padding(4),
            });
        }
        else
        {
            int rowWidth = Math.Max(220, _topItemsContainer.ClientSize.Width - 24);
            int rank = 1;
            foreach (var item in items)
            {
                var row = new TableLayoutPanel
                {
                    Width = rowWidth,
                    Height = 32,
                    Margin = new Padding(0, 0, 0, 4),
                    BackColor = CreamBg,
                    RowCount = 1,
                    ColumnCount = 3,
                    Padding = new Padding(6, 0, 6, 0),
                };
                row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));

                row.Controls.Add(new Label
                {
                    Text = $"#{rank}  {item.ProductName}",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                    ForeColor = EspressoInk,
                    AutoEllipsis = true,
                }, 0, 0);

                row.Controls.Add(new Label
                {
                    Text = $"{item.TotalQuantity} sold",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
                    ForeColor = SageAccent,
                }, 1, 0);

                row.Controls.Add(new Label
                {
                    Text = $"${item.TotalRevenue:0.00}",
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleRight,
                    Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                    ForeColor = EspressoInk,
                }, 2, 0);

                _topItemsContainer.Controls.Add(row);
                rank++;
            }
        }

        _topItemsContainer.ResumeLayout();
    }

    private void OnPaintSalesChart(object? sender, PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(CardSurface);

        if (_salesTrend.Count == 0) return;

        int leftPad = 44;
        int rightPad = 16;
        int topPad = 14;
        int bottomPad = 24;

        int plotW = Math.Max(40, _chartCanvas.Width - leftPad - rightPad);
        int plotH = Math.Max(40, _chartCanvas.Height - topPad - bottomPad);

        decimal maxVal = _salesTrend.Max(p => p.TotalSales);
        if (maxVal <= 0m) maxVal = 10m;

        using var axisPen = new Pen(BorderWarm, 1F);
        g.DrawLine(axisPen, leftPad, topPad + plotH, leftPad + plotW, topPad + plotH);

        int count = _salesTrend.Count;
        float stepX = count > 1 ? plotW / (float)(count - 1) : plotW;
        var points = new PointF[count];

        using var labelFont = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold);
        using var labelBrush = new SolidBrush(EspressoInk);

        for (int i = 0; i < count; i++)
        {
            float x = count > 1 ? leftPad + i * stepX : leftPad + plotW / 2f;
            float ratio = (float)(_salesTrend[i].TotalSales / maxVal);
            float y = topPad + plotH - (ratio * (plotH - 8));
            points[i] = new PointF(x, y);

            string dayText = _salesTrend[i].Label;
            SizeF textSize = g.MeasureString(dayText, labelFont);
            g.DrawString(dayText, labelFont, labelBrush,
                x - textSize.Width / 2f, topPad + plotH + 4);
        }

        if (count > 1)
        {
            using var linePen = new Pen(TerracottaAccent, 2.5F);
            g.DrawLines(linePen, points);
        }

        using var dotBrush = new SolidBrush(EspressoInk);
        foreach (var pt in points)
        {
            g.FillEllipse(dotBrush, pt.X - 3.5F, pt.Y - 3.5F, 7F, 7F);
        }
    }
}