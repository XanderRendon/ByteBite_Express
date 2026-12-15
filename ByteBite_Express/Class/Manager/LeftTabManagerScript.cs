using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using ByteBite_Express;

public class LeftTabManagerScript
{
    private TouchTriggerButton[] managerButtons = Array.Empty<TouchTriggerButton>();
    private Label? ManagerDisplayLabel;
    private Form? MainWindow;
    private TableLayoutPanel? SubHeader;
    private TableLayoutPanel? MainPanel;
    public void Run(TouchTriggerButton[] buttons, Label displayLabel, Form mainWindow, TableLayoutPanel subHeader, TableLayoutPanel mainPanel)
    {
        managerButtons = buttons;
        ManagerDisplayLabel = displayLabel;
        MainWindow = mainWindow;
        SubHeader = subHeader;
        MainPanel = mainPanel;
        Debug.WriteLine(SubHeader.Name, " - Menu Management 1");
        AppState.SelectedManagerNavChanged += ChangePanelContent;
        for (int i = 0; i < managerButtons.Length; i++)
        {
            int categoryId = i + 1;
            managerButtons[i].Click += (sender, e) => CategoryBtn_Click(categoryId);
        }
        SetSelectedButtonGroup();
    }
    private void ChangePanelContent() {
        CustomFunction.ClearRowControls(MainPanel, 1);
        CustomFunction.ClearColumnControls(SubHeader, 1);
        SetSelectedButtonGroup();

        if (AppState.SelectedManagerNavValue == 1) {
            var panelSection = new DashboardPanel(MainWindow, MainPanel, SubHeader);
            panelSection.ActiveOrdersClicked += () => { AppState.SelectedManagerNavValue = 2; };
            panelSection.CompletedOrdersClicked += () => { AppState.SelectedManagerNavValue = 4; };
            panelSection.LowStockAlertClicked += () => { AppState.SelectedManagerNavValue = 3; };
            panelSection.OpenPurchaseHistoryClicked += () => { AppState.SelectedManagerNavValue = 4; };
            MainPanel.Controls.Add(panelSection, 0, 1);
        }
        else if (AppState.SelectedManagerNavValue == 2) {
            var panelSection = new OrderQueuePanel(MainWindow, MainPanel, SubHeader);
            //panelSection.LoadProducts();
            //DatabaseHelper.AddedItemToDatabase += panelSection.LoadProducts;
            MainPanel.Controls.Add(panelSection, 0, 1);
        }
        else if (AppState.SelectedManagerNavValue == 3) {
            var panelSection = new MenuManagementPanel(MainWindow, MainPanel, SubHeader);
            panelSection.LoadProducts();
            //DatabaseHelper.AddedItemToDatabase += panelSection.LoadProducts; --------------------------------------------------
            MainPanel.Controls.Add(panelSection, 0, 1);
        }
        else if (AppState.SelectedManagerNavValue == 4)
        {
            var panelSection = new OrderHistoryPanel(MainWindow, MainPanel, SubHeader);
            //panelSection.LoadOrders();
            //DatabaseHelper.AddedOrderToDatabase += panelSection.LoadOrders;
            MainPanel.Controls.Add(panelSection, 0, 1);
        }
    }
    private void SetSelectedButtonGroup() {
        if (AppState.SelectedManagerNavValue < 1 || AppState.SelectedManagerNavValue > managerButtons.Length) { return; }
        foreach (TouchTriggerButton btn in managerButtons)
        {
            btn.Enabled = true;
            btn.BackColor = Color.Transparent;
        }
        managerButtons[AppState.SelectedManagerNavValue - 1].Enabled = false;
        managerButtons[AppState.SelectedManagerNavValue - 1].BackColor = Color.FromArgb(245, 238, 224);
        ManagerDisplayLabel.Text = managerButtons[AppState.SelectedManagerNavValue - 1].Text;
    }
    private void CategoryBtn_Click(int value) {
        AppState.SelectedManagerNavValue = value;
    }
}