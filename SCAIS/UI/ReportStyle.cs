using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SCAIS
{
    /// <summary>Shared sidebar, report table and summary card styling for the desktop forms.</summary>
    internal static class ReportStyle
    {
        internal static readonly Font Body = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);
        private static readonly Font SignOutFont = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        private static readonly Font Caption = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
        private static readonly Font Value = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Pixel);
        private static readonly Color Rule = Color.FromArgb(218, 229, 243);
        internal static readonly Color Ink = Color.FromArgb(22, 39, 62);
        internal static readonly Color Blue = Color.FromArgb(37, 102, 202);

        internal static void SignOut(Button button)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.UseVisualStyleBackColor = false;
            button.BackColor = Color.White;
            button.ForeColor = Color.FromArgb(22, 39, 61);
            button.Font = SignOutFont;
            button.FlatAppearance.BorderColor = Color.FromArgb(217, 226, 235);
            button.FlatAppearance.BorderSize = 1;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.Cursor = Cursors.Hand;
            button.SetBounds(button.Right - 95, button.Top, 95, 42);
        }

        /// <summary>Rounds every main and secondary button, including after a DPI resize.</summary>
        internal static void Sidebar(Panel sidebar)
        {
            foreach (Control item in sidebar.Controls)
            {
                var button = item as Button;
                if (button != null) AdminManagementUi.RoundButton(button, false);
            }
        }

        /// <summary>Matches the caption and value on the Reports overview card.</summary>
        // Draw panel outlines inside the region so the border is not clipped.
        internal static void DashboardCard(Panel panel)
        {
            EventHandler apply = delegate
            {
                if (panel.Width <= 16 || panel.Height <= 16) return;
                using (GraphicsPath outline = AdminManagementUi.RoundedPath(0, 0, panel.Width, panel.Height, 8))
                    panel.Region = new Region(outline);
            };
            panel.SizeChanged += apply;
            apply(panel, EventArgs.Empty);

            panel.Paint += delegate(object sender, PaintEventArgs e)
            {
                if (panel.Width <= 16 || panel.Height <= 16) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath outline = AdminManagementUi.RoundedPath(1, 1, panel.Width - 3, panel.Height - 3, 7))
                using (Pen border = new Pen(AdminManagementUi.Border))
                    e.Graphics.DrawPath(border, outline);
            };
        }

        private static readonly Font DashboardTitle = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
        private static readonly Font DashboardValue = new Font("Segoe UI", 28F, FontStyle.Bold, GraphicsUnit.Pixel);
        private static readonly Font DashboardHint = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel);

        // Two-line cards use the same typography and border as the taller cards with hints.
        internal static void DashboardMetric(Panel card, Label title, Label value, Label hint = null)
        {
            card.BackColor = Color.White;
            card.BorderStyle = BorderStyle.None;
            DashboardCard(card);
            title.Font = DashboardTitle;
            title.ForeColor = Color.FromArgb(88, 103, 122);
            title.Location = new Point(16, hint == null ? 9 : 14);
            value.Font = DashboardValue;
            value.ForeColor = Color.FromArgb(9, 102, 94);
            value.Location = new Point(16, title.Bottom + 2);
            if (hint == null) return;
            hint.Font = DashboardHint;
            hint.ForeColor = title.ForeColor;
            hint.Location = new Point(16, 76);
        }

        internal static void Metric(Label caption, Label value)
        {
            caption.Font = Caption;
            caption.ForeColor = Color.FromArgb(98, 116, 133);
            value.Font = Value;
            value.ForeColor = Color.FromArgb(23, 39, 55);
        }

        /// <summary>Clips the card and paints its outline inside the rounded edge.</summary>
        internal static void Card(Panel card)
        {
            card.BorderStyle = BorderStyle.None;
            EventHandler resize = delegate {
                if (card.Width < 20 || card.Height < 20) return;
                using (var path = AdminManagementUi.RoundedPath(0, 0, card.Width, card.Height, 10))
                    card.Region = new Region(path);
            };
            card.SizeChanged += resize;
            resize(card, EventArgs.Empty);
            card.Paint += delegate(object sender, PaintEventArgs e) {
                if (card.Width < 20 || card.Height < 20) return;
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = AdminManagementUi.RoundedPath(0, 0, card.Width - 1, card.Height - 1, 10))
                using (var pen = new Pen(Color.FromArgb(220, 228, 235)))
                    e.Graphics.DrawPath(pen, path);
            };
        }

        /// <summary>Uses the same horizontal divider for manually composed report rows.</summary>
        internal static void Row(Panel row)
        {
            row.BackColor = Color.White;
            var divider = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Rule };
            row.Controls.Add(divider);
            // Full-height labels overlap the last pixel of the row.
            divider.BringToFront();
        }

        internal static void TableHeader(Panel header)
        {
            header.BackColor = Color.FromArgb(234, 241, 246);
            foreach (Control control in header.Controls)
            {
                var label = control as Label;
                if (label == null) continue;
                label.Font = Body;
                label.ForeColor = Color.FromArgb(80, 99, 121);
            }
        }

        internal static bool TryCategoryColor(string category, out Color color)
        {
            switch ((category ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "core": color = Color.FromArgb(36, 77, 129); return true;
                case "specialized":
                case "specialised": color = Color.FromArgb(110, 63, 151); return true;
                case "elective": color = Color.FromArgb(154, 90, 0); return true;
                default: color = Ink; return false;
            }
        }

        internal static void CategorySelector(ComboBox box)
        {
            box.DrawMode = DrawMode.OwnerDrawFixed;
            box.DrawItem += delegate(object sender, DrawItemEventArgs e)
            {
                e.DrawBackground();
                if (e.Index < 0 || e.Index >= box.Items.Count) return;
                string text = Convert.ToString(box.Items[e.Index]);
                Color color;
                bool selected = (e.State & DrawItemState.Selected) != 0;
                if (!box.Enabled)
                    color = SystemColors.GrayText;
                else if (selected)
                    color = SystemColors.HighlightText;
                else if (!TryCategoryColor(text, out color))
                    color = box.ForeColor;
                TextRenderer.DrawText(e.Graphics, text, e.Font ?? box.Font, e.Bounds, color,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                e.DrawFocusRectangle();
            };
        }

        private static void FormatCategory(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            var column = ((DataGridView)sender).Columns[e.ColumnIndex];
            if (!string.Equals(column.DataPropertyName, "Category", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(column.DataPropertyName, "CourseCategory", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(column.HeaderText, "Category", StringComparison.OrdinalIgnoreCase))
                return;
            Color color;
            if (TryCategoryColor(Convert.ToString(e.Value), out color))
                e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = color;
        }

        /// <summary>Preserves binding, checkbox behaviour, column widths and custom status renderers.</summary>
        internal static void Table(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = false;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.BackgroundColor = Color.White;
            grid.GridColor = Rule;
            var header = grid.ColumnHeadersDefaultCellStyle;
            header.BackColor = header.SelectionBackColor = Color.FromArgb(234, 241, 246);
            header.ForeColor = header.SelectionForeColor = Color.FromArgb(80, 99, 121);
            header.Font = Body;
            grid.ColumnHeadersHeight = Math.Max(36, grid.ColumnHeadersHeight);
            grid.RowTemplate.Height = Math.Max(55, grid.RowTemplate.Height);
            grid.RowTemplate.MinimumHeight = Math.Max(55, grid.RowTemplate.MinimumHeight);
            grid.CellFormatting -= FormatCategory;
            grid.CellFormatting += FormatCategory;
            var style = grid.DefaultCellStyle;
            style.Font = Body;
            style.BackColor = grid.RowsDefaultCellStyle.BackColor = grid.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            style.ForeColor = Ink;
            style.SelectionBackColor = Color.FromArgb(225, 237, 251);
            style.SelectionForeColor = Ink;
            grid.RowsDefaultCellStyle.SelectionBackColor = style.SelectionBackColor;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = style.SelectionBackColor;
            grid.RowsDefaultCellStyle.SelectionForeColor = Ink;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Ink;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.HeaderText = column.HeaderText.ToUpperInvariant();
                var cell = column.DefaultCellStyle;
                cell.Font = Body;
                cell.SelectionBackColor = style.SelectionBackColor;
                cell.SelectionForeColor = Ink;
                if (column.HeaderText.IndexOf("Code", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    column.Name == "colCode") cell.ForeColor = Blue;
            }
            foreach (DataGridViewRow row in grid.Rows)
                if (row.MinimumHeight < 55) row.MinimumHeight = 55;
        }
    }
}
