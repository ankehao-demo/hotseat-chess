using System.Drawing;
using System.Windows.Forms;

namespace Chess
{
    public static class ControlExtension
    {
        public static void Draggable(Control control, bool enable)
        {
            if (enable)
            {
                bool isDragging = false;
                Point dragStart = Point.Empty;

                control.MouseDown += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        isDragging = true;
                        dragStart = e.Location;
                    }
                };

                control.MouseMove += (s, e) =>
                {
                    if (isDragging)
                    {
                        control.Left += e.X - dragStart.X;
                        control.Top += e.Y - dragStart.Y;
                    }
                };

                control.MouseUp += (s, e) =>
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        isDragging = false;
                    }
                };
            }
        }
    }
}
