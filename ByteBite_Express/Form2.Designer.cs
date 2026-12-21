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
            tableLayoutPanel4 = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            leftTab = new Panel();
            tableLayoutPanel3 = new TableLayoutPanel();
            managerNavBtn4 = new TouchTriggerButton();
            managerNavBtn3 = new TouchTriggerButton();
            managerNavBtn2 = new TouchTriggerButton();
            managerNavBtn1 = new TouchTriggerButton();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2 = new TableLayoutPanel();
            MainPanel = new TableLayoutPanel();
            SubHeader = new TableLayoutPanel();
            managerDisplayLabel = new Label();
            mainBackground = new Panel();
            header.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            leftTab.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            MainPanel.SuspendLayout();
            SubHeader.SuspendLayout();
            mainBackground.SuspendLayout();
            SuspendLayout();
            // 
            // header
            // 
            header.BackColor = Color.FromArgb(250, 246, 238);
            header.Controls.Add(tableLayoutPanel4);
            header.Dock = DockStyle.Fill;
            header.Location = new Point(3, 3);
            header.Name = "header";
            header.Size = new Size(794, 84);
            header.TabIndex = 0;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 2;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(pictureBox1, 0, 1);
            tableLayoutPanel4.Controls.Add(label1, 1, 1);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Location = new Point(0, 0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 3;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel4.Size = new Size(794, 84);
            tableLayoutPanel4.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Right;
            pictureBox1.Image = Properties.Resources.Frame_81;
            pictureBox1.Location = new Point(269, 19);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(125, 44);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Dock = DockStyle.Left;
            label1.Font = new Font("Bahnschrift SemiCondensed", 19.8000011F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(100, 36, 29);
            label1.Location = new Point(400, 16);
            label1.Name = "label1";
            label1.Size = new Size(242, 50);
            label1.TabIndex = 1;
            label1.Text = "ByteBite Express";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // leftTab
            // 
            leftTab.BackColor = Color.FromArgb(219, 196, 165);
            leftTab.Controls.Add(tableLayoutPanel3);
            leftTab.Dock = DockStyle.Fill;
            leftTab.Location = new Point(3, 3);
            leftTab.Name = "leftTab";
            leftTab.Size = new Size(152, 348);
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
            tableLayoutPanel3.Size = new Size(152, 266);
            tableLayoutPanel3.TabIndex = 0;
            // 
            // managerNavBtn4
            // 
            managerNavBtn4.Dock = DockStyle.Fill;
            managerNavBtn4.FlatAppearance.MouseDownBackColor = Color.FromArgb(219, 196, 165);
            managerNavBtn4.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 196, 165);
            managerNavBtn4.FlatStyle = FlatStyle.Flat;
            managerNavBtn4.Font = new Font("Bahnschrift SemiCondensed", 13F);
            managerNavBtn4.ForeColor = Color.FromArgb(176, 60, 60);
            managerNavBtn4.Location = new Point(3, 201);
            managerNavBtn4.Name = "managerNavBtn4";
            managerNavBtn4.Size = new Size(146, 62);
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
            managerNavBtn3.Font = new Font("Bahnschrift SemiCondensed", 13F);
            managerNavBtn3.ForeColor = Color.FromArgb(176, 60, 60);
            managerNavBtn3.Location = new Point(3, 135);
            managerNavBtn3.Name = "managerNavBtn3";
            managerNavBtn3.Size = new Size(146, 60);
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
            managerNavBtn2.Font = new Font("Bahnschrift SemiCondensed", 13F);
            managerNavBtn2.ForeColor = Color.FromArgb(176, 60, 60);
            managerNavBtn2.Location = new Point(3, 69);
            managerNavBtn2.Name = "managerNavBtn2";
            managerNavBtn2.Size = new Size(146, 60);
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
            managerNavBtn1.Font = new Font("Bahnschrift SemiCondensed", 13F);
            managerNavBtn1.ForeColor = Color.FromArgb(176, 60, 60);
            managerNavBtn1.Location = new Point(3, 3);
            managerNavBtn1.Name = "managerNavBtn1";
            managerNavBtn1.Size = new Size(146, 60);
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
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 80F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 80F));
            tableLayoutPanel2.Controls.Add(leftTab, 0, 0);
            tableLayoutPanel2.Controls.Add(MainPanel, 1, 0);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(3, 93);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 1;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel2.Size = new Size(794, 354);
            tableLayoutPanel2.TabIndex = 1;
            // 
            // MainPanel
            // 
            MainPanel.ColumnCount = 1;
            MainPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            MainPanel.Controls.Add(SubHeader, 0, 0);
            MainPanel.Dock = DockStyle.Fill;
            MainPanel.Location = new Point(161, 3);
            MainPanel.Name = "MainPanel";
            MainPanel.RowCount = 2;
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            MainPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            MainPanel.Size = new Size(630, 348);
            MainPanel.TabIndex = 1;
            // 
            // SubHeader
            // 
            SubHeader.ColumnCount = 2;
            SubHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            SubHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            SubHeader.Controls.Add(managerDisplayLabel, 0, 0);
            SubHeader.Dock = DockStyle.Fill;
            SubHeader.Location = new Point(3, 3);
            SubHeader.Name = "SubHeader";
            SubHeader.RowCount = 1;
            SubHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            SubHeader.Size = new Size(624, 28);
            SubHeader.TabIndex = 0;
            // 
            // managerDisplayLabel
            // 
            managerDisplayLabel.AutoSize = true;
            managerDisplayLabel.Dock = DockStyle.Fill;
            managerDisplayLabel.Font = new Font("Bahnschrift", 15F, FontStyle.Bold);
            managerDisplayLabel.Location = new Point(3, 0);
            managerDisplayLabel.Name = "managerDisplayLabel";
            managerDisplayLabel.Padding = new Padding(10, 0, 0, 0);
            managerDisplayLabel.Size = new Size(243, 28);
            managerDisplayLabel.TabIndex = 0;
            managerDisplayLabel.Text = "label1";
            managerDisplayLabel.TextAlign = ContentAlignment.MiddleLeft;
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
            header.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            leftTab.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            MainPanel.ResumeLayout(false);
            SubHeader.ResumeLayout(false);
            SubHeader.PerformLayout();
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
        private TableLayoutPanel MainPanel;
        private TableLayoutPanel SubHeader;
        private Label managerDisplayLabel;
        private Panel mainBackground;
        private TableLayoutPanel tableLayoutPanel4;
        private PictureBox pictureBox1;
        private Label label1;
    }
}