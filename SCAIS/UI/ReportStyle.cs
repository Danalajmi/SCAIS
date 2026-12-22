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
        private static readonly Font Caption = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
        private static readonly Font Value = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Pixel);
        private static readonly Color Rule = Color.FromArgb(218, 229, 243);
        internal static readonly Color Ink = Color.FromArgb(22, 39, 62);
        internal static readonly Color Blue = Color.FromArgb(37, 102, 202);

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
            grid.RowTemplate.Height = Math.Max(44, grid.RowTemplate.Height);
            var style = grid.DefaultCellStyle;
            style.Font = Body;
            style.BackColor = grid.RowsDefaultCellStyle.BackColor = grid.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
            style.ForeColor = Ink;
            style.SelectionBackColor = Color.FromArgb(225, 237, 251);
            style.SelectionForeColor = Ink;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                var cell = column.DefaultCellStyle;
                cell.Font = Body;
                cell.SelectionBackColor = style.SelectionBackColor;
                cell.SelectionForeColor = Ink;
                if (column.HeaderText.IndexOf("Code", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    column.Name == "colCode") cell.ForeColor = Blue;
            }
            // Auto-sized rows already account for multiline content and cannot be resized manually.
            if (grid.AutoSizeRowsMode == DataGridViewAutoSizeRowsMode.None)
                foreach (DataGridViewRow row in grid.Rows)
                    if (row.Height < 44) row.Height = 44;
        }
    }
}
