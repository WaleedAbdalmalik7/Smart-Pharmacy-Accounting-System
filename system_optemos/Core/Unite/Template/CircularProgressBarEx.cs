using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Windows.Forms.Design;

// إضافة هذه السمة تجعل العنصر يعمل كحاوية (Container) في مصمم النماذج
[Designer(typeof(ParentControlDesigner))]
public class CircularProgressBar : Control
{
    private int _value = 0;
    private int _maximum = 100;
    private int _thickness = 10;
    private bool _showText = true;

    private Color _progressColor = Color.DeepSkyBlue;
    private Color _backCircleColor = Color.Gainsboro;

    public CircularProgressBar()
    {
        DoubleBuffered = true;
        Size = new Size(150, 150);
        Font = new Font("Bahnschrift", 20, FontStyle.Bold);
        ForeColor = _progressColor;

        // تعيين النمط للسماح بوضع عناصر داخلية
        SetStyle(ControlStyles.ContainerControl, true);
    }

    // ===================== Progress =====================

    [Category("Progress")]
    public int Value
    {
        get => _value;
        set
        {
            _value = Math.Max(0, Math.Min(value, _maximum));
            Invalidate();
        }
    }

    [Category("Progress")]
    public int Maximum
    {
        get => _maximum;
        set
        {
            _maximum = Math.Max(1, value);
            Invalidate();
        }
    }

    // ===================== Appearance =====================

    [Category("Appearance")]
    public int Thickness
    {
        get => _thickness;
        set
        {
            _thickness = Math.Max(1, value);
            Invalidate();
        }
    }

    [Category("Appearance")]
    public Color ProgressColor
    {
        get => _progressColor;
        set
        {
            _progressColor = value;
            ForeColor = value;
            Invalidate();
        }
    }

    [Category("Appearance")]
    public Color BackCircleColor
    {
        get => _backCircleColor;
        set
        {
            _backCircleColor = value;
            Invalidate();
        }
    }

    [Category("Appearance")]
    public bool ShowText
    {
        get => _showText;
        set
        {
            _showText = value;
            Invalidate();
        }
    }

    // ===================== Paint =====================

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

        int size = Math.Min(Width, Height) - Thickness;
        Rectangle rect = new Rectangle(
            Thickness / 2,
            Thickness / 2,
            size,
            size
        );

        using (Pen backPen = new Pen(BackCircleColor, Thickness))
        using (Pen progressPen = new Pen(ProgressColor, Thickness))
        {
            // الخلفية
            e.Graphics.DrawArc(backPen, rect, 0, 360);

            // التقدم
            float sweepAngle = 360f * Value / Maximum;
            e.Graphics.DrawArc(progressPen, rect, -90, sweepAngle);
        }

        // النص في المنتصف (اختياري)
        if (ShowText)
        {
            string text = $"{Value}%";
            SizeF textSize = e.Graphics.MeasureString(text, Font);

            using (Brush b = new SolidBrush(ForeColor))
            {
                e.Graphics.DrawString(
                    text,
                    Font,
                    b,
                    (Width - textSize.Width) / 2,
                    (Height - textSize.Height) / 2
                );
            }
        }
    }
}
