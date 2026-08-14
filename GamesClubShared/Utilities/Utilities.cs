using System;
using System.Collections.Generic;
using System.Text;

namespace GamesClubShared.Utilities
{
    public static class Utilities
    {
        // ════════════════════════════════
        // ضبط شكل الـ Grid لل DataGridView
        // ════════════════════════════════
        // Font تُدار تلقائياً عبر DataGridView نفسه
        // DataGridView يأخذ ملكية الـ Font ويحررها
        public static void SetupGrid(DataGridView dgv, Color? headerBack = null, Color? alternateRow = null)
        {
            // ألوان قابلة للتخصيص مع قيم افتراضية
            Color hBack = headerBack ?? Color.DarkSlateBlue;
            Color altRow = alternateRow ?? Color.FromArgb(230, 240, 255);

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = hBack;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = altRow;

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.RowHeadersVisible = false;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        }




    }
}
