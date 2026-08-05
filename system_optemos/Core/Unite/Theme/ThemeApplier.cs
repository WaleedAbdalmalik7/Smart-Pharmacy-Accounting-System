using Bunifu.UI.WinForms;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

public static class ThemeApplier
{
    private static void SetBackgroundPanel(Control control, Color color)
    {
        PropertyInfo bgProp = control.GetType().GetProperty("BackgroundColor");
        if (bgProp != null && bgProp.PropertyType == typeof(Color))
        {
            bgProp.SetValue(control, color);
            return;
        }
        control.BackColor = color;
    }
    public static void SetIconColor(Control control, Color color)
    {
        var icon = control.GetType().GetProperty("IconColor");
        if (icon != null && icon.PropertyType == typeof(Color))
            icon.SetValue(control, color);
    }
    public static void SetFore(Control control, Color color)
    {
        control.ForeColor = color;
    }
    public static void EdgPanel(params Control[] controls)
    {
        var theme = ThemeManager.Instance.CurrentTheme;
        if (theme == null) return;

        foreach (var control in controls)
        {
            SetBackgroundPanel(control, theme["EdgPanel"]);
        }
    }
    public static void ControlPanel(params Control[] controls)
    {
        var theme = ThemeManager.Instance.CurrentTheme;
        if (theme == null) return;

        foreach (var control in controls)
        {
            SetBackgroundPanel(control, theme["ForAllControlPanel"]);
        }
    }
    public static void AllButtons(Control parent)
    {
        var theme = ThemeManager.Instance.CurrentTheme;
        if (theme == null) return;

        ApplyButtonsRecursive(parent, theme);
    }

    private static void ApplyButtonsRecursive(Control parent, IDictionary<string, Color> theme)
    {
        foreach (Control control in parent.Controls)
        {
            if (control is Button)
            {
                SetBackgroundPanel(control, theme["ButtonColor"]);
                SetIconColor(control, theme["TextColor"]);
                SetFore(control, theme["TextColor"]);
            }
            if (control.HasChildren)
            {
                ApplyButtonsRecursive(control, theme);
            }
        }
    }
    public static void ApplyThemeToControls(
    Control parent,
    Color containerColor,
    Color shadowColor,
    Color labelTextColor)
    {
        foreach (Control control in parent.Controls)
        {
            var type = control.GetType();

            // 🔹 ContainerColor
            var containerProp = type.GetProperty("ContainerColor");
            if (containerProp?.PropertyType == typeof(Color))
            {
                containerProp.SetValue(control, containerColor);
            }

            // 🔹 ShadowColor
            var shadowProp = type.GetProperty("ShadowColor");
            if (shadowProp?.PropertyType == typeof(Color))
            {
                shadowProp.SetValue(control, shadowColor);
            }

            // 🔹 Label
            if (control is Label lbl)
            {
                lbl.ForeColor = labelTextColor;
            }

            // 🔁 عناصر متداخلة
            if (control.HasChildren)
            {
                ApplyThemeToControls(control, containerColor, shadowColor, labelTextColor);
            }
        }
    }


    private static void ApplyFormControlBoxColors(
    BunifuFormControlBox controlBox,
    Color closeColor
    
        )
    {
        if (controlBox == null) return;

        controlBox.CloseBoxOptions.IconColor = closeColor;
        controlBox.MinimizeBoxOptions.IconColor = closeColor;
        controlBox.MaximizeBoxOptions.IconColor = closeColor;
    }

    public static void ControlBoxButtonColor(BunifuFormControlBox controlBox)
    {
        var theme = ThemeManager.Instance.CurrentTheme;
        if (theme == null) return;
        ApplyFormControlBoxColors(
                controlBox,
              theme["TextColor"]
               );

    }

    private static void ApplyTextAndFieldColors(
      Control parent,
      Color textColor,
      Color fieldBackColor,
      Color fieldTextColor)
    {
        foreach (Control control in parent.Controls)
        {
            // 🔹 Label → نص فقط
            if (control is Label lbl)
            {
                lbl.ForeColor = textColor;
            }
            // 🔹 TextBox → حقل + نص
            else if (control is TextBox txt)
            {
                txt.BackColor = fieldBackColor;
                txt.ForeColor = fieldTextColor;
            }
            else if (control is ComboBox combox)
            {
                combox.BackColor = fieldBackColor;
                combox.ForeColor = fieldTextColor;
            }
            else if (control is CustomControls.RJControls.RJTextBox rjTxt)
            {
                rjTxt.BackColor = fieldBackColor;
                rjTxt.ForeColor = fieldTextColor;
                rjTxt.BorderColor = textColor;
            }

            // 🔁 عناصر متداخلة
            if (control.HasChildren)
            {
                ApplyTextAndFieldColors(control, textColor, fieldBackColor, fieldTextColor);
            }
        }
    }
    public static void TextboxAndLabel(Control parent)
    {
        var theme = ThemeManager.Instance.CurrentTheme;
        if (theme == null) return;
        ApplyTextAndFieldColors(
    parent,
    theme["TextColor"],                 // Label text
    theme["EdgPanel"],  // TextBox background
    theme["TextColor"]             // TextBox text
);
    }
   public static void CalenderColor(DateTimePicker DTP)
    {
        var theme = ThemeManager.Instance.CurrentTheme;
        if (theme == null) return;

        DTP.CalendarForeColor = theme["TextColor"];
        DTP.CalendarMonthBackground = theme["EdgPanel"];

        DTP.CalendarTitleBackColor= theme["EdgPanel"];
    }
}
