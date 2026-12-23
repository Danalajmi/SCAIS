using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>Displays the highlighted course independently of the plan's checkboxes.</summary>
    internal static class CourseDetailsCard
    {
        private static readonly Font Heading = new Font("Segoe UI", 12F, FontStyle.Bold);
        private static readonly Font Caption = new Font("Segoe UI", 9F, FontStyle.Bold);
        private static readonly Color Muted = Color.FromArgb(80, 99, 121);

        /// <summary>Uses bound rows so sorting and keyboard navigation follow the visible selection.</summary>
        internal static void Bind(Panel card, DataGridView grid, Color accent)
        {
            card.BackColor = Color.White;
            ReportStyle.Card(card);
            Color stripe = accent;
            card.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (var brush = new SolidBrush(stripe))
                    e.Graphics.FillRectangle(brush, 0, 0, 5, card.Height);
            };
            var body = new FlowLayoutPanel {
                AutoScroll = true, WrapContents = false, FlowDirection = FlowDirection.TopDown,
                BackColor = Color.White, AccessibleName = "Course details"
            };
            card.Controls.Add(body);
            var code = Line(body, Caption, accent, 0);
            var title = Line(body, Heading, ReportStyle.Ink, 3);
            var credits = Line(body, Caption, Muted, 4);
            var category = Line(body, Caption, Muted, 4);
            var description = Field(body, "Description");
            var prerequisites = Field(body, "Prerequisites");
            var corequisites = Field(body, "Corequisites");

            // Reserve scrollbar space so long descriptions wrap without horizontal scrolling.
            EventHandler resize = delegate {
                body.SetBounds(18, 14, Math.Max(1, card.Width - 28), Math.Max(1, card.Height - 26));
                foreach (Control line in body.Controls)
                    line.MaximumSize = new Size(Math.Max(1, body.Width - SystemInformation.VerticalScrollBarWidth - 4), 0);
            };
            card.SizeChanged += resize;
            resize(null, EventArgs.Empty);

            Action refresh = delegate {
                var row = grid.SelectedRows.Count == 0 ? null : grid.SelectedRows[0].DataBoundItem as DataRowView;
                body.SuspendLayout();
                body.AutoScrollPosition = Point.Empty;
                foreach (Control line in body.Controls) line.Visible = row != null || line == code || line == title;
                code.Text = row == null ? "Course details" : Convert.ToString(row["CourseCode"]);
                title.Text = row == null ? "Select a course to view its details." : Convert.ToString(row["CourseTitle"]);
                stripe = accent;
                if (row != null)
                {
                    string hours = Convert.ToString(row["Credits"]);
                    credits.Text = hours + (hours == "1" ? " credit hour" : " credit hours");
                    if (row.Row.Table.Columns.Contains("Category"))
                    {
                        category.Text = Convert.ToString(row["Category"]).Trim();
                        Color color;
                        category.ForeColor = ReportStyle.TryCategoryColor(category.Text, out color) ? color : Muted;
                        category.Visible = category.Text.Length > 0;
                        if (category.Text.Length > 0) stripe = category.ForeColor;
                    }
                    else category.Visible = false;
                    description.Text = Read(row, "CourseDescription", "No description available.");
                    prerequisites.Text = Read(row, "Prerequisites", "None");
                    corequisites.Text = Read(row, "Corequisites", "None");
                }
                body.ResumeLayout(true);
                card.Invalidate(new Rectangle(0, 0, 5, card.Height));
            };
            grid.SelectionChanged += delegate { refresh(); };
            grid.DataBindingComplete += delegate { refresh(); };
            refresh();
        }

        /// <summary>Creates a wrapping caption and value in the scrollable card.</summary>
        private static Label Field(Panel body, string caption)
        {
            Line(body, Caption, ReportStyle.Ink, 12).Text = caption;
            return Line(body, ReportStyle.Body, Muted, 3);
        }

        private static Label Line(Panel body, Font font, Color color, int gap)
        {
            var label = new Label { AutoSize = true, Font = font, ForeColor = color,
                UseMnemonic = false, Margin = new Padding(0, gap, 0, 0) };
            body.Controls.Add(label);
            return label;
        }

        private static string Read(DataRowView row, string column, string fallback)
        {
            string text = Convert.ToString(row[column]).Trim();
            return text.Length == 0 ? fallback : text;
        }
    }
}
