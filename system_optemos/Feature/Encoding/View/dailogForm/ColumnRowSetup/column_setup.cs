using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.Encoding.View.dailogForm.ColumnRowSetup.model;

namespace system_optemos.view
{
    public partial class column_setup : Form
    {
        ColumnRow_DB _ColumnRow_DB = new ColumnRow_DB();
        int _ColumnRow_ID = 0;
        string _ColumnName = "Column";
        public column_setup()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _ColumnRow_DB.New(txt_ColumnName, txt_ColumnNumber);
            _ColumnRow_DB.SelectedData(dataGridView1,_ColumnName);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);

        }
  
        private void btn_save_Click(object sender, EventArgs e)
        {
            _ColumnRow_DB.Save(txt_ColumnName,txt_ColumnNumber, _ColumnName);
        }
    }
}
