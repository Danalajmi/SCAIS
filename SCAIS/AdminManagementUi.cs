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
            foreach (Panel page in pages)
                page.Visible = page == selected;
            selected.AutoScrollPosition = Point.Empty;
            selected.BringToFront();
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
