
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

public static class CustomFunction{
    public static void ClosePopup(Panel window)
    {
        //Closed?.Invoke();
        window.Visible = false;
        if (window.Parent != null) {
            window.Parent.Controls.Remove(window);
        }
        window.Dispose();
    }
    public static IEnumerable<Control> GetAllChildControls(Control parent) {
        foreach (Control child in parent.Controls) {
            yield return child;
            foreach (Control nested in GetAllChildControls(child)) {
                yield return nested;
            }
        }
    }
    public static void ClearRowControls(TableLayoutPanel panel, int targetRow) {
        panel.SuspendLayout();
        try {
            for (int i = panel.Controls.Count - 1; i >= 0; i--) {
                Control ctrl = panel.Controls[i];
                if (panel.GetRow(ctrl) == targetRow) {
                    panel.Controls.RemoveAt(i);
                    ctrl.Dispose();
                }
            }
        }
        finally {
            panel.ResumeLayout();
        }
    }
    public static void ClearColumnControls(TableLayoutPanel panel, int targetColumn) {
        panel.SuspendLayout();
        try {
            for (int i = panel.Controls.Count - 1; i >= 0; i--) {
                Control ctrl = panel.Controls[i];
                if (panel.GetColumn(ctrl) == targetColumn) {
                    panel.Controls.RemoveAt(i);
                    ctrl.Dispose();
                }
            }
        }
        finally {
            panel.ResumeLayout();
        }
    }

    public static int GetSafeRowWidth(FlowLayoutPanel listContainer) {
        // ClientSize.Width shrinks automatically once the vertical scrollbar appears
        int scrollbarAllowance = listContainer.VerticalScroll.Visible
            ? 0
            : SystemInformation.VerticalScrollBarWidth;

        return Math.Max(
            100,
            listContainer.ClientSize.Width
                - scrollbarAllowance
                - listContainer.Padding.Horizontal
                - 6 // accounts for 3px left + 3px right row margin
        );
    }
    public static void UpdateRowWidths(FlowLayoutPanel listContainer) {
        int width = GetSafeRowWidth(listContainer);
        foreach (Control ctrl in listContainer.Controls) {
            ctrl.Width = width;
        }
    }
}
