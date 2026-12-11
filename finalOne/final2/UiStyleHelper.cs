using System;
using System.Drawing;
using System.Windows.Forms;

namespace test1
{
    internal static class UiStyleHelper
    {
        public static readonly Color BrandBlue = Color.FromArgb(28, 61, 115);
        public static readonly Color HeaderText = Color.White;
        public static readonly Color SelectionBack = Color.FromArgb(200, 220, 248);
        public static readonly Color AltRowBack = Color.FromArgb(248, 250, 252);
        public static readonly Color GridLineColor = Color.FromArgb(229, 231, 235);
        public static readonly Color CardBorderColor = Color.FromArgb(209, 213, 219);

        /// <summary>
        /// Applies the standard blue column header and hides the empty left row-header column.
        /// </summary>
        public static void StyleDataGridView(DataGridView grid, bool useAlternatingRows = true)
        {
            if (grid == null) return;

            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Color.White;
            grid.GridColor = GridLineColor;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 34;

            grid.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = BrandBlue,
                ForeColor = HeaderText,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                SelectionBackColor = BrandBlue,
                SelectionForeColor = HeaderText,
                Padding = new Padding(6, 0, 6, 0),
                WrapMode = DataGridViewTriState.True
            };

            grid.DefaultCellStyle = new DataGridViewCellStyle
            {
                Alignment = DataGridViewContentAlignment.MiddleLeft,
                BackColor = Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                SelectionBackColor = SelectionBack,
                SelectionForeColor = Color.Black,
                Padding = new Padding(6, 2, 6, 2)
            };

            grid.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = useAlternatingRows ? AltRowBack : Color.White,
                ForeColor = Color.FromArgb(30, 41, 59),
                SelectionBackColor = SelectionBack,
                SelectionForeColor = Color.Black
            };

            grid.RowTemplate.Height = 28;
        }

        /// <summary>
        /// Recursively styles every DataGridView inside a root control container.
        /// </summary>
        public static void StyleAllDataGridViews(Control root, bool useAlternatingRows = true)
        {
            if (root == null) return;

            if (root is DataGridView dgv)
            {
                StyleDataGridView(dgv, useAlternatingRows);
            }

            foreach (Control child in root.Controls)
            {
                StyleAllDataGridViews(child, useAlternatingRows);
            }
        }

        /// <summary>
        /// Attaches a crisp 1px border paint handler to a card panel so inner header labels never break the border.
        /// </summary>
        public static void ApplyCardBorder(Panel panel, Color? borderColor = null)
        {
            if (panel == null) return;
            Color color = borderColor ?? CardBorderColor;
            panel.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(color, 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1);
                }
            };
        }
    }
}
