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
using system_optemos.Feature.LoginScreen.Presentation.view.LoginScreen.model;
using system_optemos.Feature.SystemManagement.view.dailogForm.UserManagement.Model;

namespace system_optemos.Feature.LoginScreen.Presentation.view.LoginScreen
{
    public partial class LoginScreen : Form
    {
        public LoginScreen()
        {
            InitializeComponent();
            LoginDB.SelectedDataForUserNAme(combo_userName);

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            txt_Password.TrailingIconClick += txt_Password_TrailingIconClick;
        }
        private void ApplyTheme()
        {
            ThemeApplier.ControlPanel(this);
            ThemeApplier.EdgPanel(ControlBoxPanel);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.TextboxAndLabel(this);
        }
        private void txt_Password_TrailingIconClick(object sender, EventArgs e)
        {
            ALl_funaction_for_user.SwitchIcon(txt_Password);
        }
        private void btn_login_Click(object sender, EventArgs e)
        {
            if (!txtBoxCheck.CheckIsEmpty(txt_Password)) return;
            LoginDB.Login(combo_userName.Text,txt_Password.Texts,contrlPanel,this);
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
