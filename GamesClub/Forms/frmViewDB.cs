using GamesClub_BeL.Entities;
using GamesClub_BeL.Services;
using GamesClub_DataAL.Repositories;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Session;
using GamesClubShared.Utilities;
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


namespace GamesClub
{
    public partial class frmViewDB : Form
    {
        // ══════════════════════════════
        // Fields (تعتمد على طبقة الأعمال فقط)
        // ══════════════════════════════
        private readonly SESSIONS_BL _sessionsBL;
        private readonly Reports_BL _reportsBL;
        private readonly ExportServiceB _exportService;

        // ══════════════════════════════
        // #region Constructor
        // ══════════════════════════════
        public frmViewDB()
        {
            InitializeComponent();

            Utilities.SetupGrid(dgvSessions);
            Theme.ApplyGridTheme(dgvSessions, Theme.Dark.HeaderBg);

            ISessionRepository sessionRepo = new SESSIONS_DA();
            _sessionsBL = new SESSIONS_BL(sessionRepo);

            IReportRepository reportRepo = new Reports_DA();
            _reportsBL = new Reports_BL(reportRepo);

            // صلاحية الحذف - أخفِ زر حذف للـ Cashier
            btnDelete.Enabled = UserSession.IsCurrentUserAdmin();

            _loadData();
        }       

        // ══════════════════════════════
        // تحميل البيانات
        // ══════════════════════════════
        private void _loadData()
        {           
            // جلب آخر الجلسات
            dgvSessions.DataSource = _sessionsBL.GetRecentSessions();

            // إيرادات اليوم
            decimal todayRevenue = _reportsBL.GetTodayRevenue();
            lblRevenue.Text = $"Today's Revenue: {todayRevenue:F2} EGP";

            // إجمالي الإيرادات
            decimal totalRevenue = _reportsBL.GetTotalRevenue();
            lblTotal.Text = $"TOTAL Revenue : {totalRevenue:F2} EGP";
        }

        private void _deleteSessions()
        {
            // تحقق من عدد الجلسات مباشرةً
            int count = _sessionsBL.GetSessionsCount();
            if (count == 0)
            {
                MessageBox.Show("There are no sessions to delete.", "Nothing to Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // متغير محلي — لا تستخدم this.DialogResult
            var confirm = MessageBox.Show("Are you sure you want to delete ALL sessions?\nThis cannot be undone!", "Confirm Delete",
                MessageBoxButtons.YesNo,        // Yes/No أوضح من OK/Cancel
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            bool deleted = _sessionsBL.DeleteAllSessions();
            if (deleted)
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
            DataTable data = _sessionsBL.GetRecentSessions(100);

            if (data == null || data.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات للطباعة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var printer = new GenericPrinter(data, "جلسات نادي البلياردو")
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

            // جلب الجلسات في النطاق
            dgvSessions.DataSource = _sessionsBL.GetSessionsByDateRange(from, to);

            // احسب الـ Revenue الفعلي للفترة
            // حساب الإيرادات في النطاق
            decimal periodRevenue = _reportsBL.GetTotalRevenueByDateRange(from, to);
            lblRevenue.Text = $"Period Revenue ({from:dd/MM} → {to:dd/MM}): {periodRevenue:F2} EGP";
        }

        private void btnClearFilter_Click(object sender, EventArgs e)
            => _loadData();


        // تصدير Excel
        private void btnExport_Click(object sender, EventArgs e)
        {
            var data = _sessionsBL.GetRecentSessions(1000);
            _exportService.ExportToExcel(data, "Pool_Club_Sessions");
        }

        // نسخ احتياطي
        private void btnBackup_Click(object sender, EventArgs e)
          => BackupManager.BackupNow();
    }
}