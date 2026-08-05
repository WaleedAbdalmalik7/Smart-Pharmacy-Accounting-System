using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.Home.Presentation.view.ControlPanelHome
{
    public partial class ControlPanelHomeScreen : Form
    {
        public ControlPanelHomeScreen()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
        }
        private void ApplyTheme()
        {
            ThemeApplier.ControlPanel(this);

            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.TextboxAndLabel(this);
        }

        private void ControlPanelHomeScreen_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
