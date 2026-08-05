using System.Windows.Forms;
using system_optemos.Core.important;

namespace system_optemos.Feature.Settings.Presentation.view_model
{
    public static class LanAndThemFunaction
    {
        public static void Language_change(ComboBox com)
        {
            if (com.SelectedIndex == 0)
            {
                new Dal().SaveAppSettings("language", "en-US");
                Application.Restart();
            }
               
            else if (com.SelectedIndex == 1)
            {
                new Dal().SaveAppSettings("language", "ar");
                Application.Restart();
            }
        } 
        public static void Theme_change(ComboBox com)
        {
            if (com.SelectedIndex == 0)
            {
                ThemeManager.Instance.LoadTheme("DarkTheme");
            }
               
            else if (com.SelectedIndex == 1)
            {
                ThemeManager.Instance.LoadTheme("LightTheme");
            }
        }
    }
}
