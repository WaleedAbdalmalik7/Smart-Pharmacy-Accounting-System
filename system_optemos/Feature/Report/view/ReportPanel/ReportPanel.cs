using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.Service.ShowAllDailogWindow;

namespace system_optemos.Feature.Report.view.ReportPanel
{
    public partial class ReportPanel : Form
    {
        public ReportPanel()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            ShowAllDailogWindow.RegisterFlowItemClick(flowLayoutPanel1);
        }
        private void ApplyTheme()
        {
            ThemeApplier.ControlPanel(flowLayoutPanel1);

            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.TextboxAndLabel(this);
        }


    }
}
