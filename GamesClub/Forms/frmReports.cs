using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using GamesClub_BeL.Entities;
using GamesClub_BeL.Services;
using GamesClub_DataAL.Repositories;
using GamesClubShared;
using GamesClubShared.Interfaces.Repositories;
using GamesClubShared.Utilities;

namespace GamesClub
{
    public partial class frmReports : Form
    {
        private readonly Reports_BL _reportBL;
        private readonly ExportServiceB _exportServiceB;

        private DataTable _currentData;
        private string _currentTitle;

        public frmReports()
        {
            InitializeComponent();

            IReportRepository reportRepo = new Reports_DA();
            _reportBL = new Reports_BL(reportRepo);

            Utilities.SetupGrid(dgvReport);
            LoadDailyReport(); // افتح على التقرير اليومي
        }      

        // ══════════════════════════════════════
        // أزرار التقارير
        // ══════════════════════════════════════
        private void btnDaily_Click(object sender, EventArgs e) => LoadDailyReport();

        private void btnMonthly_Click(object sender, EventArgs e) => LoadMonthlyReport();

        private void btnTableStats_Click(object sender, EventArgs e) => LoadTableStats();

        private void LoadDailyReport()
        {
            _currentTitle = "Daily Revenue Report";
            _currentData = _reportBL.GetDailyRevenue(30);
            dgvReport.DataSource = _currentData;
            lblReportTitle.Text = "📅 Daily Revenue — Last 30 Days";
            UpdateSummary();
        }

        private void LoadMonthlyReport()
        {
            _currentTitle = "Monthly Revenue Report";
            _currentData = _reportBL.GetMonthlyRevenue();
            dgvReport.DataSource = _currentData;
            lblReportTitle.Text = "📆 Monthly Revenue";
            UpdateSummary();
        }

        private void LoadTableStats()
        {
            _currentTitle = "Table Statistics";
            _currentData = _reportBL.GetTableStats();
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
                new GenericPrinter(_currentData, _currentTitle)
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
            _exportServiceB.ExportToExcel(_currentData, _currentTitle);
        }

        private void btnClose_Click(object sender, EventArgs e)
            => Close();

    }
}
