using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ByteBite_Express.Class.CustomComponent;

namespace ByteBite_Express
{
    public sealed class ModifyOrderModal : Form
    {
        private readonly Dictionary<int, int> _draftQuantities = new();
        private readonly Dictionary<int, DatabaseHelper.ProductRowData> _productsById;
        private readonly CustomFlowPanel _itemsList;
        private readonly Label _subtotalValue;
        private readonly Label _taxValue;
        private readonly Label _totalValue;

        private static readonly Color CreamBg = Color.FromArgb(245, 238, 224);
        private static readonly Color CardSurface = Color.FromArgb(250, 246, 238);
        private static readonly Color RowCream = Color.FromArgb(250, 246, 218);
        private static readonly Color EspressoInk = Color.FromArgb(43, 27, 18);
        private static readonly Color WarmBrownInk = Color.FromArgb(107, 89, 76);
        private static readonly Color MutedInk = Color.FromArgb(115, 95, 80);
        private static readonly Color TerracottaAccent = Color.FromArgb(217, 155, 130);
        private static readonly Color ConfirmBrown = Color.FromArgb(128, 74, 48);
        private static readonly Color CrimsonRemove = Color.FromArgb(190, 58, 58);
        private static readonly Color DividerColor = Color.FromArgb(222, 212, 198);

