using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace CustomControls
{
    [System.ComponentModel.DesignTimeVisible(true)]
    public class Button3d : Control
    {
        #region Fields
        private Color _containerColor = Color.FromArgb(240, 240, 240);
        private Color _hoverColor = Color.FromArgb(220, 220, 220);
        private Color _pressedColor = Color.FromArgb(200, 200, 200);
        private Color _borderColor = Color.Gray;
        private Color _shadowColor = Color.FromArgb(100, 0, 0, 0);
        private int _borderRadius = 10;
        private int _shadowOffset = 4;
        private int _borderWidth = 1;
        private bool _isHovering = false;
        private bool _isPressed = false;

        private Image _image;
        private ContentAlignment _imageAlignment = ContentAlignment.MiddleLeft;
        private Padding _imagePadding = new Padding(5);
        private Size _imageSize = new Size(24, 24);

        private string _text = "Button3d";
        private ContentAlignment _textAlignment = ContentAlignment.MiddleCenter;
        private Padding _textPadding = new Padding(5);
        private float _lineSpacing = 1.0f;
        #endregion

        #region Properties
        [Category("Appearance")] public Color ContainerColor { get => _containerColor; set { _containerColor = value; Invalidate(); } }
        [Category("Appearance")] public Color HoverColor { get => _hoverColor; set { _hoverColor = value; Invalidate(); } }
        [Category("Appearance")] public Color PressedColor { get => _pressedColor; set { _pressedColor = value; Invalidate(); } }
        [Category("Appearance")] public Color BorderColor { get => _borderColor; set { _borderColor = value; Invalidate(); } }
        [Category("Appearance")] public Color ShadowColor { get => _shadowColor; set { _shadowColor = value; Invalidate(); } }
        [Category("Appearance")] public int BorderRadius { get => _borderRadius; set { _borderRadius = value; Invalidate(); } }
        [Category("Appearance")] public int ShadowOffset { get => _shadowOffset; set { _shadowOffset = value; Invalidate(); } }
        [Category("Appearance")] public int BorderWidth { get => _borderWidth; set { _borderWidth = value; Invalidate(); } }
        [Category("Appearance")] public Image Image { get => _image; set { _image = value; Invalidate(); } }
        [Category("Appearance")] public ContentAlignment ImageAlignment { get => _imageAlignment; set { _imageAlignment = value; Invalidate(); } }
        [Category("Appearance")] public Padding ImagePadding { get => _imagePadding; set { _imagePadding = value; Invalidate(); } }
        [Category("Appearance")] public Size ImageSize { get => _imageSize; set { _imageSize = value; Invalidate(); } }

        [Category("Appearance"), Browsable(true), DesignerSerializationVisibility(DesignerSerializationVisibility.Visible), Localizable(true)]
        public override string Text { get => _text; set { _text = value; Invalidate(); } }

        [Category("Appearance")] public ContentAlignment TextAlignment { get => _textAlignment; set { _textAlignment = value; Invalidate(); } }
        [Category("Appearance")] public Padding TextPadding { get => _textPadding; set { _textPadding = value; Invalidate(); } }

        [Category("Appearance")]
        [Description("The spacing between lines of text (1.0 is default).")]
        public float LineSpacing { get => _lineSpacing; set { _lineSpacing = value; Invalidate(); } }
        #endregion

        public Button3d()
        {
            // تفعيل DoubleBuffered لمنع الوميض
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;
            this.Size = new Size(120, 45);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Rectangle containerRect = new Rectangle(
                _borderWidth,
                _borderWidth,
                this.Width - _shadowOffset - _borderWidth * 2,
                this.Height - _shadowOffset - _borderWidth * 2
            );

            if (!_isPressed)
            {
                Rectangle shadowRect = new Rectangle(containerRect.X + _shadowOffset, containerRect.Y + _shadowOffset, containerRect.Width, containerRect.Height);
                using (GraphicsPath path = GetRoundedRect(shadowRect, _borderRadius))
                using (SolidBrush brush = new SolidBrush(_shadowColor))
                    g.FillPath(brush, path);
            }

            Color drawColor = _isPressed ? _pressedColor : (_isHovering ? _hoverColor : _containerColor);
            Rectangle drawRect = _isPressed ? new Rectangle(containerRect.X + _shadowOffset / 2, containerRect.Y + _shadowOffset / 2, containerRect.Width, containerRect.Height) : containerRect;

            using (GraphicsPath path = GetRoundedRect(drawRect, _borderRadius))
            using (SolidBrush brush = new SolidBrush(drawColor))
                g.FillPath(brush, path);

            if (_borderWidth > 0)
            {
                using (GraphicsPath path = GetRoundedRect(drawRect, _borderRadius))
                using (Pen pen = new Pen(_borderColor, _borderWidth))
                    g.DrawPath(pen, path);
            }

            DrawContent(g, drawRect);
        }

        private void DrawContent(Graphics g, Rectangle rect)
        {
            bool isRtl = this.RightToLeft == RightToLeft.Yes;

            if (_image != null)
            {
                ContentAlignment imageAlignment = GetEffectiveAlignment(_imageAlignment, isRtl);
                Rectangle imgRect = CalculateAlignmentRect(rect, _imageSize, imageAlignment, _imagePadding);

                if (isRtl)
                {
                    using (Image flippedImage = (Image)_image.Clone())
                    {
                        flippedImage.RotateFlip(RotateFlipType.RotateNoneFlipX);
                        g.DrawImage(flippedImage, imgRect);
                    }
                }
                else
                {
                    g.DrawImage(_image, imgRect);
                }
            }

            if (!string.IsNullOrEmpty(this.Text))
            {
                ContentAlignment textAlignment = GetEffectiveAlignment(_textAlignment, isRtl);
                Rectangle txtRect = new Rectangle(
                    rect.X + _textPadding.Left,
                    rect.Y + _textPadding.Top,
                    rect.Width - _textPadding.Horizontal,
                    rect.Height - _textPadding.Vertical
                );

                DrawCustomText(g, this.Text, this.Font, this.ForeColor, txtRect, textAlignment, _lineSpacing);
            }
        }

        private ContentAlignment GetEffectiveAlignment(ContentAlignment alignment, bool isRtl)
        {
            if (!isRtl) return alignment;

            switch (alignment)
            {
                case ContentAlignment.TopLeft: return ContentAlignment.TopRight;
                case ContentAlignment.MiddleLeft: return ContentAlignment.MiddleRight;
                case ContentAlignment.BottomLeft: return ContentAlignment.BottomRight;
                case ContentAlignment.TopRight: return ContentAlignment.TopLeft;
                case ContentAlignment.MiddleRight: return ContentAlignment.MiddleLeft;
                case ContentAlignment.BottomRight: return ContentAlignment.BottomLeft;
                default: return alignment;
            }
        }

        private void DrawCustomText(Graphics g, string text, Font font, Color color, Rectangle rect, ContentAlignment alignment, float lineSpacing)
        {
            string[] words = text.Split(' ');
            List<string> lines = new List<string>();
            string currentLine = "";

            foreach (var word in words)
            {
                string testLine = string.IsNullOrEmpty(currentLine) ? word : currentLine + " " + word;
                Size size = TextRenderer.MeasureText(testLine, font);
                if (size.Width > rect.Width && !string.IsNullOrEmpty(currentLine))
                {
                    lines.Add(currentLine);
                    currentLine = word;
                }
                else
                {
                    currentLine = testLine;
                }
            }
            lines.Add(currentLine);

            float fontHeight = font.GetHeight(g);
            float totalHeight = (lines.Count * fontHeight) + ((lines.Count - 1) * fontHeight * (lineSpacing - 1));

            float startY = rect.Y;
            if (alignment == ContentAlignment.MiddleCenter || alignment == ContentAlignment.MiddleLeft || alignment == ContentAlignment.MiddleRight)
                startY += (rect.Height - totalHeight) / 2;
            else if (alignment == ContentAlignment.BottomCenter || alignment == ContentAlignment.BottomLeft || alignment == ContentAlignment.BottomRight)
                startY += (rect.Height - totalHeight);

            using (SolidBrush brush = new SolidBrush(color))
            {
                for (int i = 0; i < lines.Count; i++)
                {
                    string line = lines[i];
                    if (startY + fontHeight > rect.Bottom)
                    {
                        if (i < lines.Count) line = "...";
                        break;
                    }

                    Size lineSize = TextRenderer.MeasureText(line, font);
                    float startX = rect.X;
                    if (alignment == ContentAlignment.TopCenter || alignment == ContentAlignment.MiddleCenter || alignment == ContentAlignment.BottomCenter)
                        startX += (rect.Width - lineSize.Width) / 2;
                    else if (alignment == ContentAlignment.TopRight || alignment == ContentAlignment.MiddleRight || alignment == ContentAlignment.BottomRight)
                        startX += (rect.Width - lineSize.Width);

                    g.DrawString(line, font, brush, startX, startY);
                    startY += fontHeight * lineSpacing;
                }
            }
        }

        private Rectangle CalculateAlignmentRect(Rectangle container, Size contentSize, ContentAlignment alignment, Padding padding)
        {
            int x = container.X + padding.Left;
            int y = container.Y + padding.Top;
            int availableWidth = container.Width - padding.Horizontal;
            int availableHeight = container.Height - padding.Vertical;

            switch (alignment)
            {
                case ContentAlignment.TopCenter:
                case ContentAlignment.MiddleCenter:
                case ContentAlignment.BottomCenter:
                    x += (availableWidth - contentSize.Width) / 2;
                    break;
                case ContentAlignment.TopRight:
                case ContentAlignment.MiddleRight:
                case ContentAlignment.BottomRight:
                    x += (availableWidth - contentSize.Width);
                    break;
            }

            switch (alignment)
            {
                case ContentAlignment.MiddleLeft:
                case ContentAlignment.MiddleCenter:
                case ContentAlignment.MiddleRight:
                    y += (availableHeight - contentSize.Height) / 2;
                    break;
                case ContentAlignment.BottomLeft:
                case ContentAlignment.BottomCenter:
                case ContentAlignment.BottomRight:
                    y += (availableHeight - contentSize.Height);
                    break;
            }

            return new Rectangle(x, y, contentSize.Width, contentSize.Height);
        }

        private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;
            if (d <= 0) { path.AddRectangle(rect); return path; }
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;
            Rectangle arc = new Rectangle(rect.X, rect.Y, d, d);
            path.AddArc(arc, 180, 90);
            arc.X = rect.Right - d;
            path.AddArc(arc, 270, 90);
            arc.Y = rect.Bottom - d;
            path.AddArc(arc, 0, 90);
            arc.X = rect.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnRightToLeftChanged(EventArgs e)
        {
            base.OnRightToLeftChanged(e);
            Invalidate(); // إعادة رسم الكنترول عند تغيير اتجاه اللغة
        }

        protected override void OnMouseEnter(EventArgs e) { _isHovering = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _isHovering = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { _isPressed = true; Invalidate(); base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { _isPressed = false; Invalidate(); base.OnMouseUp(e); }
    }
}
