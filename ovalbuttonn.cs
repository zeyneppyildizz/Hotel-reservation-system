using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Otel_Rezervasyon_Sistemii
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Windows.Forms;

    public class OvalButton : Button
    {
        private Color defaultColor;

        public OvalButton()
        {
            this.FlatStyle = FlatStyle.Flat;
            this.FlatAppearance.BorderSize = 0;
            this.DoubleBuffered = true;

            defaultColor = this.BackColor;
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            defaultColor = this.BackColor;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.BackColor = LightenColor(defaultColor, 0.2f); // %20 açık tonu
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.BackColor = defaultColor;
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            this.BackColor = LightenColor(defaultColor, 0.1f); // %10 açık tonu
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            this.BackColor = LightenColor(defaultColor, 0.2f); // hover rengine dön
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(0, 0, this.Width, this.Height);
            using (GraphicsPath path = GetRoundPath(rect, 30))
            {
                this.Region = new Region(path);
                using (SolidBrush brush = new SolidBrush(this.BackColor))
                {
                    g.FillPath(brush, path);
                }

                TextRenderer.DrawText(g, this.Text, this.Font, rect, this.ForeColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private GraphicsPath GetRoundPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius;
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private Color LightenColor(Color color, float factor)
        {
            int r = Clamp((int)(color.R + (255 - color.R) * factor));
            int g = Clamp((int)(color.G + (255 - color.G) * factor));
            int b = Clamp((int)(color.B + (255 - color.B) * factor));
            return Color.FromArgb(r, g, b);
        }

        private int Clamp(int value)
        {
            return Math.Max(0, Math.Min(255, value));
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            using (SolidBrush brush = new SolidBrush(this.Parent?.BackColor ?? SystemColors.Control))
            {
                pevent.Graphics.FillRectangle(brush, this.ClientRectangle);
            }
        }
    }

}

