using System;
using System.Windows.Forms;

public static class ThemeHelper
    {
        public static void ApplySavedTheme(Action applyThemeAction)
        {
        string savedTheme = system_optemos.Properties.Settings.Default.SelectedTheme;
        if (string.IsNullOrEmpty(savedTheme))
            savedTheme = "LightTheme";
        ThemeManager.Instance.LoadTheme(savedTheme);
        // تغيير لاحق في الثيم

        ThemeManager.Instance.ThemeChanged += applyThemeAction;
    }

       
    }

