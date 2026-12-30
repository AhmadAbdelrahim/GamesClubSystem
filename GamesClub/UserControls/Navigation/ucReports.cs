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
        //private readonly DatabaseHelper _db = DatabaseHelper.Instance;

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

            LoadTodaySummary();
        }

        public event Action<string> OnExportRequested;

        private async void LoadTodaySummary()
        {
            try
            {
                lblTodayRevenue.Text = $"{await _reportsBL.GetTodayRevenueAsync():F2} EGP";
                lblTotalRevenue.Text = $"{await _reportsBL.GetTotalRevenueAsync():F2} EGP";
                lblSessionsCount.Text = $"{await _sessionsBL.GetSessionsCountAsync()}";

                dtpFrom.Value = DateTime.Today.AddDays(-30);
                dtpTo.Value = DateTime.Today;

                dgvSessions.DataSource = await _sessionsBL.GetRecentSessionsAsync(50);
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

        private void uiTableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlRegularCount_Click(object sender, EventArgs e)
        {

        }       
    }
}