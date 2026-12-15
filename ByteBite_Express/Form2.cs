using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ByteBite_Express
{
    public partial class Form2 : Form
    {
        private readonly TouchTriggerButton[] managerNavButtons;
        private readonly LeftTabManagerScript leftTabManagerScript = new LeftTabManagerScript();
        public Form2()
        {
            InitializeComponent();
            managerNavButtons = new[] { managerNavBtn1, managerNavBtn2, managerNavBtn3, managerNavBtn4 };
            leftTabManagerScript.Run(managerNavButtons, managerDisplayLabel, this, SubHeader, MainPanel);
            
        }



        protected override bool ProcessCmdKey(ref Message msg, Keys keyData) {
            if (keyData == (Keys.Control | Keys.Shift | Keys.M)) {
                OpenSecretClientShortcut();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void OpenSecretClientShortcut() {
            Program.ShowClientWindow();
        }
    }
}
