using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Core.dailogShow.ForAllSave.ForAllTextBox;
using system_optemos.Core.Service.EnableControl;
using system_optemos.Feature.Encoding.View.dailogForm.DosageEncoding.Model;

namespace system_optemos.Feature.Encoding.View.dailogForm.DosageEncoding
{
    public partial class dosageCoding : Form
    {
        DosageCoding_DB _DosageCoding_DB = new DosageCoding_DB();
        int _DosageCoding_DB_ID=0;
        public dosageCoding()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            _DosageCoding_DB.New(txt_code,txt_ArName,txt_ENname,txt_Note,check_isActive);
            _DosageCoding_DB.SelectedData(dataGridView1);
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

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_code)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_ArName)) return;
            _DosageCoding_DB.Save(txt_code, txt_ArName, txt_ENname, txt_Note, check_isActive);
            _DosageCoding_DB.New(txt_code, txt_ArName, txt_ENname, txt_Note, check_isActive);
            _DosageCoding_DB.SelectedData(dataGridView1);

            EnableControl.enabTextBox(true, txt_code, txt_ArName, txt_ENname);
            EnableControl.enabButton(false, btn_save, btn_delete);
            EnableControl.enabButton(true, btn_Edite, btn_add);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            _DosageCoding_DB.New(txt_code, txt_ArName, txt_ENname, txt_Note, check_isActive);
            EnableControl.enabTextBox(false, txt_code, txt_ArName, txt_ENname,txt_Note);
            EnableControl.enabButton(true, btn_save );
            EnableControl.enabButton(false, btn_Edite, btn_add, btn_delete);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _DosageCoding_DB_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _DosageCoding_DB.SlectedFromDataGridView(_DosageCoding_DB_ID, txt_code, txt_ArName, txt_ENname, txt_Note, check_isActive);
        }

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _DosageCoding_DB.SearchData(dataGridView1, txt_search.Texts.Trim());
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            _DosageCoding_DB.DeleteData();
            _DosageCoding_DB.New(txt_code, txt_ArName, txt_ENname, txt_Note, check_isActive);
            _DosageCoding_DB.SelectedData(dataGridView1);

            EnableControl.enabTextBox(true, txt_code, txt_ArName, txt_ENname,txt_Note);
            EnableControl.enabButton(false, btn_save, btn_delete);
            EnableControl.enabButton(true, btn_Edite, btn_add);
        }
    }
}
