using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace ByteBite_Express
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            header = new Panel();
            leftTab = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            managerNavBtn4 = new TouchTriggerButton();
            managerNavBtn3 = new TouchTriggerButton();
            managerNavBtn2 = new TouchTriggerButton();
            managerNavBtn1 = new TouchTriggerButton();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            tableLayoutPanel5 = new TableLayoutPanel();
            managerDisplayLabel = new Label();
            managerTopPanel1 = new Panel();
            tableLayoutPanel6 = new TableLayoutPanel();
            modifyCategoriesBtn = new System.Windows.Forms.Button();
            addNewItemButton = new System.Windows.Forms.Button();
            CategoryOptionBox = new System.Windows.Forms.ComboBox();
            MangerNavPanel1 = new Panel();
            mainBackground = new Panel();
            leftTab.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            managerTopPanel1.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            mainBackground.SuspendLayout();
            SuspendLayout();
            // 
            // header
            // 
            header.BackColor = Color.FromArgb(250, 246, 238);
            header.Dock = DockStyle.Fill;
            header.Location = new Point(3, 3);
            header.Name = "header";
            header.Size = new Size(794, 106);
            header.TabIndex = 0;
            // 
            // leftTab
            // 
            leftTab.BackColor = Color.FromArgb(219, 196, 165);
            leftTab.Controls.Add(tableLayoutPanel3);
            leftTab.Dock = DockStyle.Fill;
            leftTab.Location = new Point(3, 3);
            leftTab.Name = "leftTab";
            leftTab.Size = new Size(220, 326);
            leftTab.TabIndex = 0;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel3.ColumnCount = 1;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.Controls.Add(managerNavBtn4, 0, 3);
            tableLayoutPanel3.Controls.Add(managerNavBtn3, 0, 2);
            tableLayoutPanel3.Controls.Add(managerNavBtn2, 0, 1);
            tableLayoutPanel3.Controls.Add(managerNavBtn1, 0, 0);
            tableLayoutPanel3.Location = new Point(0, 52);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 4;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel3.Size = new Size(220, 244);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // managerNavBtn4
            // 
            managerNavBtn4.Dock = DockStyle.Fill;
            managerNavBtn4.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 196, 165);
            managerNavBtn4.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 196, 165);
            managerNavBtn4.FlatStyle = FlatStyle.Flat;
            managerNavBtn4.Font = new Font("Bahnschrift SemiCondensed", 10F);
            managerNavBtn4.ForeColor = Color.FromArgb(176, 60, 60);
            managerNavBtn4.Location = new Point(3, 186);
            managerNavBtn4.Name = "managerNavBtn4";
            managerNavBtn4.Size = new Size(214, 55);
            managerNavBtn4.TabIndex = 3;
            managerNavBtn4.TabStop = false;
            managerNavBtn4.Text = "Purchase History";
            managerNavBtn4.TextAlign = ContentAlignment.MiddleLeft;
            managerNavBtn4.UseVisualStyleBackColor = true;
            // 
            // managerNavBtn3
            // 
            managerNavBtn3.Dock = DockStyle.Fill;
            managerNavBtn3.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 196, 165);
            managerNavBtn3.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 196, 165);
            managerNavBtn3.FlatStyle = FlatStyle.Flat;
            managerNavBtn3.Font = new Font("Bahnschrift SemiCondensed", 10F);
            managerNavBtn3.ForeColor = Color.FromArgb(176, 60, 60);
            managerNavBtn3.Location = new Point(3, 125);
            managerNavBtn3.Name = "managerNavBtn3";
            managerNavBtn3.Size = new Size(214, 55);
            managerNavBtn3.TabIndex = 2;
            managerNavBtn3.TabStop = false;
            managerNavBtn3.Text = "Menu Management";
            managerNavBtn3.TextAlign = ContentAlignment.MiddleLeft;
            managerNavBtn3.UseVisualStyleBackColor = true;
            // 
            // managerNavBtn2
            // 
            managerNavBtn2.Dock = DockStyle.Fill;
            managerNavBtn2.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 196, 165);
            managerNavBtn2.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 196, 165);
            managerNavBtn2.FlatStyle = FlatStyle.Flat;
            managerNavBtn2.Font = new Font("Bahnschrift SemiCondensed", 10F);
            managerNavBtn2.ForeColor = Color.FromArgb(176, 60, 60);
            managerNavBtn2.Location = new Point(3, 64);
            managerNavBtn2.Name = "managerNavBtn2";
            managerNavBtn2.Size = new Size(214, 55);
            managerNavBtn2.TabIndex = 1;
            managerNavBtn2.TabStop = false;
            managerNavBtn2.Text = "Order Queue";
            managerNavBtn2.TextAlign = ContentAlignment.MiddleLeft;
            managerNavBtn2.UseVisualStyleBackColor = true;
            // 
            // managerNavBtn1
            // 
            managerNavBtn1.Dock = DockStyle.Fill;
            managerNavBtn1.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 196, 165);
            managerNavBtn1.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 196, 165);
            managerNavBtn1.FlatStyle = FlatStyle.Flat;
            managerNavBtn1.Font = new Font("Bahnschrift SemiCondensed", 10F);
            managerNavBtn1.ForeColor = Color.FromArgb(176, 60, 60);
            managerNavBtn1.Location = new Point(3, 3);
            managerNavBtn1.Name = "managerNavBtn1";
            managerNavBtn1.Size = new Size(214, 55);
            managerNavBtn1.TabIndex = 0;
            managerNavBtn1.TabStop = false;
            managerNavBtn1.Text = "Dashboard";
            managerNavBtn1.TextAlign = ContentAlignment.MiddleLeft;
            managerNavBtn1.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(header, 0, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 75F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28.5714283F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 71.42857F));
            tableLayoutPanel2.Controls.Add(leftTab, 0, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel4, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 115);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(794, 332);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 1;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel4.Controls.Add(tableLayoutPanel5, 0, 0);
            tableLayoutPanel4.Controls.Add(MangerNavPanel1, 0, 1);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(229, 3);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 2;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 15.7894735F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 84.2105255F));
            tableLayoutPanel4.Size = new Size(562, 326);
            tableLayoutPanel4.TabIndex = 1;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 2;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tableLayoutPanel5.Controls.Add(managerDisplayLabel, 0, 0);
            tableLayoutPanel5.Controls.Add(managerTopPanel1, 1, 0);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Location = new Point(3, 3);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 1;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel5.Size = new Size(556, 45);
            tableLayoutPanel5.TabIndex = 0;
            // 
            // managerDisplayLabel
            // 
            managerDisplayLabel.AutoSize = true;
            managerDisplayLabel.Dock = DockStyle.Fill;
            managerDisplayLabel.Font = new Font("Bahnschrift", 15F, FontStyle.Bold);
            managerDisplayLabel.Location = new Point(3, 0);
            managerDisplayLabel.Name = "managerDisplayLabel";
            managerDisplayLabel.Padding = new Padding(10, 0, 0, 0);
            managerDisplayLabel.Size = new Size(216, 45);
            managerDisplayLabel.TabIndex = 0;
            managerDisplayLabel.Text = "label1";
            managerDisplayLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // managerTopPanel1
            // 
            managerTopPanel1.Controls.Add(tableLayoutPanel6);
            managerTopPanel1.Dock = DockStyle.Fill;
            managerTopPanel1.Location = new Point(225, 3);
            managerTopPanel1.Name = "managerTopPanel1";
            managerTopPanel1.Size = new Size(328, 39);
            managerTopPanel1.TabIndex = 1;
            // 
            // tableLayoutPanel6
            // 
            tableLayoutPanel6.ColumnCount = 3;
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel6.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tableLayoutPanel6.Controls.Add(modifyCategoriesBtn, 1, 0);
            tableLayoutPanel6.Controls.Add(addNewItemButton, 2, 0);
            tableLayoutPanel6.Controls.Add(CategoryOptionBox, 0, 0);
            tableLayoutPanel6.Dock = DockStyle.Fill;
            tableLayoutPanel6.Location = new Point(0, 0);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            tableLayoutPanel6.RowCount = 1;
            tableLayoutPanel6.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel6.Size = new Size(328, 39);
            tableLayoutPanel6.TabIndex = 0;
            // 
            // modifyCategoriesBtn
            // 
            modifyCategoriesBtn.Dock = DockStyle.Fill;
            modifyCategoriesBtn.Font = new Font("Bahnschrift SemiCondensed", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            modifyCategoriesBtn.Location = new Point(134, 3);
            modifyCategoriesBtn.Name = "modifyCategoriesBtn";
            modifyCategoriesBtn.Size = new Size(92, 33);
            modifyCategoriesBtn.TabIndex = 2;
            modifyCategoriesBtn.Text = "Modify Categories";
            modifyCategoriesBtn.UseVisualStyleBackColor = true;
            // 
            // addNewItemButton
            // 
            addNewItemButton.Dock = DockStyle.Fill;
            addNewItemButton.Font = new Font("Bahnschrift SemiCondensed", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addNewItemButton.Location = new Point(232, 3);
            addNewItemButton.Name = "addNewItemButton";
            addNewItemButton.Size = new Size(93, 33);
            addNewItemButton.TabIndex = 1;
            addNewItemButton.Text = "Add New Item";
            addNewItemButton.UseVisualStyleBackColor = true;
            // 
            // CategoryOptionBox
            // 
            CategoryOptionBox.Dock = DockStyle.Fill;
            CategoryOptionBox.FormattingEnabled = true;
            CategoryOptionBox.Location = new Point(3, 3);
            CategoryOptionBox.Name = "CategoryOptionBox";
            CategoryOptionBox.Size = new Size(125, 28);
            CategoryOptionBox.TabIndex = 0;
            // 
            // MangerNavPanel1
            // 
            MangerNavPanel1.AutoScroll = true;
            MangerNavPanel1.Dock = DockStyle.Fill;
            MangerNavPanel1.Location = new Point(3, 54);
            MangerNavPanel1.Name = "MangerNavPanel1";
            MangerNavPanel1.Size = new Size(556, 269);
            MangerNavPanel1.TabIndex = 1;
            // 
            // mainBackground
            // 
            mainBackground.BackColor = Color.FromArgb(245, 238, 224);
            mainBackground.Controls.Add(tableLayoutPanel1);
            mainBackground.Dock = DockStyle.Fill;
            mainBackground.Location = new Point(0, 0);
            mainBackground.Name = "mainBackground";
            mainBackground.Size = new Size(800, 450);
            mainBackground.TabIndex = 0;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(mainBackground);
            Name = "Form2";
            Text = "Form2";
            leftTab.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            managerTopPanel1.ResumeLayout(false);
            tableLayoutPanel6.ResumeLayout(false);
            mainBackground.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel header;
        private TableLayoutPanel tableLayoutPanel1;
        //private Panel panel2;
        private TableLayoutPanel tableLayoutPanel2;
        private Panel leftTab;
        private TableLayoutPanel tableLayoutPanel3;
        private TouchTriggerButton managerNavBtn1;
        private TouchTriggerButton managerNavBtn2;
        private TouchTriggerButton managerNavBtn3;
        private TouchTriggerButton managerNavBtn4;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel5;
        private Label managerDisplayLabel;
        private Panel MangerNavPanel1;
        private Panel mainBackground;
        private System.Windows.Forms.Button addNewItemButton;
        private System.Windows.Forms.ComboBox CategoryOptionBox;
        private Panel managerTopPanel1;
        private TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.Button modifyCategoriesBtn;
    }
}