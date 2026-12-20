using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using ByteBite_Express.Class.CustomComponent;

namespace ByteBite_Express
{
    public sealed class OrderConfirmModal : Form
    {
        private readonly string _orderNumber;
        private readonly IReadOnlyList<(string Name, int Quantity, double LineTotal)> _lines;
        private readonly double _subtotal;
        private readonly double _tax;
        private readonly double _total;
        private readonly string _note;

        private static readonly Color CreamBg = Color.FromArgb(245, 238, 224);
        private static readonly Color CardSurface = Color.FromArgb(250, 246, 238);
        private static readonly Color RowCream = Color.FromArgb(242, 235, 222);
        private static readonly Color BadgeCircleBg = Color.FromArgb(242, 226, 214);
        private static readonly Color EspressoInk = Color.FromArgb(43, 27, 18);
        private static readonly Color MutedInk = Color.FromArgb(115, 95, 80);
        private static readonly Color TerracottaAccent = Color.FromArgb(217, 155, 130);
        private static readonly Color ConfirmBrown = Color.FromArgb(128, 74, 48);
        private static readonly Color InfoBannerBg = Color.FromArgb(235, 228, 216);
        private static readonly Color DividerColor = Color.FromArgb(222, 212, 198);

        public OrderConfirmModal(
            string orderNumber,
            IReadOnlyList<(string Name, int Quantity, double LineTotal)> lines,
            double subtotal,
            double tax,
            double total,
            string note)
        {
            _orderNumber = orderNumber;
            _lines = lines ?? Array.Empty<(string, int, double)>();
            _subtotal = subtotal;
            _tax = tax;
            _total = total;
            _note = note ?? string.Empty;

            Text = "Confirm Order";
            Size = new Size(540, 650);
            MinimumSize = new Size(480, 560);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = CardSurface;
            DoubleBuffered = true;

            var root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 16),
                RowCount = 5,
                ColumnCount = 1,
                BackColor = CardSurface,
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F)); // Badge + Title + Subtitle
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // Itemized list
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F)); // Subtotal, Tax, Total, Order Code, Note
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));  // Counter payment notice
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));  // Action buttons
            root.Paint += (_, e) =>
            {
                using var borderPen = new Pen(DividerColor, 2F);
                e.Graphics.DrawRectangle(borderPen, 1, 1, root.Width - 2, root.Height - 2);
            };
            Controls.Add(root);

            // 1. Header: Badge + Title + Subtitle
            var headerPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = new Padding(0, 0, 0, 6),
            };
            headerPanel.Resize += (_, _) => LayoutHeader(headerPanel);
            root.Controls.Add(headerPanel, 0, 0);

            var badge = new OrderBadgeControl(BadgeCircleBg, TerracottaAccent, ConfirmBrown)
            {
                Name = "badge",
                Size = new Size(48, 48),
            };
            var titleLabel = new Label
            {
                Name = "titleLabel",
                Text = "Confirm Your Order",
                Font = new Font("Bahnschrift SemiCondensed", 15F, FontStyle.Bold),
                ForeColor = EspressoInk,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 28,
            };
            var subtitleLabel = new Label
            {
                Name = "subtitleLabel",
                Text = "Review your items and order code before paying at the counter.",
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Regular),
                ForeColor = MutedInk,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 20,
            };
            headerPanel.Controls.AddRange(new Control[] { badge, titleLabel, subtitleLabel });
            LayoutHeader(headerPanel);

            // 2. Itemized Rows (auto-sizes cleanly; only scrolls if many items)
            var itemsPanel = new CustomFlowPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = CardSurface,
                Margin = new Padding(0, 4, 0, 8),
                Padding = new Padding(2, 2, 2, 2),
            };
            itemsPanel.SizeChanged += (_, _) => ResizeOrderRows(itemsPanel);
            root.Controls.Add(itemsPanel, 0, 1);

            PopulateOrderRows(itemsPanel);

            // 3. Totals + Order Code + Note
            var summaryTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 4,
                ColumnCount = 2,
                Padding = new Padding(4, 6, 4, 6),
                Margin = new Padding(0, 0, 0, 6),
                BackColor = Color.Transparent,
            };
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            summaryTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            summaryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            summaryTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            summaryTable.Paint += (_, e) =>
            {
                using var pen = new Pen(DividerColor, 1F);
                e.Graphics.DrawLine(pen, 0, 0, summaryTable.Width, 0);
                e.Graphics.DrawLine(pen, 0, summaryTable.Height - 1, summaryTable.Width, summaryTable.Height - 1);
            };
            root.Controls.Add(summaryTable, 0, 2);

            summaryTable.Controls.Add(new Label
            {
                Text = "Subtotal",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F),
                ForeColor = MutedInk,
                Margin = Padding.Empty,
            }, 0, 0);

            summaryTable.Controls.Add(new Label
            {
                Text = FormatPhp(_subtotal),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = EspressoInk,
                Margin = Padding.Empty,
            }, 1, 0);

            summaryTable.Controls.Add(new Label
            {
                Text = $"Tax ({AppState.TaxRateValue * 100:0}%)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F),
                ForeColor = MutedInk,
                Margin = Padding.Empty,
            }, 0, 1);

            summaryTable.Controls.Add(new Label
            {
                Text = FormatPhp(_tax),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = EspressoInk,
                Margin = Padding.Empty,
            }, 1, 1);

            summaryTable.Controls.Add(new Label
            {
                Text = "Total Amount Due",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 11.5F, FontStyle.Bold),
                ForeColor = EspressoInk,
                Margin = Padding.Empty,
            }, 0, 2);

            summaryTable.Controls.Add(new Label
            {
                Text = FormatPhp(_total),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Bahnschrift SemiCondensed", 12F, FontStyle.Bold),
                ForeColor = ConfirmBrown,
                Margin = Padding.Empty,
            }, 1, 2);

            string cleanNote = string.IsNullOrWhiteSpace(_note) ? "None" : _note.Trim();
            var metaLabel = new Label
            {
                Text = $"Order Code: {_orderNumber}  •  Pay at Counter  •  Note: {cleanNote}",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
                ForeColor = MutedInk,
                AutoEllipsis = true,
                Margin = Padding.Empty,
            };
            summaryTable.Controls.Add(metaLabel, 0, 3);
            summaryTable.SetColumnSpan(metaLabel, 2);

            // 4. Counter Payment Info Banner
            var infoBanner = new InfoBannerPanel(
                "Your order code will be sent to the queue once confirmed. Please proceed to the counter to pay.",
                InfoBannerBg,
                DividerColor,
                EspressoInk)
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 0, 6),
            };
            root.Controls.Add(infoBanner, 0, 3);

            // 5. Bottom Buttons using CustomButton
            var footerTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Margin = new Padding(0, 4, 0, 0),
                BackColor = Color.Transparent,
            };
            footerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            root.Controls.Add(footerTable, 0, 4);

            var backBtn = new CustomButton
            {
                Text = "← Go Back / Edit Order",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 6, 2),
                BorderRadius = 8,
                BackColor = CreamBg,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            backBtn.Click += (_, _) =>
            {
                DialogResult = DialogResult.Cancel;
                Close();
            };
            footerTable.Controls.Add(backBtn, 0, 0);

            var confirmBtn = new CustomButton
            {
                Text = "✓  CONFIRM & PLACE ORDER",
                Dock = DockStyle.Fill,
                Margin = new Padding(6, 2, 0, 2),
                BorderRadius = 8,
                BackColor = ConfirmBrown,
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            confirmBtn.Click += (_, _) =>
            {
                DialogResult = DialogResult.OK;
                Close();
            };
            footerTable.Controls.Add(confirmBtn, 1, 0);

            AcceptButton = confirmBtn;
            CancelButton = backBtn;
        }

        private static void LayoutHeader(Panel headerPanel)
        {
            var badge = headerPanel.Controls["badge"];
            var title = headerPanel.Controls["titleLabel"];
            var subtitle = headerPanel.Controls["subtitleLabel"];

            int w = headerPanel.ClientSize.Width;
            if (badge != null)
                badge.Location = new Point((w - badge.Width) / 2, 2);
            if (title != null)
            {
                title.Width = w;
                title.Location = new Point(0, 54);
            }
            if (subtitle != null)
            {
                subtitle.Width = w;
                subtitle.Location = new Point(0, 82);
            }
        }

        private void PopulateOrderRows(CustomFlowPanel panel)
        {
            panel.SuspendLayout();
            try
            {
                panel.Controls.Clear();
                int rowWidth = GetAvailableRowWidth(panel);

                for (int i = 0; i < _lines.Count; i++)
                {
                    var item = _lines[i];
                    var row = new OrderLineRowControl(
                        $"{item.Quantity}x {item.Name}",
                        FormatPhp(item.LineTotal),
                        i % 2 == 1 ? RowCream : CardSurface)
                    {
                        Height = 32,
                        Width = rowWidth,
                        Margin = new Padding(2, 2, 2, 2),
                    };
                    panel.Controls.Add(row);
                }
            }
            finally
            {
                panel.ResumeLayout();
            }
        }

        private static void ResizeOrderRows(CustomFlowPanel panel)
        {
            if (panel.Controls.Count == 0) return;
            int rowWidth = GetAvailableRowWidth(panel);
            panel.SuspendLayout();
            try
            {
                foreach (Control ctrl in panel.Controls)
                {
                    ctrl.Width = rowWidth;
                }
            }
            finally
            {
                panel.ResumeLayout();
            }
        }

        private static int GetAvailableRowWidth(CustomFlowPanel panel)
        {
            int scrollbarAllowance = panel.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth + 4 : 6;
            return Math.Max(140, panel.ClientSize.Width - scrollbarAllowance);
        }

        private static string FormatPhp(double amount) =>
            $"{amount.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP";

        private sealed class OrderLineRowControl : Control
        {
            private readonly string _leftText;
            private readonly string _rightText;

            public OrderLineRowControl(string leftText, string rightText, Color bgColor)
            {
                _leftText = leftText;
                _rightText = rightText;
                BackColor = bgColor;
                DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                using var fillBrush = new SolidBrush(BackColor);
                e.Graphics.FillRectangle(fillBrush, ClientRectangle);

                using var borderPen = new Pen(DividerColor, 1F);
                e.Graphics.DrawRectangle(borderPen, 0, 0, Width - 1, Height - 1);

                using var font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Regular);
                using var boldFont = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold);
                using var textBrush = new SolidBrush(EspressoInk);
                using var dotPen = new Pen(DividerColor, 1F) { DashStyle = DashStyle.Dot };

                SizeF leftSize = e.Graphics.MeasureString(_leftText, font);
                SizeF rightSize = e.Graphics.MeasureString(_rightText, boldFont);

                float midY = Height / 2F;
                e.Graphics.DrawString(_leftText, font, textBrush, 10F, midY - leftSize.Height / 2F);
                e.Graphics.DrawString(_rightText, boldFont, textBrush, Width - rightSize.Width - 10F, midY - rightSize.Height / 2F);

                float dotStartX = leftSize.Width + 18F;
                float dotEndX = Width - rightSize.Width - 18F;
                if (dotEndX > dotStartX + 12F)
                {
                    e.Graphics.DrawLine(dotPen, dotStartX, midY + 2F, dotEndX, midY + 2F);
                }
            }
        }

        private sealed class InfoBannerPanel : Panel
        {
            private readonly string _message;
            private readonly Color _borderColor;
            private readonly Color _textColor;

            public InfoBannerPanel(string message, Color backColor, Color borderColor, Color textColor)
            {
                _message = message;
                BackColor = backColor;
                _borderColor = borderColor;
                _textColor = textColor;
                DoubleBuffered = true;
                ResizeRedraw = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                using var bgBrush = new SolidBrush(BackColor);
                using var borderPen = new Pen(_borderColor, 1.5F);
                using var textBrush = new SolidBrush(_textColor);
                using var font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Regular);

                e.Graphics.FillRectangle(bgBrush, 0, 0, Width, Height);
                e.Graphics.DrawRectangle(borderPen, 1, 1, Width - 2, Height - 2);

                var textRect = new RectangleF(10F, 3F, Width - 20F, Height - 6F);
                var sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter
                };
                e.Graphics.DrawString(_message, font, textBrush, textRect, sf);
            }
        }

        private sealed class OrderBadgeControl : Control
        {
            private readonly Color _circleColor;
            private readonly Color _accentColor;
            private readonly Color _inkColor;

            public OrderBadgeControl(Color circleColor, Color accentColor, Color inkColor)
            {
                _circleColor = circleColor;
                _accentColor = accentColor;
                _inkColor = inkColor;
                DoubleBuffered = true;
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                base.OnPaint(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using var circleBrush = new SolidBrush(_circleColor);
                e.Graphics.FillEllipse(circleBrush, 2, 2, Width - 4, Height - 4);

                using var bagPen = new Pen(_inkColor, 2F);
                e.Graphics.DrawRectangle(bagPen, 14, 18, 20, 18);
                e.Graphics.DrawArc(bagPen, 19, 12, 10, 11, 180, 180);

                using var checkBg = new SolidBrush(_accentColor);
                e.Graphics.FillEllipse(checkBg, 28, 7, 14, 14);
                using var checkPen = new Pen(Color.White, 1.8F);
                e.Graphics.DrawLines(checkPen, new[]
                {
                    new Point(31, 14),
                    new Point(34, 17),
                    new Point(39, 12)
                });
            }
        }
    }
}