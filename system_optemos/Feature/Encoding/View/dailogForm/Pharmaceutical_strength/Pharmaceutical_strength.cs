using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.Service.EnableControl;

namespace system_optemos.NewFolder2
{
    public partial class Pharmaceutical_strength : Form
    {
        Pharmaceutical_strength_DB _Pharmaceutical_strength_DB=new Pharmaceutical_strength_DB();

        int _Pharmaceutical_strength_ID =0;
        public Pharmaceutical_strength()
        {
            InitializeComponent();
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _Pharmaceutical_strength_DB.New(
                text_Code,
                txt_ARname,
                txt_ENname,
                checkbox_Inactive
                );
            _Pharmaceutical_strength_DB.SelectedData(dataGridView1);
            _Pharmaceutical_strength_DB.New(text_Code, txt_ARname, txt_ENname, checkbox_Inactive);

        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);
            ThemeApplier.ControlPanel(smoothGroupBox1);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);
        }
        private void btn_Add_Click(object sender, EventArgs e)
        {
            _Pharmaceutical_strength_DB.New(text_Code, txt_ARname, txt_ENname, checkbox_Inactive);
            enablecontrol(false, true, false, false, false);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _Pharmaceutical_strength_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _Pharmaceutical_strength_DB.SlectedFromDataGridView(_Pharmaceutical_strength_ID, text_Code, txt_ARname, txt_ENname, checkbox_Inactive);
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            _Pharmaceutical_strength_DB.Save(text_Code, txt_ARname, txt_ENname, checkbox_Inactive);
            _Pharmaceutical_strength_DB.SelectedData(dataGridView1);
            _Pharmaceutical_strength_DB.New(text_Code, txt_ARname, txt_ENname, checkbox_Inactive);
            enablecontrol(true, false, false, true, true);
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            _Pharmaceutical_strength_DB.DeleteData();
            _Pharmaceutical_strength_DB.SelectedData(dataGridView1);
            _Pharmaceutical_strength_DB.New(text_Code, txt_ARname, txt_ENname, checkbox_Inactive);
            enablecontrol(true, false, false, true, true);
        }

        private void text_search__TextChanged(object sender, EventArgs e)
        {
            _Pharmaceutical_strength_DB.SearchData(dataGridView1, text_search.Texts.Trim());
        }
        private void enablecontrol(
        bool txt, bool btnSave, bool delete, bool btnEdite, bool add)
        {
            EnableControl.enabTextBox(txt, txt_ARname, txt_ENname);
            EnableControl.enabButton(btnSave, btn_save);
            EnableControl.enabButton(delete, btn_Delete);
            EnableControl.enabButton(btnEdite, btn_Edite);
            EnableControl.enabButton(add, btn_Add);
        }

        private void btn_Edite_Click(object sender, EventArgs e)
        {
            enablecontrol(false, true, true, false, false);
        }
    }
}
