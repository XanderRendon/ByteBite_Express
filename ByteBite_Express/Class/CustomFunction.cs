
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;
using ByteBite_Express.Class.CustomComponent;

public static class CustomFunction {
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

    public static int GetSafeRowWidth(CustomFlowPanel listContainer) {
        return Math.Max(100, listContainer.ClientSize.Width - 6);
    }
    public static void UpdateRowWidths(CustomFlowPanel listContainer) {
        int width = GetSafeRowWidth(listContainer);
        foreach (Control ctrl in listContainer.Controls) {
            ctrl.Width = width;
        }
    }
}
