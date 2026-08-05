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
using system_optemos.Feature.SystemManagement.view.dailogForm.UserManagement.Model;

namespace system_optemos.Feature.SystemManagement.view.dailogForm.UserManagement
{
    public partial class UserManagement : Form
    {
        UserDB _UserDB = new UserDB();
        int UserId = 0;
        public UserManagement()
        {
            InitializeComponent();
            _UserDB.New(txt_UserName, txt_UserPhone, txt_address,txt_PasswordNow, txt_ConfirmPassword, txt_UserCode, combo_UserType, combo_UserQualification, checkBox_InactiveToUse);
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            _UserDB.SelectedData(dataGridView1, combo_UserType, combo_UserQualification);

            txt_PasswordNow.TrailingIconClick += RjTextBox1_TrailingIconClick;
            txt_ConfirmPassword.TrailingIconClick += txt_ConfirmPassword_TrailingIconClick;
        }
        private void RjTextBox1_TrailingIconClick(object sender, EventArgs e)
        {
            ALl_funaction_for_user.SwitchIcon(txt_PasswordNow);
        }
        private void txt_ConfirmPassword_TrailingIconClick(object sender, EventArgs e)
        {
            ALl_funaction_for_user.SwitchIcon(txt_ConfirmPassword);
        }
        private void ApplyTheme()
        {
            ThemeApplier.ControlPanel(this);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.TextboxAndLabel(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            ThemeApplier.EdgPanel(ControlBoxPanel);
            DataGrideViewTheme.DataGridViewColor(dataGridView1);
        }
        private void button3d5_Click(object sender, EventArgs e)
        {
            EditPassword edi = new EditPassword();
                edi.ShowDialog();
        }

        private void btnGrantingPermissions_Click(object sender, EventArgs e)
        {
            Control_User_Valied _Control_User_Valied = new Control_User_Valied();
            _Control_User_Valied.ShowDialog();
        }

        private void button3d2_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_UserName)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_UserPhone)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_address)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_ConfirmPassword)) return;
            if (!txtBoxCheck.CheckIsEmpty(txt_UserCode)) return;
            if (txt_PasswordNow.Texts == txt_ConfirmPassword.Texts)
            {
                _UserDB.Save(txt_UserName, txt_UserPhone, txt_address, txt_ConfirmPassword, txt_UserCode, combo_UserType, combo_UserQualification, checkBox_InactiveToUse);
                _UserDB.SelectedData(dataGridView1,combo_UserType, combo_UserQualification);
                _UserDB.New(txt_UserName, txt_UserPhone, txt_address, txt_PasswordNow, txt_ConfirmPassword, txt_UserCode, combo_UserType, combo_UserQualification, checkBox_InactiveToUse);
                EnableControl.enabTextBox(true, txt_UserName, txt_UserPhone, txt_address,txt_PasswordNow, txt_ConfirmPassword, txt_UserCode);
                EnableControl.enabComboBox(false, combo_UserQualification, combo_UserType);
                EnableControl.enabButton(false, btn_Save, btn_Delete);
                EnableControl.enabButton(true, btn_edit, btn_add);
            }
            else
            {
                No_match _No_match = new No_match();
                _No_match.ShowDialog();
            }
            
        }
        private void button3d1_Click(object sender, EventArgs e)
        {
            _UserDB.New(txt_UserName, txt_UserPhone, txt_address,txt_PasswordNow, txt_ConfirmPassword, txt_UserCode, combo_UserType, combo_UserQualification, checkBox_InactiveToUse);

            EnableControl.enabTextBox(false, txt_UserName, txt_UserPhone, txt_address,txt_PasswordNow, txt_ConfirmPassword, txt_UserCode);
            EnableControl.enabComboBox(true, combo_UserQualification, combo_UserType);
            EnableControl.enabButton(false, btn_edit, btn_Delete, btn_add);
            EnableControl.enabButton(true, btn_Save);
        }
        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            UserId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);
            _UserDB.SlectedFromDataGridView(UserId, txt_UserName, txt_UserPhone, txt_address,txt_PasswordNow, txt_ConfirmPassword, txt_UserCode, combo_UserType, combo_UserQualification, checkBox_InactiveToUse);
        }
        private void txt_serch__TextChanged(object sender, EventArgs e)
        {
            _UserDB.SearchData(dataGridView1, txt_serch.Texts.Trim());
        }
        private void button3d4_Click(object sender, EventArgs e)
        {
            _UserDB.DeleteData();
            _UserDB.SelectedData(dataGridView1,combo_UserType, combo_UserQualification);
            _UserDB.New(txt_UserName, txt_UserPhone, txt_address,txt_PasswordNow, txt_ConfirmPassword, txt_UserCode, combo_UserType, combo_UserQualification, checkBox_InactiveToUse);

            EnableControl.enabTextBox(true, txt_UserName, txt_UserPhone, txt_address, txt_PasswordNow, txt_ConfirmPassword, txt_UserCode);
            EnableControl.enabComboBox(false, combo_UserQualification, combo_UserType);

            EnableControl.enabButton(false, btn_Save, btn_Delete);
            EnableControl.enabButton(true, btn_edit, btn_add);
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            EnableControl.enabTextBox(false, txt_UserName, txt_UserPhone, txt_address, txt_PasswordNow, txt_ConfirmPassword, txt_UserCode);

            EnableControl.enabComboBox(true, combo_UserQualification, combo_UserType);

            EnableControl.enabButton(true, btn_Save, btn_Delete);
            EnableControl.enabButton(false, btn_edit, btn_add);
          
        }
    }
}
