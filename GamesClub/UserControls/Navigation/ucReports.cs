using GamesClub.Services;
using GamesClub_BeL.Entities;
using GamesClub_BeL.Services;
using GamesClub_DataAL.Repositories;
using GamesClubShared;
using GamesClubShared.Interfaces.Repositories;
using System.ComponentModel;
using System.Runtime.Versioning;
using GamesClubShared.Logging;

namespace GamesClub
{
    [SupportedOSPlatform("windows")]
    [ToolboxItem(true)]
    [DesignerCategory("UserControl")]
    public partial class ucReports : UserControl
    {

        // ══════════════════════════════
        // Fields (تعتمد على طبقة الأعمال فقط)
        // ══════════════════════════════
        private readonly SESSIONS_BL _sessionsBL;
        private readonly Reports_BL _reportsBL;

        public ucReports()
        {
            InitializeComponent();

            ISessionRepository sessionRepo = new SESSIONS_DA();
            _sessionsBL = new SESSIONS_BL(sessionRepo);

            IReportRepository reportRepo = new Reports_DA();
            _reportsBL = new Reports_BL(reportRepo);

            btnFilter.Click += btnFilter_Click;

            //foreach (var grid in new[] { dgvSessions, dgvByGame, dgvDaily })
            //    grid.DataBindingComplete += (_, _) =>
            //    {
            //        foreach (DataGridViewColumn col in grid.Columns)
            //            col.MinimumWidth = 110;
            //    };
           
            LoadTodaySummary();
        }

        private async void LoadTodaySummary()
        {
            try
            {
                lblTodayRevenue.Text = $"{await _reportsBL.GetTodayRevenueAsync():F2} EGP";
                lblTotalRevenue.Text = $"{await _reportsBL.GetTotalRevenueAsync():F2} EGP";
                lblSessionsCount.Text = $"{await _sessionsBL.GetSessionsCountAsync()}";
                lblAvgSession.Text = $"{_reportsBL.GetAverageSessionDuration() / 60} دقيقة";

                dtpFrom.Value = DateTime.Today.AddDays(-30);
                dtpTo.Value = DateTime.Today;

                dgvSessions.DataSource = await _sessionsBL.GetRecentSessionsAsync(50);
                var headers = new Dictionary<string, string>
                {
                    ["SessionId"] = "رقم الجلسة",
                    ["GameTableId"] = "رقم الطاولة",
                    ["PlayerName"] = "اللاعب",
                    ["SessionStartTime"] = "البداية",
                    ["SessionEndTime"] = "النهاية",
                    ["DurationSeconds"] = "المدة بالثواني",
                    ["TotalFees"] = "الإجمالي",
                    ["NetAmount"] = "الصافي",
                    ["PaymentStatus"] = "حالة الدفع"
                };
                foreach (DataGridViewColumn col in dgvSessions.Columns)
                {
                    if (headers.TryGetValue(col.Name, out var text)) col.HeaderText = text;
                    col.Visible = true;
                    if (col.Width < 80) col.Width = 80;
                }

                if (dgvSessions.DataSource is System.Data.DataTable table)
                {
                    decimal total = 0;
                    foreach (System.Data.DataRow row in table.Rows)
                        total += Convert.ToDecimal(row["NetAmount"]);
                    lblFooter.Text = $"إجمالي آخر {table.Rows.Count} جلسة: {total:N2} جنيه";
                }

                dgvByGame.DataSource = await _reportsBL.GetRevenueByGameTypeAsync();
                dgvDaily.DataSource = await _reportsBL.GetDailyRevenueAsync(30);
            }
            catch (Exception ex)
            {
                Logger.Log(ex, "LoadTodaySummary");
                MessageBox.Show("تعذر تحميل التقارير. حاول مرة أخرى.");
            }
        }

        private async void btnExcel_Click(object sender, EventArgs e)
        {
            // تصدير لـ Excel
            ExcelSaver.Save(await _sessionsBL.GetRecentSessionsAsync(10000), "Sessions");
        }

        private async void btnFilter_Click(object? sender, EventArgs e)
        {
            try
            {
                var from = dtpFrom.Value.Date;
                var to = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);
                var table = await _reportsBL.GetSessionsByDateRangeAsync(from, to);
                dgvSessions.DataSource = table;
                decimal total = 0;
                foreach (System.Data.DataRow row in table.Rows)
                    if (row["الصافي"] != DBNull.Value)
                        total += Convert.ToDecimal(row["الصافي"]);
                lblFooter.Text = $"إجمالي النطاق: {total:F2} EGP — {table.Rows.Count} جلسة";
            }
            catch (Exception ex)
            {
                Logger.Log(ex, "btnFilter_Click");
                MessageBox.Show("تعذر تطبيق الفلتر. حاول مرة أخرى.");
            }
        }
    }
}
