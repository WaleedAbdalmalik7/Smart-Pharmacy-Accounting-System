using System;
using System.Drawing;
using System.Windows.Forms;
using system_optemos.Core.important;
using system_optemos.Feature.Home.Presentation.view.ControlPanelHome;
using system_optemos.Feature.InventoryOperations.Presentation.view.InventoryOperationsPanel;
using system_optemos.Feature.LoginScreen.Presentation.view.LoginScreen.model;
using system_optemos.Feature.MonyOperation.Presentation.view.MonyOperation;
using system_optemos.Feature.Report.view.ReportPanel;
using system_optemos.Feature.Settings.Presentation.view.SettingPanel;
using system_optemos.Feature.SystemManagement.view.panelManagement;
using system_optemos.view.PanelEncoding;

namespace system_optemos.Feature.Home.Presentation.view
{
    public partial class HomeScreen : Form
    {
        #region Initialize
        public HomeScreen()
        {
            InitializeComponent();
            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
            lable_User_name.Text = LoginDB._userName;
        } 
        private void ApplyTheme()
        {
            ThemeApplier.EdgPanel(SideMenuPanel, ControlBoxPanel, LogoPanel, PanelBottom);
            ThemeApplier.ControlPanel(ControlPanel);
            ThemeApplier.AllButtons(SideMenuPanel);
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.ControlBoxButtonColor(bunifuFormControlBox1);
        }
        #endregion
        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;
                return cp;
            }
        }
        private void MenuButtons_Click(object sender, EventArgs e)
        {
              SidMenuTimer.Start();
        }
        private void SidMenuTimer_Tick(object sender, EventArgs e)
        {
            SideMenuManager.CollapseMenu(
                 SideMenuPanel,
                 MenuButtons,
                 pictureBox1,
                 btnHome,
                 SystemSetting,

                 Encoding,
                 InventoryOperations,
                 MonyOperation,
                 Reports,
                 btnChat,
                 btn_ai,

                 btnSetting,
                 btnHelp,

                 SidMenuTimer
                 );
        }

        private void Encoding_Click(object sender, EventArgs e)
        {
            ShowFormPAnel.ShowControl<EncodingPanel>(ControlPanel, Encoding);
        }
        private void SystemSetting_Click(object sender, EventArgs e)
        {
            ShowFormPAnel.ShowControl<Management_System>(ControlPanel, SystemSetting);
            /*
            Management_System _Management_System = new Management_System() { TopLevel = false, TopMost = true };
            _Management_System.Dock = DockStyle.Fill;

            ControlPanel.Controls.Clear();

            ControlPanel.Controls.Add(_Management_System);

            _Management_System.Show();

            SystemSetting.Tag = _Management_System;

            if(SystemSetting.Tag != null)
            {
                SystemSetting.ContainerColor = Color.FromArgb(238, 36, 0);
            }
            */
        }

        private void Reports_Click(object sender, EventArgs e)
        {
            ShowFormPAnel.ShowControl<ReportPanel>(ControlPanel, Reports);
          
        }

        private void InventoryOperations_Click(object sender, EventArgs e)
        {
            ShowFormPAnel.ShowControl<Inventory_operations_pamel>(ControlPanel, InventoryOperations); 
        }
        private void MonyOperation_Click(object sender, EventArgs e)
        {

        }

        private void HomeScreen_Load(object sender, EventArgs e)
        {
            ShowFormPAnel.ShowControl<ControlPanelHomeScreen>(ControlPanel, btnHome);
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowFormPAnel.ShowControl<ControlPanelHomeScreen>(ControlPanel, btnHome);
        }

        private void MonyOperation_Click_1(object sender, EventArgs e)
        {
            ShowFormPAnel.ShowControl<MonyOperationPanel>(ControlPanel, MonyOperation);
        }

        private void btnSetting_Click(object sender, EventArgs e)
        {
            ShowFormPAnel.ShowControl<settingPanel>(ControlPanel, btnSetting);
        }

        private void btnChat_Click(object sender, EventArgs e)
        {
            //ShowFormPAnel.ShowControl<ChatScreen>(ControlPanel, btnChat);
        }

        private void btn_ai_Click(object sender, EventArgs e)
        {
            AI.Forms.MainDashboard mainDashboard = new AI.Forms.MainDashboard();
            mainDashboard.Show();
        }
    }
}
