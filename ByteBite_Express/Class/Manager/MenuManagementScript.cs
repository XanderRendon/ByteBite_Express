using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

public class MenuManagementScript
{
    private Form? MainWindow;
    private Button? modifyCategoriesBtn;
    public void Run(Form MainWindow, Button modifyCategoriesBtn)
    {
        this.MainWindow = MainWindow;
        this.modifyCategoriesBtn = modifyCategoriesBtn;
        modifyCategoriesBtn.Click += modifyCategoriesBtn_Click;
    } 
    private void modifyCategoriesBtn_Click(object sender, EventArgs e)
    {
        var window = new ModifyCategoriesPanel();
        MainWindow.Controls.Add(window);
        window.BringToFront();
        Debug.WriteLine($"Category: {AppState.SelectedItem[0]}, Item: {AppState.SelectedItem[1]}");
    }
}