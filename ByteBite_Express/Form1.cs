using System.Diagnostics;
using MySql.Data.MySqlClient;
using static ByteBite_Express.DatabaseHelper;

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
            middleTabClientScript.Run(ItemDisplayTable, CategoryDisplayLabel);
            leftTabClientScript.Run(CategoryBtnTable);
            rightTabClientScript.Run(this, OrderListTable, TotalPriceLabel, TotalPriceValue, PurchaseBtn, ModifyOrderBtn, CustomerCommentTextBox);
        }
        private void SwitchWindow_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
        }

    }
}
