using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Printing;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using GamesClubShared;


namespace GamesClub_PL
{
    public partial class frmViewDB : Form
    {
        // ══════════════════════════════
        // #region Fields
        // ══════════════════════════════
        private readonly clsDatabaseHelper _db = clsDatabaseHelper.Instance;

        // ══════════════════════════════
        // #region Constructor
        // ══════════════════════════════
        public frmViewDB()
        {
            InitializeComponent();
            clsUtilities.SetupGrid(dgvSessions);

            clsTheme.ApplyGridTheme(dgvSessions, clsTheme.Dark.HeaderBg);

            // أخفِ زر حذف للـ Cashier
            btnDelete.Enabled = clsUserModel.Current?.IsAdmin ?? false;

            //clsTheme.StyleButton(btnFilter, clsTheme.Buttons.Success);

            //clsTheme.StyleButton(btnDelete, clsTheme.Buttons.Danger);

            _loadData();
        }       

        // ══════════════════════════════
        // تحميل البيانات
        // ══════════════════════════════
        private void _loadData()
        {
            dgvSessions.DataSource = _db.GetRecentSessions();

            decimal today = _db.GetTodayRevenue();
            lblRevenue.Text = $"Today's Revenue: {today:F2} EGP";

            decimal total = _db.GetTotalRevenue();
            lblTotal.Text = $"TOTAL Revenue : {total:F2} EGP";
        }

        private void _deleteSessions()
        {
            // تحقق من عدد الجلسات مباشرةً
            if (_db.GetSessionsCount() == 0)
            {
                MessageBox.Show("There are no sessions to delete.", "Nothing to Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // متغير محلي — لا تستخدم this.DialogResult
            var confirm = MessageBox.Show("Are you sure you want to delete ALL sessions?\nThis cannot be undone!", "Confirm Delete",
                MessageBoxButtons.YesNo,        // Yes/No أوضح من OK/Cancel
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            if (_db.DeleteAllSessions())
            {
                MessageBox.Show("All sessions deleted successfully.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _loadData(); // أعد تحميل البيانات
            }
            else
            {
                MessageBox.Show("Failed to delete sessions.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ══════════════════════════════
        // #region Button Events
        // ══════════════════════════════
        private void btnRefresh_Click(object sender, EventArgs e) => _loadData();

        private void btnClose_Click(object sender, EventArgs e) => Close();

        private void btnPrint_Click(object sender, EventArgs e) => PrintReceipt();

        private void btnDelete_Click(object sender, EventArgs e) => _deleteSessions();

        // ══════════════════════════════
        // #region Print
        // ══════════════════════════════
        private void PrintReceipt()
        {

            // 1. جلب البيانات (نفس التي في الـ DataGridView)
            DataTable data = _db.GetRecentSessions(100); // أو (_db.GetRecentSessions(100))

            if (data == null || data.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات للطباعة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // clsGenericPrinter فقط — لا كنترولز إضافية
            using var printer = new clsGenericPrinter(data, "جلسات نادي البلياردو")
            {
                HeaderBackColor = Color.DarkBlue,
                RowOddColor = Color.FromArgb(230, 242, 255),
                ShowPageNumbers = true,
                RepeatHeader = true,
                Footer = $"Printed on: {DateTime.Now:dd/MM/yyyy HH:mm}" + "    |    Games Club Management System",
                PrintMargins = new Margins(40, 40, 50, 50)
            };

            // معاينة — وزر Print بداخلها يعمل بشكل صحيح
            printer.PrintWithPreview();
        }

        // فلتر التاريخ
        private void btnFilter_Click(object sender, EventArgs e)
        {

            var from = dtpFrom.Value.Date;
            var to = dtpTo.Value.Date;

            if (from > to)
            {
                MessageBox.Show("From date must be before To date.","Invalid Range", MessageBoxButtons.OK,MessageBoxIcon.Warning);
                return;
            }

            dgvSessions.DataSource = _db.GetSessionsByDateRange(from, to);

            // احسب الـ Revenue الفعلي للفترة
            decimal periodRevenue = _db.GetRevenueByDateRange(from, to);
            lblRevenue.Text = $"Period Revenue ({from:dd/MM} → {to:dd/MM}): {periodRevenue:F2} EGP";
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
            => _loadData();


        // تصدير Excel
        private void btnExport_Click(object sender, EventArgs e)
        {
            var data = _db.GetRecentSessions(1000);
            clsExcelExporter.ExportToCsv(data, "Pool_Club_Sessions");
        }

        // نسخ احتياطي
        private void btnBackup_Click(object sender, EventArgs e)
          => clsBackupManager.BackupNow();
    }
}