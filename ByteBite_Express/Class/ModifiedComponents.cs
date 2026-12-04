using System;
using System.Drawing;
using System.Runtime.InteropServices;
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

public class CustomFlowPanel : FlowLayoutPanel
{
    private const int SB_HORZ = 0;
    private const int SB_VERT = 1;
    private const int WM_NCCALCSIZE = 0x0083;
    private const int WM_PAINT = 0x000F;
    private const int WM_NCPAINT = 0x0085;

    [DllImport("user32.dll")]
    private static extern bool ShowScrollBar(IntPtr hWnd, int wBar, bool bShow);
    public CustomFlowPanel() {
        AutoScroll = true;
        FlowDirection = FlowDirection.TopDown;
        WrapContents = false;
        AutoScroll = false;
        HorizontalScroll.Enabled = false;
        HorizontalScroll.Visible = false;
        HorizontalScroll.Maximum = 0;
        AutoScroll = true;
    }

    private void HideVerticalBar() {
        if (IsHandleCreated) {
            ShowScrollBar(Handle, SB_VERT, false);
        }
    }
    protected override void OnHandleCreated(EventArgs e) {
        base.OnHandleCreated(e);
        HideVerticalBar();
    }
    protected override void OnLayout(LayoutEventArgs levent) {
        base.OnLayout(levent);
        HideVerticalBar();
    }
    protected override void WndProc(ref Message m) {
        base.WndProc(ref m);
        if (m.Msg is WM_NCCALCSIZE or WM_PAINT or WM_NCPAINT) {
            HideVerticalBar();
        }
    }
}