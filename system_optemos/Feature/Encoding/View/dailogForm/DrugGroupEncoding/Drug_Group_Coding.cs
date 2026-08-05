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
using system_optemos.Feature.Encoding.View.dailogForm.DrugGroupEncoding.Model;

namespace system_optemos.Feature.Encoding.View.dailogForm.DrugGroupEncoding
{
    public partial class Drug_Group_Coding : Form
    {
        DrugGroup_DB _DrugGroup_DB = new DrugGroup_DB();
        int _DrugGroup_ID = 0;
        public Drug_Group_Coding()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            _DrugGroup_DB.New(txt_code,txt_NameAr,txt_NameEn,combo_GroupType,combo_ParentGroup, date_CreationDate,check_IsActive);
            _DrugGroup_DB.SelectedData(dataGridView1, combo_GroupType, combo_ParentGroup);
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
            if (!txtBoxCheck.CheckIsEmpty(txt_code)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_NameAr)) return;
            _DrugGroup_DB.Save(txt_code, txt_NameAr, txt_NameEn, combo_GroupType, combo_ParentGroup, date_CreationDate, check_IsActive);
            _DrugGroup_DB.New(txt_code, txt_NameAr, txt_NameEn, combo_GroupType, combo_ParentGroup, date_CreationDate, check_IsActive);
            _DrugGroup_DB.SelectedData(dataGridView1, combo_GroupType, combo_ParentGroup);

            EnableControl.enabTextBox(true, txt_code, txt_NameAr, txt_NameEn);
            EnableControl.enabComboBox(false, combo_GroupType, combo_ParentGroup);
            EnableControl.enabButton(false, btn_save, btn_delete);
            EnableControl.enabButton(true, btn_Edite, btn_add);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            _DrugGroup_DB.New(txt_code, txt_NameAr, txt_NameEn, combo_GroupType, combo_ParentGroup, date_CreationDate, check_IsActive);

            EnableControl.enabTextBox(false, txt_code, txt_NameAr, txt_NameEn);
            EnableControl.enabComboBox(true, combo_GroupType, combo_ParentGroup);
            EnableControl.enabButton(true, btn_save);
            EnableControl.enabButton(false, btn_Edite, btn_add, btn_delete);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _DrugGroup_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _DrugGroup_DB.SlectedFromDataGridView(_DrugGroup_ID, txt_code, txt_NameAr, txt_NameEn, combo_GroupType, combo_ParentGroup, date_CreationDate, check_IsActive);
        }

        private void rjTextBox4__TextChanged(object sender, EventArgs e)
        {
            _DrugGroup_DB.SearchData(dataGridView1, txt_search.Texts.Trim());
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            _DrugGroup_DB.DeleteData();
            _DrugGroup_DB.New(txt_code, txt_NameAr, txt_NameEn, combo_GroupType, combo_ParentGroup, date_CreationDate, check_IsActive);
            _DrugGroup_DB.SelectedData(dataGridView1, combo_GroupType, combo_ParentGroup);

            EnableControl.enabTextBox(true, txt_code, txt_NameAr, txt_NameEn);
            EnableControl.enabComboBox(false, combo_GroupType, combo_ParentGroup);
            EnableControl.enabButton(false, btn_save, btn_delete);
            EnableControl.enabButton(true, btn_Edite, btn_add);
        }

        private void btn_Edite_Click(object sender, EventArgs e)
        {
            EnableControl.enabTextBox(false, txt_code, txt_NameAr, txt_NameEn);
            EnableControl.enabComboBox(true, combo_GroupType, combo_ParentGroup);
            EnableControl.enabButton(true, btn_save, btn_delete);
            EnableControl.enabButton(false, btn_Edite, btn_add);
        }
    }
}
