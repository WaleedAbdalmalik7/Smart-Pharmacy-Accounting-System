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

namespace system_optemos.NewFolder1
{
    public partial class Medicine_package : Form
    {
        Medicine_package_DB _Medicine_package_DB=new Medicine_package_DB();
        int _Medicine_package_ID=0;
        public Medicine_package()
        {
            InitializeComponent();
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();

            _Medicine_package_DB.New(txt_Code,txt_ARname,txt_ENname,checkbox_Inactive);
            _Medicine_package_DB.SelectedData(dataGridView1);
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
            _Medicine_package_DB.New(txt_Code,txt_ARname, txt_ENname, checkbox_Inactive);
            enablecontrol(false, true, false, false, false);
        }

        private void dataGridView1_CellDoubleClick(object sender,DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _Medicine_package_ID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _Medicine_package_DB.SlectedFromDataGridView(_Medicine_package_ID,txt_Code,txt_ARname,txt_ENname,checkbox_Inactive);
        }

        private void text_search__TextChanged(object sender, EventArgs e)
        {
            _Medicine_package_DB.SearchData(dataGridView1,text_search.Texts.Trim());
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_Code)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_ARname)) return;
            _Medicine_package_DB.Save(txt_Code, txt_ARname, txt_ENname, checkbox_Inactive);
            _Medicine_package_DB.SelectedData(dataGridView1);
            _Medicine_package_DB.New(txt_Code, txt_ARname, txt_ENname, checkbox_Inactive);
            enablecontrol(true, false, false, true, true);
        }
        private void btn_Delete_Click(object sender, EventArgs e)
        {
            _Medicine_package_DB.DeleteData();
            _Medicine_package_DB.SelectedData(dataGridView1);
            _Medicine_package_DB.New(txt_Code,txt_ARname,txt_ENname,checkbox_Inactive);
            enablecontrol(true, false, false, true, true);
        }

        private void btn_Edite_Click(object sender, EventArgs e)
        {
            enablecontrol(false,true,true,false,false);
        }
        private void enablecontrol(
          bool txt,bool btnSave,bool delete,bool btnEdite,bool add)
        {
            EnableControl.enabTextBox(txt,txt_ARname,txt_ENname);
            EnableControl.enabButton(btnSave, btn_save);
            EnableControl.enabButton(delete, btn_Delete);
            EnableControl.enabButton(btnEdite, btn_Edite);
            EnableControl.enabButton(add, btn_add);
        }
    }
}
