using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SCAIS
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            Round(btnNavDashboard, 6);
            Round(btnNavPlan, 6);
            Round(btnNavReport, 6);
            Round(lblSemester, 6);
            Round(btnSignOut, 7);
            Round(pnlCard1, 10);
            Round(pnlAdvising, 9);
            Round(btnGenerateAdvising, 7);
            Round(pnlProgression, 9);
            Round(btnGenerateProgression, 7);
            Round(pnlRecent, 10);
            Round(btnViewAdvising, 7);
            Round(btnViewProgression, 7);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private static GraphicsPath Outline(int width, int height, int radius)
        {
            int d = Math.Min(2 * radius, Math.Min(width, height));
            var path = new GraphicsPath();
            path.AddArc(0, 0, d, d, 180, 90);
            path.AddArc(width - d, 0, d, d, 270, 90);
            path.AddArc(width - d, height - d, d, d, 0, 90);
            path.AddArc(0, height - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void Round(Control control, int radius)
        {
            EventHandler resize = delegate
            {
                if (control.Width < 2 || control.Height < 2) return;
                using (var path = Outline(control.Width, control.Height, radius))
                    control.Region = new Region(path);
            };
            control.SizeChanged += resize;
            resize(control, EventArgs.Empty);
            if (!(control is Panel) && control != btnSignOut) return;

            control.Paint += delegate(object sender, PaintEventArgs e)
            {
                if (control.Width < 2 || control.Height < 2) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = Outline(control.Width - 1, control.Height - 1, radius))
                using (var pen = new Pen(Color.FromArgb(220, 228, 235)))
                    e.Graphics.DrawPath(pen, path);

                if (control == pnlAdvising || control == pnlProgression)
                {
                    Color accent = control == pnlAdvising
                        ? Color.FromArgb(37, 102, 202) : Color.FromArgb(23, 124, 98);
                    using (var brush = new SolidBrush(accent))
                        e.Graphics.FillRectangle(brush, 0, 0, 5, control.Height);
                }
            };
        }

        private void lblCard1Value_Click(object sender, EventArgs e)
        {
        }



        private void btnGenerateAdvising_Click_1(object sender, EventArgs e)
        {
            AdvisingReportForm advising = new AdvisingReportForm();
            advising.Show();
            this.Hide();
        }

        private void btnGenerateProgression_Click(object sender, EventArgs e)
        {
            ProgressReportForm progress = new ProgressReportForm(2417);
            progress.Show();
            this.Hide();
        }
    }
}
