using System;
using System.Collections.Generic;
using System.Text;

namespace GamesClubShared.Utilities
{
    public static class Theme
    {
        // ══════════════════════════════════════
        // الألوان الرئيسية
        // ══════════════════════════════════════
        public static class Dark
        {
            public static Color FormBg = Color.FromArgb(26, 31, 46);  // #1A1F2E
            public static Color PanelBg = Color.FromArgb(22, 34, 56);  // #162238
            public static Color HeaderBg = Color.FromArgb(12, 68, 124);  // #0C447C
            public static Color PrimaryBtn = Color.FromArgb(24, 95, 165);  // #185FA5
            public static Color TextPrimary = Color.FromArgb(230, 241, 251);  // #E6F1FB
            public static Color TextMuted = Color.FromArgb(181, 212, 244);  // #B5D4F4
        }

        // ══════════════════════════════════════
        // الألوان الدلالية
        // ══════════════════════════════════════
        public static class Status
        {
            // ترابيزة شغّالة
            public static Color ActiveBg = Color.FromArgb(232, 245, 233);
            public static Color ActiveText = Color.FromArgb(39, 80, 10);
            public static Color ActiveBorder = Color.LimeGreen;

            // ترابيزة متوقفة مؤقتاً
            public static Color PausedBg = Color.FromArgb(255, 248, 225);
            public static Color PausedText = Color.FromArgb(99, 56, 6);
            public static Color PausedBorder = Color.FromArgb(239, 159, 39);

            // ترابيزة فاضية
            public static Color EmptyBg = SystemColors.Control;
            public static Color EmptyText = SystemColors.ControlDark;
        }

        // ══════════════════════════════════════
        // الأزرار
        // ══════════════════════════════════════
        public static class Buttons
        {
            public static Color Primary = Color.FromArgb(24, 95, 165);   // أزرق
            public static Color Success = Color.FromArgb(39, 174, 96);   // أخضر
            public static Color Danger = Color.FromArgb(247, 82, 112);   // أحمر
            public static Color Warning = Color.FromArgb(243, 156, 18);  // برتقالي
            public static Color Secondary = Color.FromArgb(108, 117, 125);  // رمادي
            public static Color White = Color.White;
        }

        // ══════════════════════════════════════
        // تطبيق الثيم على DataGridView
        // ══════════════════════════════════════
        public static void ApplyGridTheme(DataGridView dgv, Color? headerColor = null)
        {
            Color hColor = headerColor ?? Dark.HeaderBg;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = hColor;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(30, 30, 30);
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 10);
            dgv.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(230, 241, 251);  // أزرق فاتح جداً

            dgv.GridColor = Color.FromArgb(220, 220, 220);
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // ✅ لون الصف المحدد
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(181, 212, 244);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(12, 68, 124);
        }

        // ══════════════════════════════════════
        // تطبيق الثيم على Button
        // ══════════════════════════════════════
        public static void StyleButton(Button btn, Color backColor, Color foreColor = default)
        {
            if (foreColor == default) foreColor = Color.White;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Dark(backColor, 0.1f);
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.2f);
            btn.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            btn.Cursor = Cursors.Hand;
        }
    }
}
