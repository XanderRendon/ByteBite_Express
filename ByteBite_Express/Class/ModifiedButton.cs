using System;
using System.Drawing;
using System.Windows.Forms;

public class TouchTriggerButton : Button
{
    public TouchTriggerButton()
    {
        SetStyle(ControlStyles.Selectable, false);
        SetStyle(ControlStyles.UserMouse, true);
        TabStop = false;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0; // Optional: remove border completely
        //FlatAppearance.MouseOverBackColor = Color.Transparent;
        //FlatAppearance.MouseDownBackColor = Color.Transparent;
        FlatAppearance.BorderSize = 0;
        SyncHoverColors();
    }
    protected override void OnBackColorChanged(EventArgs e)
    {
        base.OnBackColorChanged(e);
        SyncHoverColors();
    }
    private void SyncHoverColors()
    {
        FlatAppearance.MouseOverBackColor = BackColor;
        FlatAppearance.MouseDownBackColor = BackColor;
    }

    protected override bool ShowFocusCues => false;

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        base.OnMouseDown(mevent);
        Parent?.Focus();
    }
}