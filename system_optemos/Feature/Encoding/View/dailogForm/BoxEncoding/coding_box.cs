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
using system_optemos.Feature.Encoding.View.dailogForm.BoxEncoding.model;
using static system_optemos.Feature.Encoding.View.dailogForm.BoxEncoding.model.Model;

namespace system_optemos.Feature.Encoding.View.dailogForm.BoxEncoding
{
    public partial class coding_box : Form
    {
        box_DB _box_DB = new box_DB();
        int box_DB_ID = 0;
        private boxControls controls;
        public coding_box()
        {
            InitializeComponent();
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            Alltextbox();
            _box_DB.New(controls);
            _box_DB.SelectedData(dataGridView1);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);

            ThemeApplier.AllButtons(PanelButton1);

            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);

        }
        private void Alltextbox()
        {
            controls = new boxControls
            {
                Code=txt_Code,
                Name= txt_Name,

                AccountName= combo_acount_Name,
                branch=comb_branch,
                Currency_Name=combo_mony,
                IsActive=check_IsActive
            };
            _box_DB.SelectedComboBox(controls);
        }
        private void btn_add_Click(object sender, EventArgs e)
        {
            _box_DB.New(controls);
            enablecontrol(false, true, true, false, false, false, true);
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_Name)) return;
            _box_DB.Save(controls);
            _box_DB.SelectedData(dataGridView1);
            _box_DB.New(controls);
            enablecontrol(true, false, false, false, true, true, false);
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            enablecontrol(false, true, true, true, false, false, true);
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            _box_DB.DeleteData();
            _box_DB.New(controls);
            _box_DB.SelectedData(dataGridView1);
            enablecontrol(true, false, false, false, true, true, false);
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            box_DB_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _box_DB.SlectedFromDataGridView(box_DB_ID, controls);
        }

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _box_DB.SearchData(dataGridView1, txt_search.Texts.Trim());
        }
        private void enablecontrol(bool txt, bool comb, bool btnSave, bool delete, bool btnEdite, bool add, bool undo)
        {
            EnableControl.enabTextBox(txt, txt_Name);
            EnableControl.enabComboBox(comb, combo_acount_Name, combo_mony,comb_branch);
            EnableControl.enabButton(btnSave, btn_save);
            EnableControl.enabButton(delete, btn_delete);
            EnableControl.enabButton(btnEdite, btn_edit);
            EnableControl.enabButton(add, btn_add);
            EnableControl.enabButton(undo, btn_undo);
        }

        private void btn_undo_Click(object sender, EventArgs e)
        {
            _box_DB.New(controls);
            enablecontrol(true, false, false, false, true, true, false);
        }
    }
}