        public ModifyOrderModal() {
            try {
                _productsById = DatabaseHelper.FetchProducts().ToDictionary(p => p.Id);
            }
            catch {
                _productsById = new Dictionary<int, DatabaseHelper.ProductRowData>();
            }
            foreach (int[] entry in AppState.CartItems) {
                if (entry == null || entry.Length < 2) continue;
                int itemId = entry[0];
                int qty = entry[1];
                if (itemId <= 0 || qty <= 0) continue;
                _draftQuantities[itemId] = _draftQuantities.TryGetValue(itemId, out int existing)? existing + qty : qty;
            }
            Text = "Modify Order";
            Size = new Size(540, 620);
            MinimumSize = new Size(460, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = CardSurface;

            var root = new TableLayoutPanel {
                Dock = DockStyle.Fill,
                Padding = new Padding(18, 16, 18, 16),
                RowCount = 4,
                ColumnCount = 1,
                BackColor = CardSurface,
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            root.Paint += (_, e) =>
            {
                using var borderPen = new Pen(DividerColor, 2F);
                e.Graphics.DrawRectangle(borderPen, 1, 1, root.Width - 2, root.Height - 2);
            };
            Controls.Add(root);

            // 1. Top Bar: <- Modify Order | Clear All | X
            var topBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 3,
                Margin = new Padding(0, 0, 0, 6),
            };
            topBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            topBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
            root.Controls.Add(topBar, 0, 0);

            var backBtn = new Button
            {
                Text = "←  Modify Order",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 12F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            backBtn.FlatAppearance.BorderSize = 0;
            backBtn.FlatAppearance.MouseOverBackColor = CreamBg;
            backBtn.Click += (_, _) => CancelAndClose();
            topBar.Controls.Add(backBtn, 0, 0);

            var clearAllBtn = new Button
            {
                Text = "Clear All",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent,
                ForeColor = MutedInk,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            clearAllBtn.FlatAppearance.BorderSize = 0;
            clearAllBtn.FlatAppearance.MouseOverBackColor = CreamBg;
            clearAllBtn.Click += (_, _) =>
            {
                _draftQuantities.Clear();
                RebuildDraftList();
            };
            topBar.Controls.Add(clearAllBtn, 1, 0);

            var closeBtn = new Button
            {
                Text = "✕",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 11F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            closeBtn.FlatAppearance.BorderSize = 0;
            closeBtn.FlatAppearance.MouseOverBackColor = CreamBg;
            closeBtn.Click += (_, _) => CancelAndClose();
            topBar.Controls.Add(closeBtn, 2, 0);

            // 2. Scrollable Item List (matches your CustomFlowPanel + UpdateRowWidths pattern)
            _itemsList = new CustomFlowPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = CardSurface,
                Margin = new Padding(0, 4, 0, 4),
            };
            _itemsList.SizeChanged += (_, _) => CustomFunction.UpdateRowWidths(_itemsList);
            root.Controls.Add(_itemsList, 0, 1);

            // 3. Totals Summary (Subtotal, Tax, Total)
            var totalsTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 3,
                ColumnCount = 2,
                Padding = new Padding(2, 6, 2, 6),
            };
            totalsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));
            totalsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 32F));
            totalsTable.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));
            totalsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            totalsTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            totalsTable.Paint += (_, e) =>
            {
                using var pen = new Pen(DividerColor, 1F);
                e.Graphics.DrawLine(pen, 0, 0, totalsTable.Width, 0);
                e.Graphics.DrawLine(pen, 0, totalsTable.Height - 1, totalsTable.Width, totalsTable.Height - 1);
            };
            root.Controls.Add(totalsTable, 0, 2);

            totalsTable.Controls.Add(new Label
            {
                Text = "Subtotal",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F),
                ForeColor = MutedInk,
            }, 0, 0);

            _subtotalValue = new Label
            {
                Text = "0.00 PHP",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = EspressoInk,
            };
            totalsTable.Controls.Add(_subtotalValue, 1, 0);

            totalsTable.Controls.Add(new Label
            {
                Text = $"Tax ({AppState.TaxRateValue * 100:0}%)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F),
                ForeColor = MutedInk,
            }, 0, 1);

            _taxValue = new Label
            {
                Text = "0.00 PHP",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = EspressoInk,
            };
            totalsTable.Controls.Add(_taxValue, 1, 1);

            totalsTable.Controls.Add(new Label
            {
                Text = "Total",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 11.5F, FontStyle.Bold),
                ForeColor = EspressoInk,
            }, 0, 2);

            _totalValue = new Label
            {
                Text = "0.00 PHP",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Bahnschrift SemiCondensed", 12F, FontStyle.Bold),
                ForeColor = EspressoInk,
            };
            totalsTable.Controls.Add(_totalValue, 1, 2);

            // 4. Bottom Action Buttons: Cancel & Return to Menu | CONFIRM CHANGES
            var footerTable = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 2,
                Margin = new Padding(0, 8, 0, 0),
            };
            footerTable.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            footerTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            root.Controls.Add(footerTable, 0, 3);

            var cancelBtn = new Button
            {
                Text = "Cancel & Return to Menu",
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 6, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = CardSurface,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            cancelBtn.FlatAppearance.BorderColor = DividerColor;
            cancelBtn.FlatAppearance.BorderSize = 1;
            cancelBtn.Click += (_, _) => CancelAndClose();
            footerTable.Controls.Add(cancelBtn, 0, 0);

            var confirmBtn = new Button
            {
                Text = "✓  CONFIRM CHANGES",
                Dock = DockStyle.Fill,
                Margin = new Padding(6, 2, 0, 2),
                FlatStyle = FlatStyle.Flat,
                BackColor = ConfirmBrown,
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            confirmBtn.FlatAppearance.BorderSize = 0;
            confirmBtn.Click += (_, _) => ApplyChangesAndClose();
            footerTable.Controls.Add(confirmBtn, 1, 0);

            RebuildDraftList();
        }

        private void RebuildDraftList()
        {
            if (_itemsList.IsDisposed) return;
            if (_itemsList.InvokeRequired)
            {
                _itemsList.BeginInvoke(RebuildDraftList);
                return;
            }

            _itemsList.SuspendLayout();
            try
            {
                for (int i = _itemsList.Controls.Count - 1; i >= 0; i--)
                {
                    Control old = _itemsList.Controls[i];
                    _itemsList.Controls.RemoveAt(i);
                    old.Dispose();
                }

                double subtotal = 0.0;
                int cardWidth = Math.Max(120, _itemsList.ClientSize.Width - 12);

                if (_draftQuantities.Count == 0)
                {
                    _itemsList.Controls.Add(new Label
                    {
                        Text = "No items in order.",
                        AutoSize = true,
                        Padding = new Padding(8, 16, 8, 8),
                        Font = new Font("Bahnschrift SemiCondensed", 10F),
                        ForeColor = MutedInk,
                    });
                }
                else
                {
                    foreach (var kvp in _draftQuantities.ToList())
                    {
                        int itemId = kvp.Key;
                        int qty = kvp.Value;
                        if (qty <= 0) continue;
                        if (!_productsById.TryGetValue(itemId, out var product)) continue;

                        double unitPrice = (double)product.Price;
                        subtotal += unitPrice * qty;

                        var card = CreateDraftItemCard(product, qty);
                        card.Width = cardWidth;
                        _itemsList.Controls.Add(card);
                    }
                }

                double tax = subtotal * AppState.TaxRateValue;
                double grandTotal = subtotal + tax;

                _subtotalValue.Text = $"{subtotal.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP";
                _taxValue.Text = $"{tax.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP";
                _totalValue.Text = $"{grandTotal.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP";
                CustomFunction.UpdateRowWidths(_itemsList);
            }
            finally
            {
                _itemsList.ResumeLayout();
            }
        }

        private Panel CreateDraftItemCard(DatabaseHelper.ProductRowData product, int quantity)
        {
            decimal lineSubtotal = product.Price * quantity;

            var card = new Panel
            {
                Height = 72,
                Margin = new Padding(2, 3, 2, 3),
                BackColor = CardSurface,
            };
            card.Paint += (_, e) =>
            {
                int w = card.ClientSize.Width - 2;
                int h = card.ClientSize.Height - 2;
                if (w <= 0 || h <= 0) return;

                using var borderPen = new Pen(DividerColor, 1.5F)
                {
                    Alignment = System.Drawing.Drawing2D.PenAlignment.Inset
                };
                e.Graphics.DrawRectangle(borderPen, 1, 1, w, h);
            };

            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 3,
                Padding = new Padding(6, 4, 6, 4),
                BackColor = Color.Transparent,
            };
            table.RowStyles.Clear();
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            table.ColumnStyles.Clear();
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F)); // Thumbnail
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F)); // Name + unit/line price
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F)); // Qty stepper + Remove
            card.Controls.Add(table);

            var pic = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Margin = new Padding(4),
                BackColor = CreamBg,
            };
            if (!string.IsNullOrWhiteSpace(product.ImagePath))
            {
                string fullPath = Path.IsPathRooted(product.ImagePath)
                    ? product.ImagePath
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, product.ImagePath);
                if (File.Exists(fullPath)) pic.ImageLocation = fullPath;
            }
            table.Controls.Add(pic, 0, 0);

            var subTable1 = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                Padding = new Padding(4, 2, 4, 2),
                BackColor = Color.Transparent,
            };
            subTable1.ColumnStyles.Clear();
            subTable1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            subTable1.RowStyles.Clear();
            subTable1.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            subTable1.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            table.Controls.Add(subTable1, 1, 0);

            var nameLabel = new Label
            {
                Text = product.ProductName,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 10F, FontStyle.Bold),
                AutoEllipsis = true,
                Margin = Padding.Empty,
            };
            subTable1.Controls.Add(nameLabel, 0, 0);

            var priceLabel = new Label
            {
                Text = $"{product.Price.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP each  •  {lineSubtotal.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                ForeColor = MutedInk,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
                AutoEllipsis = true,
                Margin = Padding.Empty,
            };
            subTable1.Controls.Add(priceLabel, 0, 1);

            var subTable2 = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 1,
                Padding = new Padding(2, 2, 2, 0),
                BackColor = Color.Transparent,
            };
            subTable2.ColumnStyles.Clear();
            subTable2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            subTable2.RowStyles.Clear();
            subTable2.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));
            subTable2.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
            table.Controls.Add(subTable2, 2, 0);

            var subTable3 = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 3,
                BackColor = Color.Transparent,
            };
            subTable3.RowStyles.Clear();
            subTable3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            subTable3.ColumnStyles.Clear();
            subTable3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            subTable3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            subTable3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            subTable2.Controls.Add(subTable3, 0, 0);

            var minusBtn = new CustomButton
            {
                Text = "−",
                Dock = DockStyle.Fill,
                Margin = new Padding(1, 2, 1, 2),
                BorderRadius = 8,
                BackColor = CrimsonRemove,
                ForeColor = Color.White,
                Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
            };
            minusBtn.Click += (_, _) =>
            {
                int nextQty = quantity - 1;
                if (nextQty <= 0) _draftQuantities.Remove(product.Id);
                else _draftQuantities[product.Id] = nextQty;
                RebuildDraftList();
            };
            subTable3.Controls.Add(minusBtn, 0, 0);

            var qtyLabel = new Label
            {
                Text = $"{quantity}x",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
            };
            subTable3.Controls.Add(qtyLabel, 1, 0);

            var plusBtn = new CustomButton
            {
                Text = "+",
                Dock = DockStyle.Fill,
                Margin = new Padding(1, 2, 1, 2),
                BorderRadius = 8,
                BackColor = TerracottaAccent,
                ForeColor = EspressoInk,
                Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
            };
            plusBtn.Click += (_, _) =>
            {
                if (quantity + 1 > product.Stock)
                {
                    MessageBox.Show($"Only {product.Stock} in stock for '{product.ProductName}'.",
                        "Stock Limit", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                _draftQuantities[product.Id] = quantity + 1;
                RebuildDraftList();
            };
            subTable3.Controls.Add(plusBtn, 2, 0);

            var removeBtn = new Button
            {
                Text = "Remove",
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = CrimsonRemove,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Margin = Padding.Empty,
            };
            removeBtn.FlatAppearance.BorderSize = 0;
            removeBtn.FlatAppearance.MouseOverBackColor = CreamBg;
            removeBtn.Click += (_, _) =>
            {
                _draftQuantities.Remove(product.Id);
                RebuildDraftList();
            };
            subTable2.Controls.Add(removeBtn, 0, 1);

            return card;
        }

        private void ApplyChangesAndClose()
        {
            var currentIds = AppState.CartItems
                .Where(e => e != null && e.Length >= 2)
                .Select(e => e[0])
                .Distinct()
                .ToList();

            foreach (int existingId in currentIds)
            {
                if (!_draftQuantities.ContainsKey(existingId))
                {
                    AppState.RemoveFromCart(existingId);
                }
            }

            foreach (var kvp in _draftQuantities)
            {
                int itemId = kvp.Key;
                int qty = kvp.Value;
                bool existsInCart = AppState.CartItems.Any(e => e != null && e.Length >= 2 && e[0] == itemId);

                if (existsInCart)
                {
                    AppState.SetCartQuantity(itemId, qty);
                }
                else if (qty > 0)
                {
                    AppState.AddToCart(itemId, qty);
                }
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void CancelAndClose()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}