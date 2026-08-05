using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CustomControls;

public static class SideMenuManager
{
    private static bool isExpanded = false;

    private class ControlState
    {
        public string Text { get; set; }
        public ContentAlignment TextAlign { get; set; }
        public ContentAlignment ImageAlign { get; set; }
        public Padding Padding { get; set; }
    }
    private static Dictionary<Control, ControlState> originalStates = new Dictionary<Control, ControlState>();

    #region Helpers

    private static void EnsureStatesStored(params Control[] controls)
    {
        foreach (var ctrl in controls)
        {
            if (!originalStates.ContainsKey(ctrl))
            {
                var state = new ControlState
                {
                    Text = ctrl.Text,
                    Padding = ctrl.Padding
                };

                if (ctrl is Button btn)
                {
                    state.TextAlign = btn.TextAlign;
                    state.ImageAlign = btn.ImageAlign;
                    state.Padding = btn.Padding;
                }
                else if (ctrl is Button3d btn3d)
                {
                    state.TextAlign = btn3d.TextAlignment;
                    state.ImageAlign = btn3d.ImageAlignment;
                    state.Padding = btn3d.TextPadding;
                }

                originalStates[ctrl] = state;
            }
        }
    }

    private static void RestoreControlState(Control ctrl)
    {
        if (originalStates.TryGetValue(ctrl, out var state))
        {
            ctrl.Text = state.Text;

            if (ctrl is Button btn)
            {
                btn.TextAlign = state.TextAlign;
                btn.ImageAlign = state.ImageAlign;
                btn.Padding = state.Padding;
            }
            else if (ctrl is Button3d btn3d)
            {
                btn3d.TextAlignment = state.TextAlign;
                btn3d.ImageAlignment = state.ImageAlign;
                btn3d.TextPadding = state.Padding;
            }
        }
    }

    private static void SetCollapsedState(Control ctrl)
    {
        ctrl.Text = "";

        if (ctrl is Button btn)
        {
            btn.ImageAlign = ContentAlignment.MiddleCenter;
            btn.Padding = new Padding(0);
        }
        else if (ctrl is Button3d btn3d)
        {
            btn3d.ImageAlignment = ContentAlignment.MiddleCenter;
            btn3d.TextPadding = new Padding(0);
        }
    }

    #endregion

    public static void CollapseMenu(
        Panel sidePanel,
        Control menuButtonsContainer,
        PictureBox logoPictureBox,
        Control home,
        Control systemManager,
        Control encoding,
        Control inventoryOperations,
        Control moneyOperation,
        Control reports,
        Control btnSetting,
        Control btnHelp,
        Control btnChat,
        Control btn_ai,
        Timer timer
    )
    {
        int maxWidth = 250;
        int minWidth = 70;

        var menuItems = new Control[]
        {
            home,
            systemManager,
            encoding,
            inventoryOperations,
            moneyOperation,
            reports,
            btnSetting,
            btnHelp,
            btnChat,
            btn_ai,
        };
        EnsureStatesStored(menuItems);

        int distance = isExpanded
            ? maxWidth - sidePanel.Width
            : sidePanel.Width - minWidth;

        int step = Math.Max(4, distance / 8);
        if (isExpanded)
        {
            if (sidePanel.Width < maxWidth)
            {
                sidePanel.Width += step;
                logoPictureBox.Visible = true;
                menuButtonsContainer.Dock = DockStyle.None;

                foreach (var item in menuItems)
                {
                    RestoreControlState(item);
                }
            }
            else
            {
                sidePanel.Width = maxWidth;
                timer.Stop();
                isExpanded = false;
            }
        }
        else
        {
            if (sidePanel.Width > minWidth)
            {
                sidePanel.Width -= step;
                logoPictureBox.Visible = false;
                menuButtonsContainer.Dock = DockStyle.Top;

                foreach (var item in menuItems)
                {
                    SetCollapsedState(item);
                }
            }
            else
            {
                sidePanel.Width = minWidth;
                timer.Stop();
                isExpanded = true;
            }
        }
    }
}
