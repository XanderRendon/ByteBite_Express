using System.Diagnostics;
using MySql.Data.MySqlClient;
using static ByteBite_Express.DatabaseHelper;
using System.Drawing;

namespace ByteBite_Express
{
    public partial class Form1 : Form
    {
        private readonly MiddleTabClientScript middleTabClientScript = new MiddleTabClientScript();
        private readonly LeftTabClientScript leftTabClientScript = new LeftTabClientScript();
        private readonly RightTabClientScript rightTabClientScript = new RightTabClientScript();
        public Form1()
        {
            InitializeComponent();
            middleTabClientScript.Run(ItemDisplayTable, CategoryDisplayLabel, NumberOfItemsLabel);
            leftTabClientScript.Run(FlowPanelButton);
            rightTabClientScript.Run(this, OrderListTable, TotalPriceLabel, TotalPriceValue, PlaceOrderBtn, ModifyOrderBtn,
                CustomerCommentBox, TaxRateLabel, TaxtRateValue, SubtotalValue);
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.Shift | Keys.M))
            {
                OpenSecretManagerShortcut();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }
        private void OpenSecretManagerShortcut()
        {
            using var loginModal = new ManagerLoginModal();
            if (loginModal.ShowDialog(this) == DialogResult.OK)
            {
                Program.ShowManagerWindow();
            }
        }


        // Random Designs
        private void tableLayoutPanel6_Paint(object sender, PaintEventArgs e)
        {
            int w = tableLayoutPanel9.ClientSize.Width;
            int h = tableLayoutPanel9.ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            using var borderPen = new Pen(Color.FromArgb(68, 86, 70), 1F)
            {
                Alignment = System.Drawing.Drawing2D.PenAlignment.Inset
            };

            // Top line (y = 1 keeps a 2px stroke cleanly inside the top edge)
            e.Graphics.DrawLine(borderPen, 0, 1, w, 1);

            // Bottom line (y = h - 1 keeps a 2px stroke cleanly inside the bottom edge)
            e.Graphics.DrawLine(borderPen, 0, h - 1, w, h - 1);
        }
    }
}
