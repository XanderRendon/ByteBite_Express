using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using ByteBite_Express;
using static ByteBite_Express.DatabaseHelper;

public class RightTabClientScript
{
    private CustomFlowPanel orderListTable = new CustomFlowPanel();
    private Label totalPriceLabel = new Label();
    private Label totalPriceValue = new Label();
    public void Run(CustomFlowPanel orderListTable, Label totalPriceLabel, Label totalPriceValue) {
        this.orderListTable = orderListTable;
        this.totalPriceLabel = totalPriceLabel;
        this.totalPriceValue = totalPriceValue;
        orderListTable.SizeChanged += (s, e) => CustomFunction.UpdateRowWidths(orderListTable);
        AppState.CartChanged += RefreshCartList;
    }

    public void RefreshCartList() {
        if (orderListTable.IsDisposed) return;
        if (orderListTable.InvokeRequired) {
            orderListTable.BeginInvoke(RefreshCartList);
            return;
        }
        orderListTable.SuspendLayout();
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
            var totalPrice = 0.0;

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
                totalPrice += card.GetTotalPrice();
                card.ItemSelected += id => {OnCardTap(id);};
                orderListTable.Controls.Add(card);
            }
            if (totalPrice == 0.0) {
                totalPriceLabel.Text = "";
                totalPriceValue.Text = "";
            }
            else {
                totalPriceLabel.Text = $"Total Price: ";
                totalPriceValue.Text = totalPrice.ToString("0.00");
            }
        }
        finally {
            orderListTable.ResumeLayout();
        }
    }
    private void OnCardTap(int itemId) {
        AppState.DecreaseItemQuantity(itemId);
    }
}
