using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CustomControls
{
    [System.ComponentModel.DesignTimeVisible(true)]
    [ToolboxItem(true)]
    public class Container3d : Panel
    {
        private Color _containerColor = SystemColors.Control;
        private Color _borderColor = SystemColors.ControlDark;
        private Color _shadowColor = Color.FromArgb(100, 0, 0, 0);
        private int _borderRadius = 10;
        private int _shadowOffset = 4;
        private int _borderWidth = 1;

        [Category("Appearance"), Localizable(true)]
        public Color ContainerColor { get => _containerColor; set { _containerColor = value; Invalidate(); } }

        [Category("Appearance"), Localizable(true)]
        public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }

        [Category("Appearance"), Localizable(true)]
        public Color ShadowColor { get => _shadowColor; set { _shadowColor = value; Invalidate(); } }

        [Category("Appearance"), Localizable(true)]
        public int BorderRadius { get => _borderRadius; set { _borderRadius = value; Invalidate(); } }

        [Category("Appearance"), Localizable(true)]
        public int ShadowOffset { get => _shadowOffset; set { _shadowOffset = value; Invalidate(); } }

        [Category("Appearance"), Localizable(true)]
        public int BorderWidth { get => _borderWidth; set { _borderWidth = value; Invalidate(); } }

        public Container3d()
        {
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            this.BackColor = Color.Transparent;
            this.Padding = new Padding(0, 0, _shadowOffset, _shadowOffset);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // الحاوية الفعلية (بدون مساحة الظل)
            Rectangle containerRect = new Rectangle(0, 0, this.Width - _shadowOffset - 1, this.Height - _shadowOffset - 1);

            // 1. رسم الظل
            if (_shadowOffset > 0)
            {
                Rectangle shadowRect = new Rectangle(_shadowOffset, _shadowOffset, containerRect.Width, containerRect.Height);
                using (GraphicsPath shadowPath = GetRoundedRect(shadowRect, _borderRadius))
                using (SolidBrush shadowBrush = new SolidBrush(_shadowColor))
                {
                    g.FillPath(shadowBrush, shadowPath);
                }
            }

            // 2. رسم الخلفية والحدود
            using (GraphicsPath containerPath = GetRoundedRect(containerRect, _borderRadius))
            {
                using (SolidBrush containerBrush = new SolidBrush(_containerColor))
                {
                    g.FillPath(containerBrush, containerPath);
                }

                if (_borderWidth > 0)
                {
                    using (Pen borderPen = new Pen(_borderColor, _borderWidth))
                    {
                        g.DrawPath(borderPen, containerPath);
                    }
                }

                // 3. قص العناصر الفرعية (Clipping) لتلتزم بالزوايا المنحنية
                // نستخدم SetClip بدلاً من Region للحفاظ على رسم الظل خارج منطقة القص
                g.SetClip(containerPath);
            }
        }

        // لضمان أن العناصر الفرعية لا تتجاوز الحدود عند الرسم التلقائي
        protected override void OnControlAdded(ControlEventArgs e)
        {
            base.OnControlAdded(e);
            UpdateChildClip();
        }

        private void UpdateChildClip()
        {
            // ملاحظة: في WinForms، الـ Clipping الصارم للعناصر الفرعية داخل Panel 
            // يتطلب عادةً وضعها داخل حاوية داخلية أو استخدام Region بحذر.
            // الحل الأمثل هنا هو ضبط الـ Padding لمنع العناصر من الوصول لمنطقة الظل.
            this.Padding = new Padding(0, 0, _shadowOffset, _shadowOffset);
        }

        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int diameter = Math.Max(1, radius * 2);
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(rect.Location, size);

            if (radius <= 0) { path.AddRectangle(rect); return path; }

            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            UpdateChildClip();
            Invalidate();
        }
    }
}
