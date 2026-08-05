using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel; // تم إضافتها

/// <summary>
/// A custom Label control for Windows Forms that maintains its ForeColor
/// even when the Enabled property is set to false.
/// This prevents the "grayed out" appearance while still disabling mouse/keyboard interaction.
/// </summary>
[ToolboxBitmap(typeof(Label))]
public class CustomLabel : Label
{
    // New property to allow external theme application to override ForeColor
    [Browsable(false)] // Hide from designer properties
    public Color ThemeColor { get; set; } = Color.Empty;

    // The core of the solution is to override the OnPaint method.
    // When a control is disabled (Enabled = false), Windows Forms usually
    // calls the base OnPaint which draws the text in a SystemColors.GrayText.
    protected override void OnPaint(PaintEventArgs e)
    {
        // 1. Check if the control is disabled.
        if (!this.Enabled)
        {
            // 2. If disabled, we take over the drawing process.
            // We use the Graphics object provided in the PaintEventArgs.

            // Get the color the user actually set (this.ForeColor).
            Color desiredColor = this.ForeColor;

            // Use ThemeColor if set, otherwise fall back to ForeColor.
            if (this.ThemeColor != Color.Empty)
            {
                desiredColor = this.ThemeColor;
            }

            // Get the text alignment flags.
            TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak;

            // Draw the text manually using the desired color.
            // TextRenderer is preferred over e.Graphics.DrawString for better
            // compatibility with the default Windows Forms rendering style.
            TextRenderer.DrawText(
                e.Graphics,
                this.Text,
                this.Font,
                this.ClientRectangle, // The area to draw the text in
                desiredColor,
                flags
            );

            // 3. We return here, preventing the base class's OnPaint from being called,
            // which would have drawn the grayed-out text.
            return;
        }

        // 4. If the control is enabled, let the base class handle the drawing normally.
        base.OnPaint(e);
    }
}
