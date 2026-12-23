using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SCAIS
{
    // A display item for a lookup control. Its ID is supplied by the caller.
    public sealed class AdminLookupItem
    {
        public int Id { get; private set; }
        public string Text { get; private set; }

        public AdminLookupItem(int id, string text)
        {
            Id = id;
            Text = text ?? String.Empty;
        }

        public override string ToString()
        {
            return Text;
        }
    }

    // Display data for one curriculum card; the service supplies the sequence and dependencies.
    public sealed class CurriculumDisplayItem
    {
        public string Term { get; private set; }
        public string Course { get; private set; }
        public string Dependency { get; private set; }
        public bool LinkFromPrevious { get; private set; }

        public CurriculumDisplayItem(string term, string course, string dependency, bool linkFromPrevious = false)
        {
            Term = term ?? String.Empty;
            Course = course ?? String.Empty;
            Dependency = dependency ?? String.Empty;
            LinkFromPrevious = linkFromPrevious;
        }
    }

    internal static class AdminManagementUi
    {
        internal static readonly Color Ink = Color.FromArgb(23, 37, 54);
        internal static readonly Color Muted = Color.FromArgb(88, 103, 122);
        internal static readonly Color Teal = Color.FromArgb(8, 106, 98);
        internal static readonly Color Border = Color.FromArgb(215, 222, 227);

        private static readonly Font TableBody = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Pixel);
        private static readonly Font TableLeading = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Pixel);
        private static readonly Color TableSelection = Color.FromArgb(237, 241, 243);
        internal static readonly Color NotOffered = Color.FromArgb(164, 45, 45);

        // Only administrator-owned tables use this style. Keep the native vertical scrollbar.
        internal static void StyleAdminTable(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AllowUserToResizeColumns = false;
            grid.AllowUserToOrderColumns = false;
            grid.ScrollBars = ScrollBars.Vertical;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.RowTemplate.Height = 55;
            // Keep shared category formatting, then restore the administrator's table typography.
            ReportStyle.Table(grid);
            grid.DefaultCellStyle.Font = TableBody;
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.DefaultCellStyle.SelectionBackColor = TableSelection;
            grid.RowsDefaultCellStyle.SelectionBackColor = TableSelection;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = TableSelection;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(244, 247, 249);
            DataGridViewColumn leading = null;
            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                column.DefaultCellStyle.Font = TableBody;
                column.DefaultCellStyle.SelectionBackColor = TableSelection;
                if (column.Visible && column is DataGridViewTextBoxColumn &&
                    (leading == null || column.DisplayIndex < leading.DisplayIndex))
                    leading = column;
            }
            if (leading != null) leading.DefaultCellStyle.Font = TableLeading;
            if (grid.AutoSizeRowsMode == DataGridViewAutoSizeRowsMode.None)
                foreach (DataGridViewRow row in grid.Rows)
                    if (row.Height < grid.RowTemplate.Height) row.Height = grid.RowTemplate.Height;
        }

        internal static Color AvailabilityColor(string text)
        {
            if (String.Equals(text, "Offered", StringComparison.OrdinalIgnoreCase)) return Teal;
            if (String.Equals(text, "Not offered", StringComparison.OrdinalIgnoreCase)) return NotOffered;
            return Ink;
        }

        // This runs during binding and repaint, including when a row is selected.
        internal static void FormatAvailability(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView grid = (DataGridView)sender;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            string property = grid.Columns[e.ColumnIndex].DataPropertyName;
            if (property != "Offering" && property != "Availability") return;
            Color color = AvailabilityColor(Convert.ToString(e.Value).Trim());
            e.CellStyle.ForeColor = e.CellStyle.SelectionForeColor = color;
        }

        internal static void CenterActionButton(Button button)
        {
            button.AutoSize = false;
            button.Padding = Padding.Empty;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.TextImageRelation = TextImageRelation.Overlay;
        }

        // Draw a border inside the rounded region instead of clipping the standard rectangular border.
        internal static void RoundButton(Button button, bool outline)
        {
            button.FlatAppearance.BorderSize = 0;
            EventHandler resize = delegate
            {
                if (button.Width < 16 || button.Height < 16)
                    return;

                using (GraphicsPath path = RoundedPath(0, 0, button.Width, button.Height, 7))
                    button.Region = new Region(path);
            };
            button.SizeChanged += resize;
            resize(button, EventArgs.Empty);

            if (outline)
            {
                button.Paint += delegate(object sender, PaintEventArgs e)
                {
                    if (button.Width < 16 || button.Height < 16)
                        return;
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    using (GraphicsPath path = RoundedPath(1, 1, button.Width - 3, button.Height - 3, 6))
                    using (Pen pen = new Pen(Border))
                        e.Graphics.DrawPath(pen, path);
                };
            }
        }

        internal static GraphicsPath RoundedPath(int x, int y, int width, int height, int radius)
        {
            int diameter = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(x, y, diameter, diameter, 180, 90);
            path.AddArc(x + width - diameter, y, diameter, diameter, 270, 90);
            path.AddArc(x + width - diameter, y + height - diameter, diameter, diameter, 0, 90);
            path.AddArc(x, y + height - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        internal static void FillLookup(ComboBox box, IEnumerable<AdminLookupItem> items)
        {
            box.BeginUpdate();
            try
            {
                box.Items.Clear();
                if (items != null)
                    foreach (AdminLookupItem item in items)
                        box.Items.Add(item);
                box.SelectedIndex = -1;
            }
            finally { box.EndUpdate(); }
        }

        internal static void FillChecklist(CheckedListBox box, IEnumerable<AdminLookupItem> items)
        {
            box.BeginUpdate();
            try
            {
                box.Items.Clear();
                if (items != null)
                    foreach (AdminLookupItem item in items)
                        box.Items.Add(item, false);
            }
            finally { box.EndUpdate(); }
        }

        internal static int? SelectedId(ComboBox box)
        {
            AdminLookupItem item = box.SelectedItem as AdminLookupItem;
            return item == null ? (int?)null : item.Id;
        }

        internal static void SelectId(ComboBox box, int? id)
        {
            box.SelectedIndex = -1;
            if (!id.HasValue) return;
            for (int i = 0; i < box.Items.Count; i++)
            {
                AdminLookupItem item = box.Items[i] as AdminLookupItem;
                if (item != null && item.Id == id.Value)
                {
                    box.SelectedIndex = i;
                    return;
                }
            }
        }

        internal static List<int> CheckedIds(CheckedListBox box)
        {
            List<int> ids = new List<int>();
            foreach (object value in box.CheckedItems)
            {
                AdminLookupItem item = value as AdminLookupItem;
                if (item != null) ids.Add(item.Id);
            }
            return ids;
        }

        internal static void SetCheckedIds(CheckedListBox box, IEnumerable<int> ids)
        {
            HashSet<int> selected = new HashSet<int>(ids ?? new int[0]);
            for (int i = 0; i < box.Items.Count; i++)
            {
                AdminLookupItem item = box.Items[i] as AdminLookupItem;
                box.SetItemChecked(i, item != null && selected.Contains(item.Id));
            }
        }

        internal static DataRowView SelectedRow(DataGridView grid)
        {
            if (grid.SelectedRows.Count == 0) return null;
            return grid.SelectedRows[0].DataBoundItem as DataRowView;
        }

        internal static string CellText(DataRowView row, string column)
        {
            if (row == null || !row.Row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return String.Empty;
            return Convert.ToString(row[column]);
        }

        internal static int? RowId(DataRowView row, string column)
        {
            int id;
            return Int32.TryParse(CellText(row, column), out id) ? (int?)id : null;
        }

        internal static void BindGrid(DataGridView grid, DataTable rows)
        {
            grid.DataSource = rows;
            grid.ClearSelection();
        }

        internal static void ShowPage(Panel selected, params Panel[] pages)
        {
            Control host = selected.Parent;
            if (host != null) host.SuspendLayout();
            try
            {
                // Show the destination before hiding the previous page.
                selected.Visible = true;
                selected.BringToFront();
                foreach (Panel page in pages)
                    if (page != selected) page.Visible = false;
                selected.AutoScrollPosition = Point.Empty;
            }
            finally { if (host != null) host.ResumeLayout(true); }
        }

        // The preview describes only administrator-owned cleanup; protected records are never deleted.
        internal static bool ConfirmDeletion(IWin32Window owner, AdminDeletionImpact impact)
        {
            return ConfirmChange(owner, impact, false);
        }

        internal static bool ConfirmOfferingMove(IWin32Window owner, AdminDeletionImpact impact)
        {
            return ConfirmChange(owner, impact, true);
        }

        private static bool ConfirmChange(IWin32Window owner, AdminDeletionImpact impact, bool moving)
        {
            using (Form dialog = new Form
            {
                Text = moving ? (impact.CanDelete ? "Confirm offering change" : "Offering change unavailable") :
                    (impact.CanDelete ? "Confirm deletion" : "Deletion unavailable"),
                ClientSize = new Size(590, 450), MinimumSize = new Size(480, 370),
                StartPosition = FormStartPosition.CenterParent, FormBorderStyle = FormBorderStyle.Sizable,
                MinimizeBox = false, MaximizeBox = false, ShowInTaskbar = false,
                BackColor = Color.FromArgb(241,245,248), Font = new Font("Segoe UI",10F)
            })
            {
                TableLayoutPanel layout = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, Padding = new Padding(18)
                };
                layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100F));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute,70F));
                layout.RowStyles.Add(new RowStyle(SizeType.Percent,100F));
                layout.RowStyles.Add(new RowStyle(SizeType.Absolute,54F));
                Label heading = new Label
                {
                    Text = (moving ? (impact.CanDelete ? "Move " : "Cannot move ") :
                        (impact.CanDelete ? "Delete " : "Cannot delete ")) + impact.Title,
                    Dock = DockStyle.Fill, Font = new Font("Segoe UI",16F,FontStyle.Bold),
                    ForeColor = Ink, AutoEllipsis = true
                };
                layout.Controls.Add(heading,0,0);
                FlowLayoutPanel details = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill, FlowDirection = FlowDirection.TopDown, WrapContents = false,
                    AutoScroll = true, BackColor = Color.White, Padding = new Padding(12)
                };
                Action<string,bool> addLine = delegate(string text,bool bold)
                {
                    Label label = new Label
                    {
                        Text = text, AutoSize = true, MaximumSize = new Size(490,0),
                        Font = new Font("Segoe UI",10F,bold?FontStyle.Bold:FontStyle.Regular),
                        ForeColor = Ink, Margin = new Padding(3,3,3,5)
                    };
                    details.Controls.Add(label);
                    details.ClientSizeChanged += delegate { label.MaximumSize = new Size(Math.Max(220,details.ClientSize.Width-38),0); };
                };
                addLine(impact.CanDelete ? "Records affected by this change" : "Protected records — no changes will be made", true);
                foreach (string line in impact.CanDelete?impact.Cleanup:impact.Blockers) addLine(line,false);
                if (impact.CanDelete)
                {
                    foreach (string note in impact.Notes) addLine(note,false);
                    addLine("This action cannot be undone.",true);
                }
                else addLine("Stored academic records and course plans will be kept. Resolve the listed dependencies before continuing.",false);
                layout.Controls.Add(details,0,1);
                FlowLayoutPanel actions = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, WrapContents = false,
                    Padding = new Padding(0,8,0,0)
                };
                Button cancel = new Button
                {
                    Text = impact.CanDelete ? "Cancel" : "Close", DialogResult = DialogResult.Cancel,
                    Size = new Size(112,36), FlatStyle = FlatStyle.Flat, BackColor = Color.White, ForeColor = Ink
                };
                RoundButton(cancel,true);
                if (impact.CanDelete)
                {
                    Button confirm = new Button
                    {
                        Text = moving ? "Move" : "Delete", DialogResult = DialogResult.OK, Size = new Size(112,36),
                        FlatStyle = FlatStyle.Flat, BackColor = moving ? Teal : Color.FromArgb(180,35,24), ForeColor = Color.White
                    };
                    RoundButton(confirm,false);
                    actions.Controls.Add(confirm);
                }
                actions.Controls.Add(cancel);
                layout.Controls.Add(actions,0,2);
                dialog.Controls.Add(layout);
                dialog.CancelButton = cancel;
                DialogResult result = dialog.ShowDialog(owner);
                return impact.CanDelete && result == DialogResult.OK;
            }
        }

        // No confirmation is displayed until a service explicitly reports a successful operation.
        internal static void RequestSave(Form form, EventHandler handler, object sender)
        {
            if (handler != null)
                handler(sender, EventArgs.Empty);
            else
                MessageBox.Show(form, "This form is ready for the administration service. No database changes have been made.",
                    "SCAIS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
