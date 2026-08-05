using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.Encoding.View.dailogForm.CodItemChronic
{
    public partial class codItemChronic : Form
    {
        public codItemChronic()
        {
            InitializeComponent();
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);

            ThemeApplier.AllButtons(PanelButton1);
            ThemeApplier.ControlPanel(smoothGroupBox1);

            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);



        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void codItemChronic_Load(object sender, EventArgs e)
        {

        }

        private void container3d1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
