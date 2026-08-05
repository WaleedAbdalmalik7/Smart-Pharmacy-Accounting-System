using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace system_optemos.Feature.Encoding.View.dailogForm.ItemSettingEncoding
{
    public partial class stettingItems : Form
    {
        public stettingItems()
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
            ThemeApplier.AllButtons(container3d3);
            ThemeApplier.ControlPanel(smoothGroupBox1);
            ThemeApplier.ControlPanel(smoothGroupBox2);
            ThemeApplier.ControlPanel(smoothGroupBox3);
            ThemeApplier.ControlPanel(smoothGroupBox4);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);
            DataGrideViewTheme.DataGridViewColor(dataGridView2);
            DataGrideViewTheme.DataGridViewColor(dataGridView3);



        }


    }
}
