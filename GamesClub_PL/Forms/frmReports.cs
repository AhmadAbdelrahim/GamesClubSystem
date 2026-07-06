using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GamesClubShared;

namespace GamesClub_PL
{
    public partial class frmReports : Form
    {
        private readonly clsDatabaseHelper _db = clsDatabaseHelper.Instance;
        private DataTable _currentData;
        private string _currentTitle;

        public frmReports()
        {
            InitializeComponent();
            clsUtilities.SetupGrid(dgvReport);
            LoadDailyReport(); // افتح على التقرير اليومي
        }      

        // ══════════════════════════════════════
        // أزرار التقارير
        // ══════════════════════════════════════
        private void btnDaily_Click(object sender, EventArgs e)
            => LoadDailyReport();

        private void btnMonthly_Click(object sender, EventArgs e)
            => LoadMonthlyReport();

        private void btnTableStats_Click(object sender, EventArgs e)
             => LoadTableStats();

        private void LoadDailyReport()
        {
            _currentTitle = "Daily Revenue Report";
            _currentData = _db.GetDailyRevenue(30);
            dgvReport.DataSource = _currentData;
            lblReportTitle.Text = "📅 Daily Revenue — Last 30 Days";
            UpdateSummary();
        }

        private void LoadMonthlyReport()
        {
            _currentTitle = "Monthly Revenue Report";
            _currentData = _db.GetMonthlyRevenue();
            dgvReport.DataSource = _currentData;
            lblReportTitle.Text = "📆 Monthly Revenue";
            UpdateSummary();
        }

        private void LoadTableStats()
        {
            _currentTitle = "Table Statistics";
            _currentData = _db.GetTableStats();
            dgvReport.DataSource = _currentData;
            lblReportTitle.Text = "🎱 Table Performance";
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            lblTotalRows.Text = $"Records: {_currentData?.Rows.Count ?? 0}";
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_currentData == null) return;
            using var printer =
                new clsGenericPrinter(_currentData, _currentTitle)
                {
                    HeaderBackColor = Color.DarkSlateBlue,
                    RepeatHeader = true,
                    ShowPageNumbers = true,
                    Footer = $"Pool Club — {_currentTitle} — " +
                             $"{DateTime.Now:dd/MM/yyyy}"
                };
            printer.PrintWithPreview();
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_currentData == null) return;
            clsExcelExporter.ExportToCsv(_currentData, _currentTitle);
        }

        private void btnClose_Click(object sender, EventArgs e)
            => Close();

    }
}
