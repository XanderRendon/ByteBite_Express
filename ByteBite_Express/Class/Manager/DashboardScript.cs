using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using ByteBite_Express;
using ByteBite_Express.Class.CustomComponent;
using static ByteBite_Express.DatabaseHelper;

public sealed class DashboardPanel : Panel
{
    // Hook these up in your manager view when you want custom actions or tab switches
    public event Action? ActiveOrdersClicked;
    public event Action? CompletedOrdersClicked;
    public event Action? LowStockAlertClicked;
    public event Action? OpenPurchaseHistoryClicked;

    private readonly Form? _mainWindow;
    private readonly TableLayoutPanel? _mainPanel;
    private readonly TableLayoutPanel? _subHeader;

    private Label _todaysSalesValue = null!;
    private CustomButton _activeOrdersBtn = null!;
    private CustomButton _completedTodayBtn = null!;
    private CustomButton _lowStockBtn = null!;
    private Panel _chartCanvas = null!;
    private CustomFlowPanel _recentFeedContainer = null!;
    private CustomFlowPanel _topItemsContainer = null!;

    private List<DailySalesPoint> _salesTrend = new();

    private static readonly Color CreamBg = Color.FromArgb(245, 238, 224);
    private static readonly Color CardSurface = Color.FromArgb(250, 246, 238);
    private static readonly Color EspressoInk = Color.FromArgb(43, 27, 18);
    private static readonly Color MutedInk = Color.FromArgb(110, 90, 75);
    private static readonly Color TerracottaAccent = Color.FromArgb(217, 155, 130);
    private static readonly Color ChestnutBtn = Color.FromArgb(126, 59, 40);
    private static readonly Color SageAccent = Color.FromArgb(65, 125, 95);
    private static readonly Color CrimsonAlert = Color.FromArgb(190, 58, 58);
    private static readonly Color BorderWarm = Color.FromArgb(222, 212, 198);

    public DashboardPanel(Form? mainWindow, TableLayoutPanel? mainPanel, TableLayoutPanel? subHeader)
    {
        _mainWindow = mainWindow;
        _mainPanel = mainPanel;
        _subHeader = subHeader;
        Dock = DockStyle.Fill;
        BackColor = CreamBg;

        BuildSubHeader();
        BuildLayout();
        RefreshDashboard();
    }

