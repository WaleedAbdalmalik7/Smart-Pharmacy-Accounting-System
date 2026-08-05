using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using system_optemos.Feature.Settings.Presentation.view_model;

namespace system_optemos.Feature.Settings.Presentation.view.SettingPanel
{
    public partial class settingPanel : Form
    {
        public settingPanel()
        {
            InitializeComponent();

            ThemeHelper.ApplySavedTheme(ApplyTheme);
            ApplyTheme();
        }
        private void ApplyTheme()
        {
            encodingTheme.ApplyThemeToControlsA(this);
            ThemeApplier.TextboxAndLabel(this);
            ThemeApplier.ControlPanel(this);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            LanAndThemFunaction.Language_change(LanguageCombo);
            LanAndThemFunaction.Theme_change(ThemeCombo);
        }
    }
}
