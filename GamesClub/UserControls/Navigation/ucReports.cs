using GamesClub_BeL.Entities;
using GamesClub_BeL.Services;
using GamesClub_DataAL.Repositories;
using GamesClubShared;
using GamesClubShared.Interfaces.Repositories;
using System.ComponentModel;
using System.Runtime.Versioning;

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
        private readonly ExportServiceB _exportService;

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
            lblTodayRevenue.Text = $"{await _reportsBL.GetTodayRevenueAsync():F2} EGP";
            lblTotalRevenue.Text = $"{await _reportsBL.GetTotalRevenueAsync():F2} EGP";
            lblSessionsCount.Text = $"{await _sessionsBL.GetSessionsCountAsync()}";

            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpFrom.Value = DateTime.Today.AddDays(-30);

            dtpTo.Value = DateTime.Today;

            dgvSessions.DataSource = await _sessionsBL.GetRecentSessionsAsync(50);
            dgvByGame.DataSource = await _reportsBL.GetRevenueByGameTypeAsync();
            dgvDaily.DataSource = await _reportsBL.GetDailyRevenueAsync(30);
        }

        //private void dtpFrom_ValueChanged(object sender, EventArgs e) => FilterByDate();
        //private void dtpTo_ValueChanged(object sender, EventArgs e) => FilterByDate();

        //private async void FilterByDate()
        //{
        //    var dt = await _db.GetSessionsByDateRangeAsync(dtpFrom.Value, dtpTo.Value);
        //    dgvSessions.DataSource = dt;
        //    lblFilteredRevenue.Text = $"{await _db.GetRevenueByDateRangeAsync(dtpFrom.Value, dtpTo.Value):F2} EGP";
        //}

        private async void btnExcel_Click(object sender, EventArgs e)
        {
            // تصدير لـ Excel
            var dt = await _sessionsBL.GetRecentSessionsAsync(10000);
            // clsExcelExporter.Export(dt, "Sessions_Report");
        }


        private void uiTableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pnlRegularCount_Click(object sender, EventArgs e)
        {

        }

       
    }
}