    private void BuildSubHeader()
    {
        if (_subHeader == null) return;

        var headerTable = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(8, 4, 8, 4),
        };
        headerTable.RowStyles.Clear();
        headerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerTable.ColumnStyles.Clear();
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
        headerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));

        var titleLabel = new Label
        {
            Text = "Manager Dashboard — Daily Overview",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 11.5F, FontStyle.Bold),
            ForeColor = EspressoInk,
        };
        headerTable.Controls.Add(titleLabel, 0, 0);

        var refreshBtn = new CustomButton
        {
            Text = "Refresh",
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 4, 0, 4),
            BorderRadius = 10,
            BackColor = ChestnutBtn,
            ForeColor = Color.White,
            Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
        };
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
            Padding = new Padding(10),
            RowCount = 1,
            ColumnCount = 2,
            BackColor = CreamBg,
        };
        rootGrid.RowStyles.Clear();
        rootGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootGrid.ColumnStyles.Clear();
        rootGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
        rootGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        Controls.Add(rootGrid);

        // LEFT COLUMN: KPI Row + Sales Trend Chart + Top-Selling Items
        var leftCol = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 3,
            ColumnCount = 1,
            Margin = new Padding(0, 0, 6, 0),
        };
        leftCol.RowStyles.Clear();
        leftCol.RowStyles.Add(new RowStyle(SizeType.Absolute, 102F));
        leftCol.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
        leftCol.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
        leftCol.ColumnStyles.Clear();
        leftCol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootGrid.Controls.Add(leftCol, 0, 0);

        // 1. Top KPI Summary Cards
        var kpiGrid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 4,
            Margin = new Padding(0, 0, 0, 6),
        };
        kpiGrid.RowStyles.Clear();
        kpiGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        kpiGrid.ColumnStyles.Clear();
        for (int i = 0; i < 4; i++)
            kpiGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        leftCol.Controls.Add(kpiGrid, 0, 0);

        // Today's Sales card
        var salesCard = CreateCardContainer(CardSurface, new Padding(4));
        var salesStack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            Padding = new Padding(10, 6, 10, 6),
        };
        salesStack.RowStyles.Clear();
        salesStack.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        salesStack.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        salesStack.ColumnStyles.Clear();
        salesStack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        salesCard.Controls.Add(salesStack);

        salesStack.Controls.Add(new Label
        {
            Text = "Today's Sales",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
            ForeColor = MutedInk,
        }, 0, 0);

        _todaysSalesValue = new Label
        {
            Text = "0.00 PHP",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleLeft,
            Font = new Font("Bahnschrift SemiCondensed", 14F, FontStyle.Bold),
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
        chartCard.Margin = new Padding(4, 0, 4, 6);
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
        topItemsCard.Margin = new Padding(4, 0, 4, 0);
        _topItemsContainer = new CustomFlowPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = CardSurface,
            Padding = new Padding(0, 2, 0, 2),
        };
        _topItemsContainer.SizeChanged += (_, _) => ResizeFlowChildren(_topItemsContainer, 6);
        topItemsBody.Controls.Add(_topItemsContainer);
        leftCol.Controls.Add(topItemsCard, 0, 2);

        // RIGHT COLUMN: Recent Purchases / Order Activity Feed
        var recentCard = CreateSectionCard(
            "Recent Purchases",
            "View History →",
            () => OpenPurchaseHistoryClicked?.Invoke(),
            out var recentBody);
        recentCard.Margin = new Padding(4, 4, 4, 0);

        _recentFeedContainer = new CustomFlowPanel
        {
            Dock = DockStyle.Fill,
            AutoScroll = true,
            BackColor = CardSurface,
            Padding = new Padding(0, 2, 0, 2),
        };
        _recentFeedContainer.SizeChanged += (_, _) => ResizeFlowChildren(_recentFeedContainer, 6);
        recentBody.Controls.Add(_recentFeedContainer);
        rootGrid.Controls.Add(recentCard, 1, 0);
    }

    private static void ResizeFlowChildren(FlowLayoutPanel flow, int rightMargin)
    {
        int targetWidth = Math.Max(140, flow.ClientSize.Width - rightMargin);
        foreach (Control child in flow.Controls)
        {
            if (child is Label lbl && lbl.AutoSize) continue;
            child.Width = targetWidth;
        }
    }

    private Panel CreateCardContainer(Color backColor, Padding margin)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            Margin = margin,
            BackColor = backColor,
        };
        panel.Paint += (_, e) =>
        {
            int w = panel.ClientSize.Width - 2;
            int h = panel.ClientSize.Height - 2;
            if (w <= 0 || h <= 0) return;

            using var pen = new Pen(BorderWarm, 2F)
            {
                Alignment = PenAlignment.Inset
            };
            e.Graphics.DrawRectangle(pen, 1, 1, w, h);
        };
        return panel;
    }

    private CustomButton CreateKpiActionButton(
        string title, string valueText, Color backColor, Color foreColor, Action onClick)
    {
        var btn = new CustomButton
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(4),
            BorderRadius = 10,
            BackColor = backColor,
            ForeColor = foreColor,
            Text = $"{title}\n{valueText}",
            Font = new Font("Bahnschrift SemiCondensed", 11F, FontStyle.Bold),
        };
        btn.Click += (_, _) => onClick();
        return btn;
    }

    private Panel CreateSectionCard(
        string title, string? linkText, Action? onLinkClick, out Panel bodyPanel)
    {
        var card = CreateCardContainer(CardSurface, new Padding(4));

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 2,
            ColumnCount = 1,
            Padding = new Padding(8, 6, 8, 8),
        };
        grid.RowStyles.Clear();
        grid.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        grid.ColumnStyles.Clear();
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        card.Controls.Add(grid);

        var headerRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            RowCount = 1,
            ColumnCount = 2,
            BackColor = CreamBg,
            Padding = new Padding(6, 0, 6, 0),
        };
        headerRow.RowStyles.Clear();
        headerRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerRow.ColumnStyles.Clear();
        headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        headerRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        headerRow.Paint += (_, e) =>
        {
            int w = headerRow.ClientSize.Width;
            int h = headerRow.ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            using var pen = new Pen(BorderWarm, 1.5F)
            {
                Alignment = PenAlignment.Inset
            };
            e.Graphics.DrawLine(pen, 0, h - 1, w, h - 1);
        };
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
                LinkColor = ChestnutBtn,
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
            Padding = new Padding(0, 6, 0, 0),
        };
        grid.Controls.Add(bodyPanel, 0, 1);

        return card;
    }

    public void RefreshDashboard()
    {
        try
        {
            DashboardSummaryData data = DatabaseHelper.FetchDashboardSummary();

            _todaysSalesValue.Text = $"{data.TodaysSales.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP";
            _activeOrdersBtn.Text = $"Active Orders\n{data.ActiveOrdersCount}";
            _completedTodayBtn.Text = $"Completed Today\n{data.CompletedOrdersTodayCount}";
            _lowStockBtn.Text = $"Low / Out of Stock\n{data.LowOrOutOfStockCount}";

            //_salesTrend = data.Last7DaysSales ?? new List<DailySalesPoint>();
            var rawPoints = DatabaseHelper.FetchLast7DaysSales();
            _salesTrend = DatabaseHelper.BuildLast7DaysTrend(rawPoints);
            _chartCanvas.Invalidate();
            _chartCanvas.Invalidate();

            PopulateRecentActivity(data.RecentActivity ?? new List<RecentActivityEntry>());
            PopulateTopSellingItems(data.TopSellingItems ?? new List<TopSellingItemEntry>());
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
                ForeColor = MutedInk,
                Margin = new Padding(4),
            });
        }
        else
        {
            int itemWidth = Math.Max(140, _recentFeedContainer.ClientSize.Width - 6);
            foreach (var entry in entries)
            {
                var row = new Panel
                {
                    Width = itemWidth,
                    Height = 54,
                    Margin = new Padding(0, 0, 0, 6),
                    BackColor = CreamBg,
                    Padding = new Padding(8, 5, 8, 5),
                };
                row.Paint += (_, e) =>
                {
                    int w = row.ClientSize.Width - 2;
                    int h = row.ClientSize.Height - 2;
                    if (w <= 0 || h <= 0) return;

                    using var pen = new Pen(BorderWarm, 1.5F)
                    {
                        Alignment = PenAlignment.Inset
                    };
                    e.Graphics.DrawRectangle(pen, 1, 1, w, h);
                };

                var lbl = new Label
                {
                    Dock = DockStyle.Fill,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                    ForeColor = EspressoInk,
                    AutoEllipsis = true,
                    Text = $"{entry.OrderNumber} • {entry.Status} ({entry.TotalAmount.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP)\n" +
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
                ForeColor = MutedInk,
                Margin = new Padding(4),
            });
        }
        else
        {
            int rowWidth = Math.Max(140, _topItemsContainer.ClientSize.Width - 6);
            int rank = 1;
            foreach (var item in items)
            {
                var row = new TableLayoutPanel
                {
                    Width = rowWidth,
                    Height = 34,
                    Margin = new Padding(0, 0, 0, 5),
                    BackColor = CreamBg,
                    RowCount = 1,
                    ColumnCount = 3,
                    Padding = new Padding(8, 0, 8, 0),
                };
                row.RowStyles.Clear();
                row.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                row.ColumnStyles.Clear();
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
                row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
                row.Paint += (_, e) =>
                {
                    int w = row.ClientSize.Width - 2;
                    int h = row.ClientSize.Height - 2;
                    if (w <= 0 || h <= 0) return;

                    using var pen = new Pen(BorderWarm, 1.5F)
                    {
                        Alignment = PenAlignment.Inset
                    };
                    e.Graphics.DrawRectangle(pen, 1, 1, w, h);
                };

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
                    Text = $"{item.TotalRevenue.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP",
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
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        g.Clear(CardSurface);

        if (_salesTrend.Count == 0)
        {
            using var emptyFont = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold);
            using var emptyBrush = new SolidBrush(MutedInk);
            TextRenderer.DrawText(
                g,
                "No sales trend data for the last 7 days.",
                emptyFont,
                _chartCanvas.ClientRectangle,
                MutedInk,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        int leftPad = 66;
        int rightPad = 24;
        int topPad = 22;
        int bottomPad = 26;

        int plotW = Math.Max(60, _chartCanvas.Width - leftPad - rightPad);
        int plotH = Math.Max(50, _chartCanvas.Height - topPad - bottomPad);

        decimal rawMax = _salesTrend.Max(p => p.TotalSales);
        decimal niceMax = rawMax <= 0m ? 100m : CalculateNiceMax(rawMax);

        using var gridPen = new Pen(Color.FromArgb(232, 224, 212), 1F)
        {
            DashStyle = DashStyle.Dot
        };
        using var axisPen = new Pen(BorderWarm, 1.5F);
        using var tickFont = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold);
        using var valFont = new Font("Bahnschrift SemiCondensed", 8F, FontStyle.Bold);
        using var axisBrush = new SolidBrush(MutedInk);
        using var inkBrush = new SolidBrush(EspressoInk);

        // Horizontal gridlines + Y-axis labels (0%, 50%, 100% of niceMax)
        int gridSteps = 4;
        for (int s = 0; s <= gridSteps; s++)
        {
            float frac = s / (float)gridSteps;
            float y = topPad + plotH - (frac * plotH);
            decimal tickAmount = niceMax * (decimal)frac;

            if (s > 0)
            {
                g.DrawLine(gridPen, leftPad, y, leftPad + plotW, y);
            }

            string yLabel = tickAmount >= 1000m
                ? $"{tickAmount / 1000m:0.#}k"
                : tickAmount.ToString("0.##", CultureInfo.CurrentCulture);

            SizeF ySize = g.MeasureString(yLabel, tickFont);
            g.DrawString(
                yLabel,
                tickFont,
                axisBrush,
                leftPad - ySize.Width - 6,
                y - ySize.Height / 2f);
        }

        // X and Y axes
        g.DrawLine(axisPen, leftPad, topPad, leftPad, topPad + plotH);
        g.DrawLine(axisPen, leftPad, topPad + plotH, leftPad + plotW, topPad + plotH);

        int count = _salesTrend.Count;
        float stepX = count > 1 ? plotW / (float)(count - 1) : 0f;
        var points = new PointF[count];

        for (int i = 0; i < count; i++)
        {
            float x = count > 1 ? leftPad + i * stepX : leftPad + plotW / 2f;
            float ratio = niceMax > 0m ? (float)(_salesTrend[i].TotalSales / niceMax) : 0f;
            ratio = Math.Clamp(ratio, 0f, 1f);
            float y = topPad + plotH - (ratio * plotH);
            points[i] = new PointF(x, y);

            // X-axis day label
            string dayText = _salesTrend[i].Label;
            SizeF daySize = g.MeasureString(dayText, tickFont);
            g.DrawString(
                dayText,
                tickFont,
                inkBrush,
                x - daySize.Width / 2f,
                topPad + plotH + 5);
        }

        // Subtle area fill under line
        if (count > 1)
        {
            var areaPoints = new List<PointF>(points.Length + 2);
            areaPoints.AddRange(points);
            areaPoints.Add(new PointF(points[^1].X, topPad + plotH));
            areaPoints.Add(new PointF(points[0].X, topPad + plotH));

            using var areaBrush = new SolidBrush(Color.FromArgb(45, TerracottaAccent));
            g.FillPolygon(areaBrush, areaPoints.ToArray());

            using var linePen = new Pen(ChestnutBtn, 2.5F);
            g.DrawLines(linePen, points);
        }

        // Data points + exact value labels above each point
        using var dotBrush = new SolidBrush(ChestnutBtn);
        using var dotOutline = new Pen(CardSurface, 1.5F);

        for (int i = 0; i < count; i++)
        {
            PointF pt = points[i];
            g.FillEllipse(dotBrush, pt.X - 4F, pt.Y - 4F, 8F, 8F);
            g.DrawEllipse(dotOutline, pt.X - 4F, pt.Y - 4F, 8F, 8F);

            decimal amt = _salesTrend[i].TotalSales;
            string valText = amt >= 1000m
                ? $"{amt / 1000m:0.#}k"
                : amt.ToString("0.##", CultureInfo.CurrentCulture);

            SizeF valSize = g.MeasureString(valText, valFont);
            float valY = Math.Max(2F, pt.Y - valSize.Height - 5F);
            g.DrawString(
                valText,
                valFont,
                inkBrush,
                pt.X - valSize.Width / 2f,
                valY);
        }
    }

    private static decimal CalculateNiceMax(decimal maxVal)
    {
        if (maxVal <= 100m) return Math.Ceiling(maxVal / 20m) * 20m;
        if (maxVal <= 1000m) return Math.Ceiling(maxVal / 100m) * 100m;
        if (maxVal <= 10000m) return Math.Ceiling(maxVal / 1000m) * 1000m;
        return Math.Ceiling(maxVal / 5000m) * 5000m;
    }
}