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

namespace system_optemos.Feature.MonyOperation.Presentation.view.MonyOperation
{
    public partial class MonyOperationPanel : Form
    {
        public MonyOperationPanel()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ShowAllDailogWindow.RegisterFlowItemClick(flowLayoutPanel1);
            ApplyTheme();
        }
        private void ApplyTheme()
        {
            ThemeApplier.ControlPanel(flowLayoutPanel1);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.TextboxAndLabel(this);
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
