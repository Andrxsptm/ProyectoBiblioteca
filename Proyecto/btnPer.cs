using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Proyecto
{
    public class btnPer : Button
    {
        private int borderSize = 0;
        private int borderRadius = 20;
        private Color borderColor = Color.PaleVioletRed;
        private Color hoverColor = Color.MediumPurple;
        private Color originalBackColor;

        public btnPer()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.MediumSlateBlue;
            ForeColor = Color.White;
            originalBackColor = BackColor;
            SetStyle(ControlStyles.SupportsTransparentBackColor, true);
            Resize += (s, e) => { if (borderRadius > Height) borderRadius = Height; };
        }

        [Category("Custom")]
        public int BorderSize { get => borderSize; set { borderSize = value; Invalidate(); } }

        [Category("Custom")]
        public int BorderRadius { get => borderRadius; set { borderRadius = value; Invalidate(); } }

        [Category("Custom")]
        public Color BorderColor { get => borderColor; set { borderColor = value; Invalidate(); } }

        [Category("Custom")]
        public Color HoverColor { get => hoverColor; set { hoverColor = value; } }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            base.OnPaint(pevent);
            pevent.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rectSurface = ClientRectangle;
            Rectangle rectBorder = Rectangle.Inflate(rectSurface, -borderSize, -borderSize);

            int smoothSize = 2;
            Color parentBackColor = Parent?.BackColor ?? this.BackColor;

            if (borderRadius > 2)
            {
                using (GraphicsPath pathSurface = GetFigurePath(rectSurface, borderRadius))
                using (GraphicsPath pathBorder = GetFigurePath(rectBorder, Math.Max(0, borderRadius - borderSize)))
                using (Pen penSurface = new Pen(parentBackColor, smoothSize))
                using (Pen penBorder = new Pen(borderColor, Math.Max(0, borderSize)))
                {
                    // Set region for rounded corners
                    this.Region = new Region(pathSurface);
                    // Draw surface for smoothing
                    pevent.Graphics.DrawPath(penSurface, pathSurface);
                    // Draw border
                    if (borderSize >= 1)
                        pevent.Graphics.DrawPath(penBorder, pathBorder);
                }
            }
            else
            {
                this.Region = new Region(rectSurface);
                if (borderSize >= 1)
                {
                    using (Pen penBorder = new Pen(borderColor, borderSize))
                    {
                        pevent.Graphics.DrawRectangle(penBorder, 0, 0, Width - 1, Height - 1);
                    }
                }
            }
        }

        private GraphicsPath GetFigurePath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float r = radius;
            path.StartFigure();
            path.AddArc(rect.X, rect.Y, r, r, 180, 90);
            path.AddArc(rect.Right - r, rect.Y, r, r, 270, 90);
            path.AddArc(rect.Right - r, rect.Bottom - r, r, r, 0, 90);
            path.AddArc(rect.X, rect.Bottom - r, r, r, 90, 90);
            path.CloseFigure();
            return path;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            originalBackColor = BackColor;
            BackColor = hoverColor;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            BackColor = originalBackColor;
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (borderRadius > Height) borderRadius = Height;
        }
    }
}
