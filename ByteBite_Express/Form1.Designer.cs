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
            CategoryBtnTable = new TableLayoutPanel();
            categoryLabel = new Label();
            TabRight = new Panel();
            tableLayoutPanel4 = new TableLayoutPanel();
            CategoryDisplayLabel = new Label();
            ItemDisplayTable = new FlowLayoutPanel();
            panel1 = new Panel();
            SwitchWindow = new Button();
            MainBackground.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            TabLeft.SuspendLayout();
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
            TabLeft.Controls.Add(CategoryBtnTable);
            TabLeft.Controls.Add(categoryLabel);
            TabLeft.Dock = DockStyle.Fill;
            TabLeft.Location = new Point(3, 3);
            TabLeft.Name = "TabLeft";
            TabLeft.Size = new Size(192, 326);
            TabLeft.TabIndex = 1;
            // 
            // CategoryBtnTable
            // 
            CategoryBtnTable.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CategoryBtnTable.ColumnCount = 1;
            CategoryBtnTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            CategoryBtnTable.Location = new Point(3, 52);
            CategoryBtnTable.Name = "CategoryBtnTable";
            CategoryBtnTable.RowCount = 6;
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.RowStyles.Add(new RowStyle(SizeType.Percent, 16.666666F));
            CategoryBtnTable.Size = new Size(186, 232);
            CategoryBtnTable.TabIndex = 7;
            // 
            // categoryLabel
            // 
            categoryLabel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            categoryLabel.AutoSize = true;
            categoryLabel.Font = new Font("Bahnschrift SemiCondensed", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            categoryLabel.ForeColor = Color.FromArgb(100, 36, 29);
            categoryLabel.Location = new Point(5, 20);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(110, 28);
            categoryLabel.TabIndex = 0;
            categoryLabel.Text = "Categories";
            // 
            // TabRight
            // 
            TabRight.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TabRight.BackColor = Color.FromArgb(154, 171, 145);
            TabRight.Location = new Point(598, 3);
            TabRight.Name = "TabRight";
            TabRight.Size = new Size(193, 326);
            TabRight.TabIndex = 2;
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
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 20.930233F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 58.13954F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 20.930233F));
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
            CategoryDisplayLabel.Size = new Size(385, 68);
            CategoryDisplayLabel.TabIndex = 3;
            CategoryDisplayLabel.Text = "label2";
            // 
            // ItemDisplayTable
            // 
            ItemDisplayTable.AutoScroll = true;
            ItemDisplayTable.Dock = DockStyle.Fill;
            ItemDisplayTable.FlowDirection = FlowDirection.TopDown;
            ItemDisplayTable.Location = new Point(3, 71);
            ItemDisplayTable.Name = "ItemDisplayTable";
            ItemDisplayTable.Size = new Size(385, 183);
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
            TabLeft.PerformLayout();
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
        private FlowLayoutPanel ItemDisplayTable;
    }
}
