using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace CustomControls.RJControls
{
    [DefaultEvent("_TextChanged")]
    public partial class RJTextBox : UserControl
    {
        #region -> Fields
        //Fields
        private Color borderColor = Color.MediumSlateBlue;
        private Color borderFocusColor = Color.HotPink;
        private Color borderHoverColor = Color.CornflowerBlue;
        private int borderSize = 2;
        private bool underlinedStyle = false;
        private bool isFocused = false;
        private bool isHovered = false;

        private int borderRadius = 0;
        private Color placeholderColor = Color.DarkGray;
        private string placeholderText = "";
        private bool isPlaceholder = false;
        private bool isPasswordChar = false;
        
        // Icons
        private Image leadingIcon = null;
        private Image trailingIcon = null;
        private Color iconColor = Color.MediumSlateBlue;
        
        // Glow
        private bool showGlow = false;
        private Color glowColor = Color.FromArgb(100, Color.HotPink);

        //Events
        public event EventHandler _TextChanged;
        public event EventHandler TrailingIconClick;

        #endregion

        //-> Constructor
        public RJTextBox()
        {
            //Created by designer
            InitializeComponent();
        }

        #region -> Properties
        [Category("RJ Code Advance")]
        public Color BorderColor
        {
            get { return borderColor; }
            set
            {
                borderColor = value;
                this.Invalidate();
            }
        }

        [Category("RJ Code Advance")]
        public Color BorderFocusColor
        {
            get { return borderFocusColor; }
            set { borderFocusColor = value; }
        }

        [Category("RJ Code Advance")]
        public Color BorderHoverColor
        {
            get { return borderHoverColor; }
            set { borderHoverColor = value; }
        }

        [Category("RJ Code Advance")]
        public int BorderSize
        {
            get { return borderSize; }
            set
            {
                if (value >= 1)
                {
                    borderSize = value;
                    this.Invalidate();
                }
            }
        }

        [Category("RJ Code Advance")]
        public bool UnderlinedStyle
        {
            get { return underlinedStyle; }
            set
            {
                underlinedStyle = value;
                this.Invalidate();
            }
        }

        [Category("RJ Code Advance")]
        public bool PasswordChar
        {
            get { return isPasswordChar; }
            set
            {
                isPasswordChar = value;
                if (!isPlaceholder)
                    textBox1.UseSystemPasswordChar = value;
            }
        }

        [Category("RJ Code Advance")]
        public bool Multiline
        {
            get { return textBox1.Multiline; }
            set { textBox1.Multiline = value; }
        }

        [Category("RJ Code Advance")]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set
            {
                base.BackColor = value;
                textBox1.BackColor = value;
            }
        }

        [Category("RJ Code Advance")]
        public override Color ForeColor
        {
            get { return base.ForeColor; }
            set
            {
                base.ForeColor = value;
                textBox1.ForeColor = value;
            }
        }

        [Category("RJ Code Advance")]
        public override Font Font
        {
            get { return base.Font; }
            set
            {
                base.Font = value;
                textBox1.Font = value;
                if (this.DesignMode)
                    UpdateControlHeight();
            }
        }

        [Category("RJ Code Advance")]
        [Localizable(true)]
        public string Texts
        {
            get
            {
                if (isPlaceholder) return "";
                else return textBox1.Text;
            }
            set
            {
                isPlaceholder = false; 
                textBox1.Text = value;
                textBox1.ForeColor = this.ForeColor;
                if (isPasswordChar) 
                    textBox1.UseSystemPasswordChar = true; 
                SetPlaceholder();
            }
        }

        [Category("RJ Code Advance")]
        public int BorderRadius
        {
            get { return borderRadius; }
            set
            {
                if (value >= 0)
                {
                    borderRadius = value;
                    this.Invalidate();//Redraw control
                }
            }
        }

        [Category("RJ Code Advance")]
        public Color PlaceholderColor
        {
            get { return placeholderColor; }
            set
            {
                placeholderColor = value;
                if (isPlaceholder)
                    textBox1.ForeColor = value;
            }
        }

        [Category("RJ Code Advance")]
        [Localizable(true)]
        public string PlaceholderText
        {
            get { return placeholderText; }
            set
            {
                placeholderText = value;
                textBox1.Text = "";
                SetPlaceholder();
            }
        }

        [Category("RJ Code Advance")]
        public Image LeadingIcon
        {
            get { return leadingIcon; }
            set
            {
                leadingIcon = value;
                UpdatePadding();
                this.Invalidate();
            }
        }

        [Category("RJ Code Advance")]
        public Image TrailingIcon
        {
            get { return trailingIcon; }
            set
            {
                trailingIcon = value;
                UpdatePadding();
                this.Invalidate();
            }
        }

        [Category("RJ Code Advance")]
        public Color IconColor
        {
            get { return iconColor; }
            set
            {
                iconColor = value;
                this.Invalidate();
            }
        }

        [Category("RJ Code Advance")]
        public bool ShowGlow
        {
            get { return showGlow; }
            set { showGlow = value; this.Invalidate(); }
        }

        [Category("RJ Code Advance")]
        public Color GlowColor
        {
            get { return glowColor; }
            set { glowColor = value; this.Invalidate(); }
        }

        [Category("RJ Code Advance")]
        public HorizontalAlignment TextAlign
        {
            get { return textBox1.TextAlign; }
            set { textBox1.TextAlign = value; }
        }

        [Category("RJ Code Advance")]
        public bool ReadOnly
        {
            get { return textBox1.ReadOnly; }
            set { textBox1.ReadOnly = value; }
        }

        #endregion

        #region -> Overridden methods
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            UpdatePadding();
            if (this.DesignMode)
                UpdateControlHeight();
        }
        protected override void OnRightToLeftChanged(EventArgs e)
        {
            base.OnRightToLeftChanged(e);
            UpdatePadding();
            this.Invalidate();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            UpdateControlHeight();
            SetPlaceholder();
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics graph = e.Graphics;
            graph.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rectBorderSmooth = this.ClientRectangle;
            Rectangle rectBorder = Rectangle.Inflate(rectBorderSmooth, -borderSize, -borderSize);
            int smoothSize = borderSize > 0 ? borderSize : 1;
            Color currentBorderColor = borderColor;
            if (isFocused) currentBorderColor = borderFocusColor;
            else if (isHovered) currentBorderColor = borderHoverColor;

            // Draw Glow
            if (showGlow && isFocused && borderRadius > 1)
            {
                for (int i = 1; i <= 3; i++)
                {
                    using (GraphicsPath glowPath = GetFigurePath(Rectangle.Inflate(rectBorderSmooth, -i, -i), borderRadius))
                    using (Pen glowPen = new Pen(Color.FromArgb(glowColor.A / (i * 2), glowColor), borderSize + i))
                    {
                        graph.DrawPath(glowPen, glowPath);
                    }
                }
            }

            if (borderRadius > 1)//Rounded TextBox
            {
                using (GraphicsPath pathBorderSmooth = GetFigurePath(rectBorderSmooth, borderRadius))
                using (GraphicsPath pathBorder = GetFigurePath(rectBorder, borderRadius - borderSize))
                using (Pen penBorderSmooth = new Pen(this.Parent.BackColor, smoothSize))
                using (Pen penBorder = new Pen(currentBorderColor, borderSize))
                {
                    this.Region = new Region(pathBorderSmooth);
                    if (borderRadius > 15) SetTextBoxRoundedRegion();
                    
                    penBorder.Alignment = PenAlignment.Center;

                    if (underlinedStyle)
                    {
                        graph.DrawPath(penBorderSmooth, pathBorderSmooth);
                        graph.SmoothingMode = SmoothingMode.None;
                        graph.DrawLine(penBorder, 0, this.Height - 1, this.Width, this.Height - 1);
                    }
                    else
                    {
                        graph.DrawPath(penBorderSmooth, pathBorderSmooth);
                        graph.DrawPath(penBorder, pathBorder);
                    }
                }
            }
            else //Square/Normal TextBox
            {
                using (Pen penBorder = new Pen(currentBorderColor, borderSize))
                {
                    this.Region = new Region(this.ClientRectangle);
                    penBorder.Alignment = PenAlignment.Inset;

                    if (underlinedStyle)
                        graph.DrawLine(penBorder, 0, this.Height - 1, this.Width, this.Height - 1);
                    else
                        graph.DrawRectangle(penBorder, 0, 0, this.Width - 0.5F, this.Height - 0.5F);
                }
            }

            // Draw Icons
            int iconSize = this.Height - 14;
            int iconTop = (this.Height - iconSize) / 2;

            if (this.RightToLeft == RightToLeft.Yes)
            {
                if (leadingIcon != null)
                {
                    Rectangle rectIcon = new Rectangle(this.Width - iconSize - 10, iconTop, iconSize, iconSize);
                    graph.DrawImage(leadingIcon, rectIcon);
                }
                if (trailingIcon != null)
                {
                    Rectangle rectIcon = new Rectangle(10, iconTop, iconSize, iconSize);
                    graph.DrawImage(trailingIcon, rectIcon);
                }
            }
            else
            {
                if (leadingIcon != null)
                {
                    Rectangle rectIcon = new Rectangle(10, iconTop, iconSize, iconSize);
                    graph.DrawImage(leadingIcon, rectIcon);
                }
                if (trailingIcon != null)
                {
                    Rectangle rectIcon = new Rectangle(this.Width - iconSize - 10, iconTop, iconSize, iconSize);
                    graph.DrawImage(trailingIcon, rectIcon);
                }
            }
        }
        #endregion

        #region -> Private methods
        private void SetPlaceholder()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) && placeholderText != "")
            {
                isPlaceholder = true;
                textBox1.Text = placeholderText;
                textBox1.ForeColor = placeholderColor;
                if (isPasswordChar)
                    textBox1.UseSystemPasswordChar = false;
            }
        }
        private void RemovePlaceholder()
        {
            if (isPlaceholder && placeholderText != "")
            {
                isPlaceholder = false;
                textBox1.Text = "";
                textBox1.ForeColor = this.ForeColor;
                if (isPasswordChar)
                    textBox1.UseSystemPasswordChar = true;
            }
        }        
        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float curveSize = radius * 2F;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, curveSize, curveSize, 180, 90);
            path.AddArc(rect.Right - curveSize, rect.Y, curveSize, curveSize, 270, 90);
            path.AddArc(rect.Right - curveSize, rect.Bottom - curveSize, curveSize, curveSize, 0, 90);
            path.AddArc(rect.X, rect.Bottom - curveSize, curveSize, curveSize, 90, 90);
            path.CloseFigure();
            return path;
        }
        private void SetTextBoxRoundedRegion()
        {
            GraphicsPath pathTxt;
            if (Multiline)
            {
                pathTxt = GetFigurePath(textBox1.ClientRectangle, borderRadius - borderSize);
                textBox1.Region = new Region(pathTxt);
            }
            else
            {
                pathTxt = GetFigurePath(textBox1.ClientRectangle, borderSize * 2);
                textBox1.Region = new Region(pathTxt);
            }
            pathTxt.Dispose();
        }
        private void UpdateControlHeight()
        {
            if (textBox1.Multiline == false)
            {
                int txtHeight = TextRenderer.MeasureText("Text", this.Font).Height + 1;
                textBox1.Multiline = true;
                textBox1.MinimumSize = new Size(0, txtHeight);
                textBox1.Multiline = false;

                this.Height = textBox1.Height + this.Padding.Top + this.Padding.Bottom;
            }
        }

        private void UpdatePadding()
        {
            int left = 10;
            int right = 10;

            if (this.RightToLeft == RightToLeft.Yes)
            {
                if (leadingIcon != null) right = this.Height;
                if (trailingIcon != null) left = this.Height;
            }
            else
            {
                if (leadingIcon != null) left = this.Height;
                if (trailingIcon != null) right = this.Height;
            }

            this.Padding = new Padding(left, 7, right, 7);
        }
        #endregion

        #region -> TextBox events
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (_TextChanged != null)
                _TextChanged.Invoke(sender, e);
        }
        private void textBox1_Click(object sender, EventArgs e)
        {
            this.OnClick(e);
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (trailingIcon != null)
            {
                int iconSize = this.Height - 14;
                Rectangle rectIcon;
                if (this.RightToLeft == RightToLeft.Yes)
                    rectIcon = new Rectangle(10, (this.Height - iconSize) / 2, iconSize, iconSize);
                else
                    rectIcon = new Rectangle(this.Width - iconSize - 10, (this.Height - iconSize) / 2, iconSize, iconSize);

                if (rectIcon.Contains(e.Location))
                {
                    TrailingIconClick?.Invoke(this, EventArgs.Empty);
                }
            }
        }
        private void textBox1_MouseEnter(object sender, EventArgs e)
        {
            isHovered = true;
            this.Invalidate();
            this.OnMouseEnter(e);
        }
        private void textBox1_MouseLeave(object sender, EventArgs e)
        {
            isHovered = false;
            this.Invalidate();
            this.OnMouseLeave(e);
        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.OnKeyPress(e);
        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            isFocused = true;
            this.Invalidate();
            RemovePlaceholder();
        }
        private void textBox1_Leave(object sender, EventArgs e)
        {
            isFocused = false;
            this.Invalidate();
            SetPlaceholder();
        }
        ///::::+
        #endregion
    }
}
