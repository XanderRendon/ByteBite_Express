using ByteBite_Express.Class.CustomComponent;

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
            categoryLabel = new Label();
            FlowPanelButton = new CustomFlowPanel();
            TabRight = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            label1 = new Label();
            OrderListTable = new CustomFlowPanel();
            tableLayoutPanel7 = new TableLayoutPanel();
            PlaceOrderBtn = new CustomButton();
            ModifyOrderBtn = new CustomButton();
            CustomerCommentBox = new ByteBite_Express.Class.CustomCommentBox();
            tableLayoutPanel6 = new TableLayoutPanel();
            TotalPriceLabel = new Label();
            TotalPriceValue = new Label();
            tableLayoutPanel9 = new TableLayoutPanel();
            label3 = new Label();
            TaxRateLabel = new Label();
            SubtotalValue = new Label();
            TaxtRateValue = new Label();
            tableLayoutPanel4 = new TableLayoutPanel();
            CategoryDisplayLabel = new Label();
            ItemDisplayTable = new CustomFlowPanel();
            NumberOfItemsLabel = new Label();
            panel1 = new Panel();
            tableLayoutPanel8 = new TableLayoutPanel();
            label2 = new Label();
            logo = new PictureBox();
            MainBackground.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            TabLeft.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            TabRight.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel7.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            tableLayoutPanel9.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            panel1.SuspendLayout();
            tableLayoutPanel8.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)logo).BeginInit();
            SuspendLayout();
            // 
            // MainBackground
            // 
            MainBackground.BackColor = Color.FromArgb(245, 238, 224);
            MainBackground.Controls.Add(tableLayoutPanel1);
            MainBackground.Dock = DockStyle.Fill;
            MainBackground.Location = new Point(0, 0);
            MainBackground.Name = "MainBackground";
            MainBackground.Size = new Size(809, 356);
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
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            tableLayoutPanel1.Size = new Size(809, 356);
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
            tableLayoutPanel3.Location = new Point(3, 74);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Size = new Size(803, 279);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // TabLeft
            // 
            TabLeft.BackColor = Color.FromArgb(219, 196, 165);
            TabLeft.Controls.Add(tableLayoutPanel5);
            TabLeft.Dock = DockStyle.Fill;
            TabLeft.Location = new Point(3, 3);
            TabLeft.Name = "TabLeft";
            TabLeft.Size = new Size(194, 273);
            TabLeft.TabIndex = 1;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 1;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Controls.Add(categoryLabel, 0, 0);
            tableLayoutPanel5.Controls.Add(FlowPanelButton, 0, 1);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(0, 0);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 3;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel5.Size = new Size(194, 273);
            tableLayoutPanel5.TabIndex = 8;
            // 
            // categoryLabel
            // 
            categoryLabel.AutoSize = true;
            categoryLabel.Dock = DockStyle.Fill;
            categoryLabel.Font = new Font("Bahnschrift SemiCondensed", 15F, FontStyle.Bold);
            categoryLabel.ForeColor = Color.FromArgb(100, 36, 29);
            categoryLabel.Location = new Point(3, 0);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Padding = new Padding(10, 0, 0, 0);
            categoryLabel.Size = new Size(188, 40);
            categoryLabel.TabIndex = 0;
            categoryLabel.Text = "Categories";
            categoryLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FlowPanelButton
            // 
            FlowPanelButton.AutoScroll = true;
            FlowPanelButton.Dock = DockStyle.Fill;
            FlowPanelButton.FlowDirection = FlowDirection.TopDown;
            FlowPanelButton.Location = new Point(3, 43);
            FlowPanelButton.Name = "FlowPanelButton";
            FlowPanelButton.Size = new Size(188, 185);
            FlowPanelButton.TabIndex = 1;
            FlowPanelButton.WrapContents = false;
            // 
            // TabRight
            // 
            TabRight.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TabRight.BackColor = Color.FromArgb(202, 214, 202);
            TabRight.Controls.Add(tableLayoutPanel2);
            TabRight.Location = new Point(604, 3);
            TabRight.Name = "TabRight";
            TabRight.Size = new Size(196, 273);
            TabRight.TabIndex = 2;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 1;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Controls.Add(OrderListTable, 0, 1);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel7, 0, 5);
            tableLayoutPanel2.Controls.Add(CustomerCommentBox, 0, 4);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel6, 0, 3);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel9, 0, 2);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 6;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel2.Size = new Size(196, 273);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Bahnschrift SemiCondensed", 15F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(68, 86, 70);
            label1.Location = new Point(3, 0);
            label1.Name = "label1";
            label1.Size = new Size(190, 40);
            label1.TabIndex = 1;
            label1.Text = "Order Summary";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // OrderListTable
            // 
            OrderListTable.AutoScroll = true;
            OrderListTable.Dock = DockStyle.Fill;
            OrderListTable.FlowDirection = FlowDirection.TopDown;
            OrderListTable.Location = new Point(3, 43);
            OrderListTable.Name = "OrderListTable";
            OrderListTable.Size = new Size(190, 89);
            OrderListTable.TabIndex = 2;
            OrderListTable.WrapContents = false;
            // 
            // tableLayoutPanel7
            // 
            tableLayoutPanel7.ColumnCount = 2;
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.Controls.Add(PlaceOrderBtn, 1, 0);
            tableLayoutPanel7.Controls.Add(ModifyOrderBtn, 0, 0);
            tableLayoutPanel7.Dock = DockStyle.Fill;
            tableLayoutPanel7.Location = new Point(3, 245);
            tableLayoutPanel7.Name = "tableLayoutPanel7";
            tableLayoutPanel7.RowCount = 1;
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel7.Size = new Size(190, 25);
            tableLayoutPanel7.TabIndex = 3;
            // 
            // PlaceOrderBtn
            // 
            PlaceOrderBtn.BackColor = Color.FromArgb(126, 59, 40);
            PlaceOrderBtn.BackgroundColor = Color.FromArgb(126, 59, 40);
            PlaceOrderBtn.BorderRadius = 10;
            PlaceOrderBtn.Dock = DockStyle.Fill;
            PlaceOrderBtn.FlatAppearance.BorderSize = 0;
            PlaceOrderBtn.FlatStyle = FlatStyle.Flat;
            PlaceOrderBtn.Font = new Font("Bahnschrift SemiCondensed", 10.2F);
            PlaceOrderBtn.ForeColor = Color.FromArgb(250, 246, 238);
            PlaceOrderBtn.Location = new Point(98, 3);
            PlaceOrderBtn.Name = "PlaceOrderBtn";
            PlaceOrderBtn.Size = new Size(89, 19);
            PlaceOrderBtn.TabIndex = 3;
            PlaceOrderBtn.Text = "PLACE ORDER ->";
            PlaceOrderBtn.TextColor = Color.FromArgb(250, 246, 238);
            PlaceOrderBtn.UseVisualStyleBackColor = false;
            // 
            // ModifyOrderBtn
            // 
            ModifyOrderBtn.BackColor = Color.Transparent;
            ModifyOrderBtn.BackgroundColor = Color.Transparent;
            ModifyOrderBtn.BorderColor = Color.FromArgb(68, 86, 70);
            ModifyOrderBtn.BorderRadius = 10;
            ModifyOrderBtn.BorderSize = 2;
            ModifyOrderBtn.Dock = DockStyle.Fill;
            ModifyOrderBtn.FlatAppearance.BorderSize = 0;
            ModifyOrderBtn.FlatStyle = FlatStyle.Flat;
            ModifyOrderBtn.Font = new Font("Bahnschrift SemiCondensed", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            ModifyOrderBtn.ForeColor = Color.FromArgb(68, 86, 70);
            ModifyOrderBtn.Location = new Point(3, 3);
            ModifyOrderBtn.Name = "ModifyOrderBtn";
            ModifyOrderBtn.Size = new Size(89, 19);
            ModifyOrderBtn.TabIndex = 2;
            ModifyOrderBtn.Text = "Modify Order";
            ModifyOrderBtn.TextColor = Color.FromArgb(68, 86, 70);
            ModifyOrderBtn.UseVisualStyleBackColor = false;
            // 
            // CustomerCommentBox
            // 
            CustomerCommentBox.BackColor = Color.FromArgb(230, 240, 230);
            CustomerCommentBox.BorderColor = Color.FromArgb(68, 86, 70);
            CustomerCommentBox.BorderFocusColor = Color.FromArgb(100, 150, 120);
            CustomerCommentBox.BorderRadius = 5;
            CustomerCommentBox.Dock = DockStyle.Fill;
            CustomerCommentBox.Font = new Font("Bahnschrift SemiCondensed", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            CustomerCommentBox.ForeColor = Color.FromArgb(68, 86, 70);
            CustomerCommentBox.Location = new Point(3, 205);
            CustomerCommentBox.Multiline = true;
            CustomerCommentBox.Name = "CustomerCommentBox";
            CustomerCommentBox.Padding = new Padding(7);
            CustomerCommentBox.PlaceholderText = "Add Comment";
            CustomerCommentBox.Size = new Size(190, 34);
            CustomerCommentBox.TabIndex = 0;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 2;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.Controls.Add(TotalPriceLabel, 0, 0);
            tableLayoutPanel6.Controls.Add(TotalPriceValue, 1, 0);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(3, 178);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel6.Size = new Size(190, 21);
            tableLayoutPanel6.TabIndex = 2;
            // 
            // TotalPriceLabel
            // 
            TotalPriceLabel.AutoSize = true;
            TotalPriceLabel.Dock = DockStyle.Fill;
            TotalPriceLabel.Font = new Font("Bahnschrift SemiBold Condensed", 12F, FontStyle.Bold);
            TotalPriceLabel.Location = new Point(3, 0);
            TotalPriceLabel.Name = "TotalPriceLabel";
            TotalPriceLabel.Size = new Size(89, 21);
            TotalPriceLabel.TabIndex = 0;
            TotalPriceLabel.Text = "label2";
            TotalPriceLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TotalPriceValue
            // 
            TotalPriceValue.AutoSize = true;
            TotalPriceValue.Dock = DockStyle.Fill;
            TotalPriceValue.Font = new Font("Bahnschrift SemiBold Condensed", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TotalPriceValue.Location = new Point(98, 0);
            TotalPriceValue.Name = "TotalPriceValue";
            TotalPriceValue.Size = new Size(89, 21);
            TotalPriceValue.TabIndex = 1;
            TotalPriceValue.Text = "label2";
            TotalPriceValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel9
            // 
            tableLayoutPanel9.ColumnCount = 2;
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel9.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel9.Controls.Add(label3, 0, 0);
            tableLayoutPanel9.Controls.Add(TaxRateLabel, 0, 1);
            tableLayoutPanel9.Controls.Add(SubtotalValue, 1, 0);
            tableLayoutPanel9.Controls.Add(TaxtRateValue, 1, 1);
            tableLayoutPanel9.Dock = DockStyle.Fill;
            tableLayoutPanel9.Location = new Point(3, 138);
            tableLayoutPanel9.Name = "tableLayoutPanel9";
            tableLayoutPanel9.Padding = new Padding(0, 5, 0, 5);
            tableLayoutPanel9.RowCount = 2;
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel9.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel9.Size = new Size(190, 34);
            tableLayoutPanel9.TabIndex = 4;
            tableLayoutPanel9.Paint += tableLayoutPanel6_Paint;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Dock = DockStyle.Fill;
            label3.Font = new Font("Bahnschrift SemiCondensed", 10F);
            label3.Location = new Point(3, 5);
            label3.Name = "label3";
            label3.Size = new Size(89, 12);
            label3.TabIndex = 0;
            label3.Text = "Subtotal:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TaxRateLabel
            // 
            TaxRateLabel.AutoSize = true;
            TaxRateLabel.Dock = DockStyle.Fill;
            TaxRateLabel.Font = new Font("Bahnschrift SemiCondensed", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TaxRateLabel.Location = new Point(3, 17);
            TaxRateLabel.Name = "TaxRateLabel";
            TaxRateLabel.Size = new Size(89, 12);
            TaxRateLabel.TabIndex = 1;
            TaxRateLabel.Text = "label4";
            TaxRateLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SubtotalValue
            // 
            SubtotalValue.AutoSize = true;
            SubtotalValue.Dock = DockStyle.Fill;
            SubtotalValue.Font = new Font("Bahnschrift SemiCondensed", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            SubtotalValue.Location = new Point(98, 5);
            SubtotalValue.Name = "SubtotalValue";
            SubtotalValue.Size = new Size(89, 12);
            SubtotalValue.TabIndex = 2;
            SubtotalValue.Text = "label4";
            SubtotalValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // TaxtRateValue
            // 
            TaxtRateValue.AutoSize = true;
            TaxtRateValue.Dock = DockStyle.Fill;
            TaxtRateValue.Font = new Font("Bahnschrift SemiCondensed", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            TaxtRateValue.Location = new Point(98, 17);
            TaxtRateValue.Name = "TaxtRateValue";
            TaxtRateValue.Size = new Size(89, 12);
            TaxtRateValue.TabIndex = 3;
            TaxtRateValue.Text = "label4";
            TaxtRateValue.TextAlign = ContentAlignment.MiddleRight;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Controls.Add(CategoryDisplayLabel, 0, 0);
            tableLayoutPanel4.Controls.Add(ItemDisplayTable, 0, 2);
            tableLayoutPanel4.Controls.Add(NumberOfItemsLabel, 0, 1);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(203, 3);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 4;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 15F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 5F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 70F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel4.Size = new Size(395, 273);
            tableLayoutPanel4.TabIndex = 3;
            // 
            // CategoryDisplayLabel
            // 
            CategoryDisplayLabel.AutoSize = true;
            CategoryDisplayLabel.Dock = DockStyle.Fill;
            CategoryDisplayLabel.Font = new Font("Bahnschrift SemiCondensed", 15F, FontStyle.Bold);
            CategoryDisplayLabel.ForeColor = Color.FromArgb(100, 36, 29);
            CategoryDisplayLabel.Location = new Point(3, 0);
            CategoryDisplayLabel.Name = "CategoryDisplayLabel";
            CategoryDisplayLabel.Padding = new Padding(10, 0, 0, 0);
            CategoryDisplayLabel.Size = new Size(389, 40);
            CategoryDisplayLabel.TabIndex = 3;
            CategoryDisplayLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // ItemDisplayTable
            // 
            ItemDisplayTable.AutoScroll = true;
            ItemDisplayTable.Dock = DockStyle.Fill;
            ItemDisplayTable.FlowDirection = FlowDirection.TopDown;
            ItemDisplayTable.Location = new Point(3, 56);
            ItemDisplayTable.Name = "ItemDisplayTable";
            ItemDisplayTable.Size = new Size(389, 185);
            ItemDisplayTable.TabIndex = 4;
            ItemDisplayTable.WrapContents = false;
            // 
            // NumberOfItemsLabel
            // 
            NumberOfItemsLabel.AutoSize = true;
            NumberOfItemsLabel.Dock = DockStyle.Fill;
            NumberOfItemsLabel.Font = new Font("Bahnschrift SemiCondensed", 9F);
            NumberOfItemsLabel.ForeColor = SystemColors.GrayText;
            NumberOfItemsLabel.Location = new Point(3, 40);
            NumberOfItemsLabel.Name = "NumberOfItemsLabel";
            NumberOfItemsLabel.Padding = new Padding(10, 0, 0, 0);
            NumberOfItemsLabel.Size = new Size(389, 13);
            NumberOfItemsLabel.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(250, 246, 238);
            panel1.Controls.Add(tableLayoutPanel8);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(803, 65);
            panel1.TabIndex = 1;
            // 
            // tableLayoutPanel8
            // 
            tableLayoutPanel8.ColumnCount = 2;
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel8.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel8.Controls.Add(label2, 1, 1);
            tableLayoutPanel8.Controls.Add(logo, 0, 1);
            tableLayoutPanel8.Dock = DockStyle.Fill;
            tableLayoutPanel8.Location = new Point(0, 0);
            tableLayoutPanel8.Name = "tableLayoutPanel8";
            tableLayoutPanel8.RowCount = 3;
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tableLayoutPanel8.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel8.Size = new Size(803, 65);
            tableLayoutPanel8.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Dock = DockStyle.Left;
            label2.Font = new Font("Bahnschrift SemiCondensed", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(100, 36, 29);
            label2.ImageAlign = ContentAlignment.MiddleLeft;
            label2.Location = new Point(404, 13);
            label2.Name = "label2";
            label2.Size = new Size(242, 39);
            label2.TabIndex = 1;
            label2.Text = "ByteBite Express";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // logo
            // 
            logo.Dock = DockStyle.Right;
            logo.Image = Properties.Resources.Frame_8;
            logo.Location = new Point(293, 16);
            logo.Name = "logo";
            logo.Padding = new Padding(10, 0, 0, 0);
            logo.Size = new Size(105, 33);
            logo.SizeMode = PictureBoxSizeMode.Zoom;
            logo.TabIndex = 0;
            logo.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Menu;
            ClientSize = new Size(809, 356);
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
            tableLayoutPanel7.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            tableLayoutPanel9.ResumeLayout(false);
            tableLayoutPanel9.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            panel1.ResumeLayout(false);
            tableLayoutPanel8.ResumeLayout(false);
            tableLayoutPanel8.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)logo).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel MainBackground;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel TabLeft;
        private Panel TabRight;
        private Label categoryLabel;
        private Label CategoryDisplayLabel;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel4;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel2;
        private CustomFlowPanel OrderListTable;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel6;
        private Label TotalPriceLabel;
        private Label TotalPriceValue;
        private TableLayoutPanel tableLayoutPanel7;
        private CustomButton ModifyOrderBtn;
        private PictureBox logo;
        private Label label2;
        private TableLayoutPanel tableLayoutPanel8;
        private CustomButton PlaceOrderBtn;
        private Class.CustomCommentBox CustomerCommentBox;
        private TableLayoutPanel tableLayoutPanel9;
        private Label label3;
        private Label TaxRateLabel;
        private Label SubtotalValue;
        private Label TaxtRateValue;
        private CustomFlowPanel FlowPanelButton;
        private CustomFlowPanel ItemDisplayTable;
        private Label NumberOfItemsLabel;
    }
}
