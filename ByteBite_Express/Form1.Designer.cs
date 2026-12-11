namespace ByteBite_Express
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            MainBackground = new Panel();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel3 = new TableLayoutPanel();
            TabLeft = new Panel();
            tableLayoutPanel5 = new TableLayoutPanel();
            CategoryBtnTable = new TableLayoutPanel();
            categoryLabel = new Label();
            TabRight = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            label1 = new Label();
            OrderListTable = new CustomFlowPanel();
            tableLayoutPanel6 = new TableLayoutPanel();
            TotalPriceLabel = new Label();
            TotalPriceValue = new Label();
            tableLayoutPanel7 = new TableLayoutPanel();
            PurchaseBtn = new TouchTriggerButton();
            ModifyOrderBtn = new CustomButton();
            CustomerCommentTextBox = new TextBox();
            tableLayoutPanel4 = new TableLayoutPanel();
            CategoryDisplayLabel = new Label();
            ItemDisplayTable = new CustomFlowPanel();
            panel1 = new Panel();
            SwitchWindow = new Button();
            MainBackground.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            TabLeft.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            TabRight.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            tableLayoutPanel7.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // MainBackground
            // 
            MainBackground.BackColor = Color.FromArgb(245, 238, 224);
            MainBackground.Controls.Add(tableLayoutPanel1);
            MainBackground.Dock = DockStyle.Fill;
            MainBackground.Location = new Point(0, 0);
            MainBackground.Name = "MainBackground";
            MainBackground.Size = new Size(800, 450);
            MainBackground.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 0, 1);
            tableLayoutPanel1.Controls.Add(panel1, 0, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 4;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.Controls.Add(TabLeft, 0, 0);
            tableLayoutPanel3.Controls.Add(TabRight, 2, 0);
            tableLayoutPanel3.Controls.Add(tableLayoutPanel4, 1, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(3, 115);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(794, 332);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // TabLeft
            // 
            TabLeft.BackColor = Color.FromArgb(219, 196, 165);
            TabLeft.Controls.Add(tableLayoutPanel5);
            TabLeft.Dock = DockStyle.Fill;
            TabLeft.Location = new Point(3, 3);
            TabLeft.Name = "TabLeft";
            TabLeft.Size = new Size(192, 326);
            TabLeft.TabIndex = 1;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Controls.Add(CategoryBtnTable, 0, 1);
            tableLayoutPanel5.Controls.Add(categoryLabel, 0, 0);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(0, 0);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 3;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel5.Size = new Size(192, 326);
            tableLayoutPanel5.TabIndex = 8;
            // 
            // CategoryBtnTable
            // 
            CategoryBtnTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CategoryBtnTable.ColumnCount = 1;
            CategoryBtnTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            CategoryBtnTable.Location = new Point(3, 51);
            CategoryBtnTable.Name = "CategoryBtnTable";
            CategoryBtnTable.RowCount = 6;
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.Size = new Size(186, 222);
            CategoryBtnTable.TabIndex = 7;
            // 
            // categoryLabel
            // 
            categoryLabel.AutoSize = true;
            categoryLabel.Dock = DockStyle.Fill;
            categoryLabel.Font = new Font("Bahnschrift SemiCondensed", 13F, FontStyle.Bold);
            categoryLabel.ForeColor = Color.FromArgb(100, 36, 29);
            categoryLabel.Location = new Point(3, 0);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(186, 48);
            categoryLabel.TabIndex = 0;
            categoryLabel.Text = "Categories";
            categoryLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TabRight
            // 
            TabRight.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TabRight.BackColor = Color.FromArgb(154, 171, 145);
            TabRight.Controls.Add(tableLayoutPanel2);
            TabRight.Location = new Point(598, 3);
            TabRight.Name = "TabRight";
            TabRight.Size = new Size(193, 326);
            TabRight.TabIndex = 2;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(OrderListTable, 0, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel6, 0, 2);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel7, 0, 4);
            tableLayoutPanel2.Controls.Add(CustomerCommentTextBox, 0, 3);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 5;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.Size = new Size(193, 326);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Bahnschrift SemiCondensed", 13F, FontStyle.Bold);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(187, 48);
            label1.TabIndex = 1;
            label1.Text = "Order Summary";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // OrderListTable
            // 
            OrderListTable.AutoScroll = true;
            OrderListTable.Dock = DockStyle.Fill;
            OrderListTable.FlowDirection = FlowDirection.TopDown;
            OrderListTable.Location = new Point(3, 51);
            OrderListTable.Name = "OrderListTable";
            OrderListTable.Size = new Size(187, 157);
            OrderListTable.TabIndex = 0;
            OrderListTable.WrapContents = false;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 2;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.Controls.Add(TotalPriceLabel, 0, 0);
            tableLayoutPanel6.Controls.Add(TotalPriceValue, 1, 0);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(3, 214);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.Size = new Size(187, 26);
            tableLayoutPanel6.TabIndex = 2;
            // 
            // TotalPriceLabel
            // 
            TotalPriceLabel.AutoSize = true;
            TotalPriceLabel.Dock = DockStyle.Fill;
            TotalPriceLabel.Font = new Font("Bahnschrift SemiBold Condensed", 12F, FontStyle.Bold);
            TotalPriceLabel.Location = new Point(3, 0);
            TotalPriceLabel.Name = "TotalPriceLabel";
            TotalPriceLabel.Size = new Size(87, 26);
            TotalPriceLabel.TabIndex = 0;
            TotalPriceLabel.Text = "label2";
            TotalPriceLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TotalPriceValue
            // 
            TotalPriceValue.AutoSize = true;
            TotalPriceValue.Dock = DockStyle.Fill;
            TotalPriceValue.Font = new Font("Bahnschrift SemiBold Condensed", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TotalPriceValue.Location = new Point(96, 0);
            TotalPriceValue.Name = "TotalPriceValue";
            TotalPriceValue.Size = new Size(88, 26);
            TotalPriceValue.TabIndex = 1;
            TotalPriceValue.Text = "label2";
            TotalPriceValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.ColumnCount = 2;
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.Controls.Add(PurchaseBtn, 1, 0);
            tableLayoutPanel7.Controls.Add(ModifyOrderBtn, 0, 0);
            tableLayoutPanel7.Dock = DockStyle.Fill;
            tableLayoutPanel7.Location = new Point(3, 294);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 1;
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.Size = new Size(187, 29);
            tableLayoutPanel7.TabIndex = 3;
            // 
            // PurchaseBtn
            // 
            PurchaseBtn.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            PurchaseBtn.BackColor = Color.LawnGreen;
            PurchaseBtn.FlatAppearance.MouseDownBackColor = Color.LawnGreen;
            PurchaseBtn.FlatAppearance.MouseOverBackColor = Color.LawnGreen;
            PurchaseBtn.FlatStyle = FlatStyle.Flat;
            PurchaseBtn.Font = new Font("Bahnschrift SemiCondensed", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            PurchaseBtn.Location = new Point(96, 3);
            PurchaseBtn.Name = "PurchaseBtn";
            PurchaseBtn.Size = new Size(88, 23);
            PurchaseBtn.TabIndex = 1;
            PurchaseBtn.TabStop = false;
            PurchaseBtn.Text = "PLACE ORDER";
            PurchaseBtn.UseVisualStyleBackColor = false;
            // 
            // ModifyOrderBtn
            // 
            ModifyOrderBtn.BackColor = Color.Transparent;
            ModifyOrderBtn.BackgroundColor = Color.Transparent;
            ModifyOrderBtn.BorderColor = Color.FromArgb(244, 239, 226);
            ModifyOrderBtn.BorderRadius = 10;
            ModifyOrderBtn.BorderSize = 2;
            ModifyOrderBtn.Dock = DockStyle.Fill;
            ModifyOrderBtn.FlatAppearance.BorderSize = 0;
            ModifyOrderBtn.FlatStyle = FlatStyle.Flat;
            ModifyOrderBtn.Font = new Font("Bahnschrift SemiCondensed", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ModifyOrderBtn.ForeColor = Color.FromArgb(244, 239, 226);
            ModifyOrderBtn.Location = new Point(3, 3);
            ModifyOrderBtn.Name = "ModifyOrderBtn";
            ModifyOrderBtn.Size = new Size(87, 23);
            ModifyOrderBtn.TabIndex = 2;
            ModifyOrderBtn.Text = "Modify Order";
            ModifyOrderBtn.TextColor = Color.FromArgb(244, 239, 226);
            ModifyOrderBtn.UseVisualStyleBackColor = false;
            // 
            // CustomerCommentTextBox
            // 
            CustomerCommentTextBox.Dock = DockStyle.Fill;
            CustomerCommentTextBox.Font = new Font("Bahnschrift SemiCondensed", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CustomerCommentTextBox.Location = new Point(3, 246);
            CustomerCommentTextBox.Name = "CustomerCommentTextBox";
            CustomerCommentTextBox.PlaceholderText = "Add Comment";
            CustomerCommentTextBox.Size = new Size(187, 28);
            CustomerCommentTextBox.TabIndex = 4;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Controls.Add(CategoryDisplayLabel, 0, 0);
            tableLayoutPanel4.Controls.Add(ItemDisplayTable, 0, 1);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(201, 3);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 3;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel4.Size = new Size(391, 326);
            tableLayoutPanel4.TabIndex = 3;
            // 
            // CategoryDisplayLabel
            // 
            CategoryDisplayLabel.AutoSize = true;
            CategoryDisplayLabel.Dock = DockStyle.Fill;
            CategoryDisplayLabel.Font = new Font("Bahnschrift SemiCondensed", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CategoryDisplayLabel.ForeColor = Color.FromArgb(100, 36, 29);
            CategoryDisplayLabel.Location = new Point(3, 0);
            CategoryDisplayLabel.Name = "CategoryDisplayLabel";
            CategoryDisplayLabel.Size = new Size(385, 48);
            CategoryDisplayLabel.TabIndex = 3;
            CategoryDisplayLabel.Text = "label2";
            // 
            // ItemDisplayTable
            // 
            ItemDisplayTable.AutoScroll = true;
            ItemDisplayTable.Dock = DockStyle.Fill;
            ItemDisplayTable.FlowDirection = FlowDirection.TopDown;
            ItemDisplayTable.Location = new Point(3, 51);
            ItemDisplayTable.Name = "ItemDisplayTable";
            ItemDisplayTable.Size = new Size(385, 222);
            ItemDisplayTable.TabIndex = 4;
            ItemDisplayTable.WrapContents = false;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(250, 246, 238);
            panel1.Controls.Add(SwitchWindow);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(794, 106);
            panel1.TabIndex = 1;
            // 
            // SwitchWindow
            // 
            SwitchWindow.Location = new Point(703, -3);
            SwitchWindow.Name = "SwitchWindow";
            SwitchWindow.Size = new Size(94, 29);
            SwitchWindow.TabIndex = 0;
            SwitchWindow.Text = "switch";
            SwitchWindow.UseVisualStyleBackColor = true;
            SwitchWindow.Click += SwitchWindow_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Menu;
            ClientSize = new Size(800, 450);
            Controls.Add(MainBackground);
            Name = "Form1";
            Text = "Form1";
            MainBackground.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            TabLeft.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            TabRight.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            tableLayoutPanel7.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Panel MainBackground;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel TabLeft;
        private Panel TabRight;
        private TableLayoutPanel CategoryBtnTable;
        private Label categoryLabel;
        private Label CategoryDisplayLabel;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel4;
        private Panel panel1;
        private Button SwitchWindow;
        private CustomFlowPanel ItemDisplayTable;
        private TableLayoutPanel tableLayoutPanel2;
        private CustomFlowPanel OrderListTable;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel6;
        private Label TotalPriceLabel;
        private Label TotalPriceValue;
        private TableLayoutPanel tableLayoutPanel7;
        private TouchTriggerButton PurchaseBtn;
        private TextBox CustomerCommentTextBox;
        private CustomButton ModifyOrderBtn;
    }
}
