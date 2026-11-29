using System;
using System.Drawing;
using System.Windows.Forms;

public class LeftTabManagerScript
{
    private TouchTriggerButton[] managerButtons = Array.Empty<TouchTriggerButton>();
    private Label? ManagerDisplayLabel;
    public void Run(TouchTriggerButton[] buttons, Label displayLabel)
    {
        managerButtons = buttons;
        ManagerDisplayLabel = displayLabel;
        AppState.SelectedManagerNavChanged += SetSelectedButtonGroup;
        for (int i = 0; i < managerButtons.Length; i++)
        {
            int categoryId = i + 1;
            managerButtons[i].Click += (sender, e) => CategoryBtn_Click(categoryId);
        }
        SetSelectedButtonGroup();
    }
    private void SetSelectedButtonGroup()
    {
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
    private void CategoryBtn_Click(int value)
    {
        AppState.SelectedManagerNavValue = value;
    }
}