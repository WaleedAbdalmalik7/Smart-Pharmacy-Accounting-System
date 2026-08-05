using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class SmoothGroupBox : ContainerControl
{
    private int borderRadius = 12;
    private int borderThickness = 1;
    private Color borderColor = Color.Gray;
    private Color headerBackColor = Color.White;

    public SmoothGroupBox()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.UserPaint |
                 ControlStyles.OptimizedDoubleBuffer |
                 ControlStyles.ResizeRedraw |
                 ControlStyles.SupportsTransparentBackColor, true);

        BackColor = Color.White;
        ForeColor = Color.Black;
        Font = new Font("Segoe UI", 9f);
        Padding = new Padding(12, 28, 12, 12);
    }

    // ====== Properties ======

    public int BorderRadius
    {
        get => borderRadius;
        set { borderRadius = value; Invalidate(); }
    }

    public int BorderThickness
    {
        get => borderThickness;
        set { borderThickness = value; Invalidate(); }
    }

    public Color BorderColor
    {
        get => borderColor;
        set { borderColor = value; Invalidate(); }
    }

    public Color HeaderBackColor
    {
        get => headerBackColor;
        set { headerBackColor = value; Invalidate(); }
    }

    // ====== Paint ======

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.TextRenderingHint =
            System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        e.Graphics.Clear(Parent.BackColor);

        int headerY = 10;

        Rectangle rect = new Rectangle(
            borderThickness,
            headerY,
            Width - borderThickness * 2,
            Height - borderThickness * 2 - headerY
        );

        using (GraphicsPath path = GetRoundedPath(rect, borderRadius))
        using (Pen pen = new Pen(borderColor, borderThickness))
        using (SolidBrush back = new SolidBrush(BackColor))
        {
            e.Graphics.FillPath(back, path);

            // ===== قص البوردر في منطقة النص =====
            if (!string.IsNullOrEmpty(Text))
            {
                SizeF textSize = e.Graphics.MeasureString(Text, Font);

                float textX = RightToLeft == RightToLeft.Yes
                    ? Width - textSize.Width - 32
                    : 20;

                RectangleF clipRect = new RectangleF(
                    textX - 4,
                    headerY - borderThickness,
                    textSize.Width + 8,
                    borderThickness * 2
                );

                Region oldClip = e.Graphics.Clip;
                e.Graphics.SetClip(clipRect, CombineMode.Exclude);

                e.Graphics.DrawPath(pen, path);

                e.Graphics.Clip = oldClip;

                // رسم النص
                float textY = headerY - textSize.Height / 2;
                using (SolidBrush fg = new SolidBrush(ForeColor))
                    e.Graphics.DrawString(Text, Font, fg, textX, textY);
            }
            else
            {
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    private void DrawHeaderBetweenBorder(Graphics g)
    {
        if (string.IsNullOrEmpty(Text)) return;

        SizeF textSize = g.MeasureString(Text, Font);

        float textX = RightToLeft == RightToLeft.Yes
            ? Width - textSize.Width - 32
            : 20;

        float borderY = 10;

        float textY = borderY - textSize.Height / 2;

        RectangleF bgRect = new RectangleF(
            textX - 4,
            borderY - borderThickness / 2,
            textSize.Width + 8,
            borderThickness
        );

        using (GraphicsPath bgPath = GetRoundedPath(
            Rectangle.Round(bgRect), borderThickness))
        using (SolidBrush bg = new SolidBrush(BackColor))
        using (SolidBrush fg = new SolidBrush(ForeColor))
        {
            // مسح البوردر خلف النص فقط (بدون خلفية زائدة)
            g.FillPath(bg, bgPath);

            // رسم النص في منتصف خط البوردر
            g.DrawString(Text, Font, fg, textX, textY);
        }
    }
    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        Invalidate();
    }

    protected override void OnRightToLeftChanged(EventArgs e)
    {
        base.OnRightToLeftChanged(e);
        Invalidate();
    }



    private void DrawHeader(Graphics g)
    {
        if (string.IsNullOrEmpty(Text)) return;

        SizeF textSize = g.MeasureString(Text, Font);
        RectangleF textRect = new RectangleF(
            16,
            0,
            textSize.Width + 8,
            textSize.Height + 4
        );

        using (SolidBrush bg = new SolidBrush(HeaderBackColor))
        using (SolidBrush fg = new SolidBrush(ForeColor))
        {
            g.FillRectangle(bg, textRect);
            g.DrawString(Text, Font, fg, textRect.X + 4, textRect.Y + 2);
        }
    }

    private GraphicsPath GetRoundedPath(Rectangle rect, int radius)
    {
        int d = radius * 2;
        GraphicsPath path = new GraphicsPath();

        path.AddArc(rect.X, rect.Y, d, d, 180, 90);
        path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
        path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
        path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
        path.CloseFigure();

        return path;
    }
}
