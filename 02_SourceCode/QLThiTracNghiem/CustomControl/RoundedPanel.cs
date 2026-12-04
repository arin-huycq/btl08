using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QLThiTracNghiem.CustomControl
{
    public class RoundedPanel : Panel
    {
        private int borderRadius = 20;

        [Category("Appearance")]
        [DefaultValue(20)]
        public int BorderRadius
        {
            get => borderRadius;
            set {
                borderRadius = value;
                UpdateRegion();
                Invalidate();
            }
        }

        protected override void OnResize(EventArgs eventargs) {
            base.OnResize(eventargs);
            UpdateRegion();
        }

        private void UpdateRegion() {
            if (Width <= 0 || Height <= 0)
                return;

            int radius = Math.Min(
                BorderRadius,
                Math.Min(Width, Height)
            );

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddArc(0, 0, radius, radius, 180, 90);

                path.AddArc(
                    Width - radius,
                    0,
                    radius,
                    radius,
                    270,
                    90
                );

                path.AddArc(
                    Width - radius,
                    Height - radius,
                    radius,
                    radius,
                    0,
                    90
                );

                path.AddArc(
                    0,
                    Height - radius,
                    radius,
                    radius,
                    90,
                    90
                );

                path.CloseFigure();

                this.Region = new Region(path);
            }
        }
    }
}
