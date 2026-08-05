using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Core.dailogShow.ForAllSave
{
    public partial class successfulDeleted : Form
    {
        public successfulDeleted()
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
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.EdgPanel(ControlBoxPanel);
        }


        private void btn_OK_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
