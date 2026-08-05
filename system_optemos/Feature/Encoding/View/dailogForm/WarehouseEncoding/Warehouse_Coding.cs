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
using system_optemos.Feature.Encoding.View.dailogForm.WarehouseEncoding.model;

namespace system_optemos.Feature.Encoding.View.dailogForm.WarehouseEncoding
{
    public partial class Warehouse_Coding : Form
    {
        warehouse_DB _warehouse_DB = new warehouse_DB();
        int _warehouse_DB_ID = 0;
        public Warehouse_Coding()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            _warehouse_DB.New(txt_Code,txt_NameAr,txt_NameEn,combo_Branch,check_IsActive);
            _warehouse_DB.SelectedData(dataGridView1,combo_Branch);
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
            if (!txtBoxCheck.CheckIsEmpty(txt_Code)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_NameAr)) return;
            _warehouse_DB.Save(txt_Code, txt_NameAr, txt_NameEn, combo_Branch, check_IsActive);
            _warehouse_DB.New(txt_Code, txt_NameAr, txt_NameEn, combo_Branch, check_IsActive);
            _warehouse_DB.SelectedData(dataGridView1, combo_Branch);


            EnableControl.enabTextBox(true, txt_Code, txt_NameAr, txt_NameEn);
            EnableControl.enabComboBox(false,  combo_Branch);
            EnableControl.enabButton(false, btn_save, btn_delete);
            EnableControl.enabButton(true, btn_Edite, btn_add);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            _warehouse_DB.New(txt_Code, txt_NameAr, txt_NameEn, combo_Branch, check_IsActive);

            EnableControl.enabTextBox(false, txt_Code, txt_NameAr, txt_NameEn);
            EnableControl.enabComboBox(true, combo_Branch);
            EnableControl.enabButton(true, btn_save);
            EnableControl.enabButton(false, btn_Edite, btn_add, btn_delete);
        }

        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _warehouse_DB.SearchData(dataGridView1, txt_search.Texts.Trim());
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _warehouse_DB_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _warehouse_DB.SlectedFromDataGridView(_warehouse_DB_ID, txt_Code, txt_NameAr, txt_NameEn, combo_Branch, check_IsActive);
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            _warehouse_DB.DeleteData();
            _warehouse_DB.New(txt_Code, txt_NameAr, txt_NameEn, combo_Branch, check_IsActive);
            _warehouse_DB.SelectedData(dataGridView1, combo_Branch);

            EnableControl.enabTextBox(true, txt_Code, txt_NameAr, txt_NameEn);
            EnableControl.enabComboBox(false, combo_Branch);
            EnableControl.enabButton(false, btn_save, btn_delete);
            EnableControl.enabButton(true, btn_Edite, btn_add );
        }

        private void btn_Edite_Click(object sender, EventArgs e)
        {

            EnableControl.enabTextBox(false, txt_Code, txt_NameAr, txt_NameEn);
            EnableControl.enabComboBox(true, combo_Branch);
            EnableControl.enabButton(true, btn_save, btn_delete);
            EnableControl.enabButton(false, btn_Edite, btn_add );
        }
    }
}
