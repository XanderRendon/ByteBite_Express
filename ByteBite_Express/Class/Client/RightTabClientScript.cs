using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using ByteBite_Express;
using ByteBite_Express.Class;
using ByteBite_Express.Class.CustomComponent;
using static ByteBite_Express.DatabaseHelper;

public class RightTabClientScript
{
    private Form mainWindow = new Form();
    private CustomFlowPanel orderListTable = new CustomFlowPanel();
    private Label totalPriceLabel = new Label();
    private Label totalPriceValue = new Label();
    private CustomButton placeOrderBtn = new CustomButton();
    private CustomButton modifyOrderCartBtn = new CustomButton();
    private CustomCommentBox customerCommentTextBox = new CustomCommentBox();
    private Label taxRateLabel = new Label();
    private Label taxtRateValue = new Label();
    private Label subtotalValue = new Label();
    public void Run(Form mainWindow, CustomFlowPanel orderListTable, Label totalPriceLabel, Label totalPriceValue, CustomButton placeOrderBtn, CustomButton modifyOrderCartBtn, CustomCommentBox customerCommentTextBox, Label taxRateLabel, Label taxtRateValue, Label subtotalValue) {
        this.mainWindow = mainWindow;
        this.orderListTable = orderListTable;
        this.totalPriceLabel = totalPriceLabel;
        this.totalPriceValue = totalPriceValue;
        this.placeOrderBtn = placeOrderBtn;
        this.modifyOrderCartBtn = modifyOrderCartBtn;
        this.customerCommentTextBox = customerCommentTextBox;
        this.taxRateLabel = taxRateLabel;
        this.taxtRateValue = taxtRateValue;
        this.subtotalValue = subtotalValue;
        orderListTable.SizeChanged += (s, e) => CustomFunction.UpdateRowWidths(orderListTable);
        placeOrderBtn.Click += OnPlaceOrder_Click;
        modifyOrderCartBtn.Click += ModifyOrderCartBtn_Click;
        AppState.CartChanged += RefreshCartList;
        taxRateLabel.Text = $"Tax ({AppState.TaxRateValue * 100}%)";
        RefreshCartList();
    }

    public void RefreshCartList() {
        if (orderListTable.IsDisposed) return;
        if (orderListTable.InvokeRequired) {orderListTable.BeginInvoke(RefreshCartList); return;}
        orderListTable.SuspendLayout();
        totalPriceLabel.Text = "";
        totalPriceValue.Text = "";
        subtotalValue.Text = "0.00 PHP";
        taxtRateValue.Text = "0.00 PHP";
        try {
            for (int i = orderListTable.Controls.Count - 1; i >= 0; i--) {
                Control old = orderListTable.Controls[i];
                orderListTable.Controls.RemoveAt(i);
                old.Dispose();
            }

            int[][] cart = AppState.CartItems;
            if (cart.Length == 0) return;

            var productsById = DatabaseHelper.FetchProducts().ToDictionary(p => p.Id);
            int cardWidth = Math.Max(120, orderListTable.ClientSize.Width - 12);
            var subTotal = 0.0;

            foreach (int[] entry in cart) {
                if (entry.Length < 2) continue;

                int itemId = entry[0];
                int quantity = entry[1];
                if (quantity <= 0) continue;
                if (!productsById.TryGetValue(itemId, out ProductRowData? product)) continue;

                var card = new CartItemCard(
                    itemId: product.Id,
                    name: product.ProductName,
                    price: (double)product.Price,
                    quantity: quantity
                )
                {Width = cardWidth};
                subTotal += card.GetTotalPrice();
                card.ItemSelected += id => {OnCardTap(id);};
                orderListTable.Controls.Add(card);
            }
            double tax = subTotal * AppState.TaxRateValue;
            double grandTotal = subTotal + tax;
            if (subTotal == 0.0) {
                totalPriceLabel.Text = "";
                totalPriceValue.Text = "";
                subtotalValue.Text = "";
                taxtRateValue.Text = "";

            }
            else {
                totalPriceLabel.Text = $"Total Price: ";
                totalPriceValue.Text = $"{grandTotal.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP";
                subtotalValue.Text = $"{subTotal.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP";
                taxtRateValue.Text = $"{tax.ToString("#,##0.00", CultureInfo.CurrentCulture)} PHP";
            }
        }
        finally {
            orderListTable.ResumeLayout();
        }
    }
    private void OnCardTap(int itemId) {
        AppState.DecreaseItemQuantity(itemId);
    }

    private void OnPlaceOrder_Click(object? sender, EventArgs e)
    {
        int[][] cartSnapshot = AppState.CartItems;
        if (cartSnapshot.Length == 0)
        {
            MessageBox.Show("Your cart is empty.", "Cart Empty",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        try
        {
            string note = customerCommentTextBox.Texts;
            var items = new List<(int ProductId, int Quantity)>();
            var previewLines = new List<(string Name, int Quantity, double LineTotal)>();

            var productsById = DatabaseHelper.FetchProducts().ToDictionary(p => p.Id);
            double subTotal = 0.0;

            foreach (int[] entry in cartSnapshot)
            {
                if (entry != null && entry.Length >= 2 && entry[1] > 0)
                {
                    int prodId = entry[0];
                    int qty = entry[1];
                    items.Add((prodId, qty));

                    if (productsById.TryGetValue(prodId, out ProductRowData? product))
                    {
                        double lineTotal = (double)product.Price * qty;
                        subTotal += lineTotal;
                        previewLines.Add((product.ProductName, qty, lineTotal));
                    }
                    else
                    {
                        previewLines.Add(($"Item #{prodId}", qty, 0.0));
                    }
                }
            }

            if (items.Count == 0)
            {
                MessageBox.Show("Your cart is empty.", "Cart Empty",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double tax = subTotal * AppState.TaxRateValue;
            double grandTotal = subTotal + tax;
            string orderNumber = $"ORD-{DateTime.Now:HHmmss}-{Random.Shared.Next(10, 99)}";

            using var confirmModal = new OrderConfirmModal(
                orderNumber,
                previewLines,
                subTotal,
                tax,
                grandTotal,
                note);

            if (confirmModal.ShowDialog(mainWindow.FindForm()) != DialogResult.OK)
            {
                return;
            }

            string placedOrderNumber = DatabaseHelper.SubmitOrderToQueue(orderNumber, note, items);

            AppState.ClearCart();
            customerCommentTextBox.Texts = "";
            MessageBox.Show($"Order {placedOrderNumber} sent to queue! Please pay at the counter.", "Order Placed",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Could not place order: {ex.Message}", "Order Error",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
    private void ModifyOrderCartBtn_Click(object sender, EventArgs e) {
        using var modal = new ModifyOrderModal();
        if (modal.ShowDialog(mainWindow.FindForm()) == DialogResult.OK) {
            RefreshCartList();
        }
    }
}
