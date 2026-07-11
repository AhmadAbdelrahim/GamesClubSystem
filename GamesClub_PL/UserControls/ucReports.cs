using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GamesClub_PL
{
    public partial class ucReports : UserControl
    {
        private readonly clsDatabaseHelper _db = clsDatabaseHelper.Instance;

        public ucReports()
        {
            InitializeComponent();
            LoadTodaySummary();

        }

        public event Action<string> OnExportRequested;


        private async void LoadTodaySummary()
        {
            lblTodayRevenue.Text = $"{await _db.GetTodayRevenueAsync():F2} EGP";
            lblTotalRevenue.Text = $"{await _db.GetTotalRevenueAsync():F2} EGP";
            lblSessionsCount.Text = $"{await _db.GetSessionsCountAsync()}";

            dgvSessions.DataSource = await _db.GetRecentSessionsAsync(50);
            dgvByGame.DataSource = await _db.GetRevenueByGameTypeAsync();
            dgvDaily.DataSource = await _db.GetDailyRevenueAsync(30);
        }

        //private void dtpFrom_ValueChanged(object sender, EventArgs e) => FilterByDate();
        //private void dtpTo_ValueChanged(object sender, EventArgs e) => FilterByDate();

        //private async void FilterByDate()
        //{
        //    var dt = await _db.GetSessionsByDateRangeAsync(dtpFrom.Value, dtpTo.Value);
        //    dgvSessions.DataSource = dt;
        //    lblFilteredRevenue.Text = $"{await _db.GetRevenueByDateRangeAsync(dtpFrom.Value, dtpTo.Value):F2} EGP";
        //}

        private async void btnExport_Click(object sender, EventArgs e)
        {
            // تصدير لـ Excel
            var dt = await _db.GetRecentSessionsAsync(10000);
            // clsExcelExporter.Export(dt, "Sessions_Report");
        }

    }
}
