using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ByteBite_Express
{
    public sealed class ModifyOrderModal : Form
    {
        private readonly Dictionary<int, int> _draftQuantities = new();
        private readonly Dictionary<int, DatabaseHelper.ProductRowData> _productsById;
        private readonly double _taxRate;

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

        public ModifyOrderModal(double taxRate = 0.08)
        {
            _taxRate = taxRate;

            try
            {
                _productsById = DatabaseHelper.FetchProducts().ToDictionary(p => p.Id);
            }
            catch
            {
                _productsById = new Dictionary<int, DatabaseHelper.ProductRowData>();
            }

            foreach (int[] entry in AppState.CartItems)
            {
                if (entry == null || entry.Length < 2) continue;
                int itemId = entry[0];
                int qty = entry[1];
                if (itemId <= 0 || qty <= 0) continue;

                _draftQuantities[itemId] = _draftQuantities.TryGetValue(itemId, out int existing)
                    ? existing + qty
                    : qty;
            }

            Text = "Modify Order";
            Size = new Size(540, 620);
            MinimumSize = new Size(460, 480);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.None;
            BackColor = CardSurface;

            var root = new TableLayoutPanel
            {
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
                Text = "$0.00",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleRight,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F, FontStyle.Bold),
                ForeColor = EspressoInk,
            };
            totalsTable.Controls.Add(_subtotalValue, 1, 0);

            totalsTable.Controls.Add(new Label
            {
                Text = $"Tax ({_taxRate * 100:0}%)",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Bahnschrift SemiCondensed", 9.5F),
                ForeColor = MutedInk,
            }, 0, 1);

            _taxValue = new Label
            {
                Text = "$0.00",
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
                Text = "$0.00",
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

                double tax = subtotal * _taxRate;
                double grandTotal = subtotal + tax;

                _subtotalValue.Text = $"${subtotal:0.00}";
                _taxValue.Text = $"${tax:0.00}";
                _totalValue.Text = $"${grandTotal:0.00}";

                CustomFunction.UpdateRowWidths(_itemsList);
            }
            finally
            {
                _itemsList.ResumeLayout();
            }
        }

        private Panel CreateDraftItemCard(DatabaseHelper.ProductRowData product, int quantity)
        {
            var card = new Panel
            {
                Height = 56,
                Margin = new Padding(4),
                BackColor = RowCream,
            };

            var table = new TableLayoutPanel
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                Dock = DockStyle.Fill,
                RowCount = 1,
                ColumnCount = 6,
            };
            table.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            table.ColumnStyles.Clear();
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F)); // Thumbnail
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F)); // Name + price
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F)); // -
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F)); // Qty
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F)); // +
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F)); // Remove
            card.Controls.Add(table);

            // Col 0: Image
            var pic = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Margin = new Padding(4),
                BackColor = CardSurface,
            };
            if (!string.IsNullOrWhiteSpace(product.ImagePath))
            {
                string fullPath = Path.IsPathRooted(product.ImagePath)
                    ? product.ImagePath
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, product.ImagePath);
                if (File.Exists(fullPath))
                    pic.ImageLocation = fullPath;
            }
            table.Controls.Add(pic, 0, 0);

            // Col 1: Product name & unit price
            var nameLabel = new Label
            {
                Text = $"{product.ProductName} (${product.Price:0.00})",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = WarmBrownInk,
                Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Bold),
                AutoEllipsis = true,
            };
            table.Controls.Add(nameLabel, 1, 0);

            // Col 2: Minus button
            var minusBtn = new Button
            {
                Text = "−",
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 10, 2, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = CrimsonRemove,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            minusBtn.FlatAppearance.BorderSize = 0;
            minusBtn.Click += (_, _) =>
            {
                int nextQty = quantity - 1;
                if (nextQty <= 0)
                    _draftQuantities.Remove(product.Id);
                else
                    _draftQuantities[product.Id] = nextQty;
                RebuildDraftList();
            };
            table.Controls.Add(minusBtn, 2, 0);

            // Col 3: Quantity label
            var qtyLabel = new Label
            {
                Text = $"{quantity}x",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = WarmBrownInk,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
            };
            table.Controls.Add(qtyLabel, 3, 0);

            // Col 4: Plus button
            var plusBtn = new Button
            {
                Text = "+",
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 10, 2, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = TerracottaAccent,
                ForeColor = EspressoInk,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            plusBtn.FlatAppearance.BorderSize = 0;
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
            table.Controls.Add(plusBtn, 4, 0);

            // Col 5: Remove button
            var removeBtn = new Button
            {
                Text = "Remove",
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 10, 4, 10),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = WarmBrownInk,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Bahnschrift SemiCondensed", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
            };
            removeBtn.FlatAppearance.BorderSize = 0;
            removeBtn.FlatAppearance.MouseOverBackColor = CardSurface;
            removeBtn.Click += (_, _) =>
            {
                _draftQuantities.Remove(product.Id);
                RebuildDraftList();
            };
            table.Controls.Add(removeBtn, 5, 0);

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