using System.Drawing;
using System.Windows.Forms;

public static class DataGrideViewTheme
    {
    public static void DataGridViewColor(DataGridView dgv)
    {
        if (dgv == null || dgv.IsDisposed) return;
        var theme = ThemeManager.Instance.CurrentTheme;
        if (theme == null) return;

        dgv.EnableHeadersVisualStyles = false;
        dgv.ColumnHeadersDefaultCellStyle.BackColor = theme["EdgPanel"];
        dgv.ColumnHeadersDefaultCellStyle.ForeColor = theme["TextColor"];

        dgv.DefaultCellStyle.BackColor = theme["ButtonColor"];
        dgv.DefaultCellStyle.ForeColor = theme["TextColor"];
        dgv.GridColor = theme["TextColor"];
        dgv.BackgroundColor = theme["ForAllControlPanel"];
        dgv.DefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;
        dgv.ColumnHeadersDefaultCellStyle.Alignment =
            DataGridViewContentAlignment.MiddleCenter;
        dgv.ColumnHeadersDefaultCellStyle.Font =
       new Font("Cairo", 10, FontStyle.Bold);
        dgv.DefaultCellStyle.Font = new Font("Cairo", 9, FontStyle.Regular);
    }
}

