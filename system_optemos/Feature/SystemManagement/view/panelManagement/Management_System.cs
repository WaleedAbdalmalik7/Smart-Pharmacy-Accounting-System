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
using system_optemos.Feature.SystemManagement.view.dailogForm.UserManagement;

namespace system_optemos.Feature.SystemManagement.view.panelManagement
{
    public partial class Management_System : Form
    {
        public Management_System()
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

        private void button3d3_Click(object sender, EventArgs e)
        {
            //UserManagement _UserManagement = new UserManagement();
            //_UserManagement.ShowDialog();
        }
    }
}
