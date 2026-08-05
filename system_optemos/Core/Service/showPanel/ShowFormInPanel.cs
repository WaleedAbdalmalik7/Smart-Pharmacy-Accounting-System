using System.Drawing;
using System.Windows.Forms;
public static class ShowFormPAnel
{
    public static void ShowControl<TypeOfForm>(Panel targetPanel, Control _buttons) where TypeOfForm : Form, new()
    {

        TypeOfForm controlToShow = new TypeOfForm()
        {
            TopLevel = false,
            TopMost = true,
            Dock = DockStyle.Fill
        };
        targetPanel.Controls.Clear();
        targetPanel.Controls.Add(controlToShow);

        controlToShow.Show();
        _buttons.Tag = controlToShow;

        if (_buttons != null)
        {
            var type = _buttons.GetType();
            var containerProp = type.GetProperty("ContainerColor");

            if (containerProp?.PropertyType == typeof(Color))
            {
                containerProp.SetValue(_buttons, Color.FromArgb(238, 36, 0));
            }
        }
    }

}
