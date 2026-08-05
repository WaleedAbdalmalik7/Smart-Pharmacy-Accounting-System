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
using system_optemos.Core.Service.ShowAllDailogWindow;
using system_optemos.Feature.Encoding.View.dailogForm.EncodingSupplierFile.Model;
using static system_optemos.Feature.Encoding.View.dailogForm.Medicine_package.Model.model;

namespace system_optemos.Feature.Encoding.View.dailogForm.EncodingSupplierFile
{
    public partial class supplier_incoding : Form
    {
        private SuplierControls controls;
        Supplier_DB _Supplier_DB = new Supplier_DB();
        int _Supplier_DB_ID =0;

        #region Initialize
        public supplier_incoding()
        {
            InitializeComponent();
            ShowAllDailogWindow.RegisterFlowItemClick(this);
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            alltxt();
            getComboBox();
            _Supplier_DB.New(controls);
            _Supplier_DB.SelectedData(dataGridView1);
        }
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlPanel(this);
            ThemeApplier.AllButtons(container3d3);
            ThemeApplier.ControlPanel(smoothGroupBox1);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.TextboxAndLabel(this);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);
        }
        #endregion
        private void alltxt()
        {
            controls = new SuplierControls
            {
                Code = txt_code,
                Name = txt_Name,
                Address = txt_address,
                phone = txt_phone,
                mobile = txt_Mobile,
                email = txt_email,
                webSite = txt_webSite,
                GroupName = combo_Group,
                AcountTree = combo_Acount_Name,

                IsAvtive = check_IsActive,
                AllowEdit = check_allow
            };
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_Name)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_address)) return;
            _Supplier_DB.Save(controls);
            _Supplier_DB.SelectedData(dataGridView1);
            _Supplier_DB.New(controls);
            enablecontrol(true,false ,false, false, true, true,false);
        }
        private void btn_Edit_Click(object sender, EventArgs e)
        {
            enablecontrol(false,true, true, true, false, false,true);
        }
        private void btn_delete_Click(object sender, EventArgs e)
        {
            _Supplier_DB.DeleteData();
            _Supplier_DB.SelectedData(dataGridView1);
            _Supplier_DB.New(controls);
            enablecontrol(true,false,false, false, true, true,false);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            _Supplier_DB.New(controls);
            enablecontrol(false,true ,true, false, false, false,true);
        }
   

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _Supplier_DB_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _Supplier_DB.SlectedFromDataGridView(_Supplier_DB_ID, controls);
        }
        private void txt_search__TextChanged(object sender, EventArgs e)
        {
            _Supplier_DB.SearchData(dataGridView1, txt_search.Texts.Trim());
        }
        private void enablecontrol( bool txt,bool comb, bool btnSave, bool delete, bool btnEdite, bool add,bool undo)
        {
            EnableControl.enabTextBox(txt, txt_Name, txt_address, txt_email, txt_Mobile, txt_phone, txt_webSite);
            EnableControl.enabComboBox(comb, combo_Group, combo_Acount_Name);
            EnableControl.enabButton(btnSave, btn_save);
            EnableControl.enabButton(delete, btn_delete);
            EnableControl.enabButton(btnEdite, btn_Edit);
            EnableControl.enabButton(add, btn_add);
            EnableControl.enabButton(undo, btn_undo);
        }

        private void getComboBox()
        {
            var com = new comboBoxGroup
            {
                GroupName = combo_Group,
                
            };
            _Supplier_DB.SelectedComboBox(com);
        }

        private void btn_undo_Click(object sender, EventArgs e)
        {
            _Supplier_DB.New(controls);
            enablecontrol(true, false, false, false, true, true,false);
        }
    }
}
