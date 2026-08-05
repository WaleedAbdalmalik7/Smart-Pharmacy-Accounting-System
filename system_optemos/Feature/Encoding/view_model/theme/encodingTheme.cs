using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

public static class encodingTheme
{
    private static void ApplyThemeToControls(
        Control parent,
        Color containerColor,
        Color shadowColor,
        Color textColor)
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

            // ✅ أي عنصر يملك ForeColor
            var foreProp = type.GetProperty("ForeColor");
            if (foreProp?.PropertyType == typeof(Color))
            {
                foreProp.SetValue(control, textColor);
            }

            // 🔁 عناصر متداخلة
            if (control.HasChildren)
            {
                ApplyThemeToControls(control, containerColor, shadowColor, textColor);
            }
        }
    }

    public static void ApplyThemeToControlsA(Control pr)
    {
        var theme = ThemeManager.Instance.CurrentTheme;
        if (theme == null) return;

        ApplyThemeToControls(
            pr,
            theme["ButtonColor"],
            theme["SadowColor"],   // ShadowColor
            theme["TextColor"]    // ForeColor
        );
    }
}
