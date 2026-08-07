using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Text;
    using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;
using GamesClubShared;

namespace GamesClub
{
    public partial class frmPrintPreview : Form
    {
        // ══════════════════════════════
        // #region Fields
        // ══════════════════════════════
        private readonly GenericPrinter _printer;

        // مستويات Zoom المتاحة
        private readonly double[] _zoomLevels =
            { 0.25, 0.50, 0.75, 1.00, 1.25, 1.50, 2.00 };
        private int _zoomIndex = 2; // ابدأ بـ 75%

        // عدد الصفحات الفعلي — يُحدَّث بعد الرسم
        private int _totalPages = 1;

        // الصفحة الحالية (تبدأ من 1 للعرض، 0 داخلياً)
        private int _currentPage = 1;
        private GenericPrinter clsGenericPrinter;

        // ══════════════════════════════
        // #region Constructor
        // ══════════════════════════════      
        public frmPrintPreview(GenericPrinter printer)
        {
            InitializeComponent();
            _printer = printer;
            //SetupForm();
            SetupPreview();
        }

        //public frmPrintPreview(clsGenericPrinter clsGenericPrinter)
        //{
        //    this.clsGenericPrinter = clsGenericPrinter;
        //}

        // ══════════════════════════════
        // #region Setup
        // ══════════════════════════════
        private void SetupForm()
        {
            this.Text = $"🖨️ Print Preview — {_printer.Title}";
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void SetupPreview()
        {
            // ربط الـ PrintPreviewControl بـ PrintDocument مباشرةً
            printPreviewControl1.Document = _printer.PrintDocument;
            printPreviewControl1.Zoom = _zoomLevels[_zoomIndex];
            printPreviewControl1.AutoZoom = false;
            printPreviewControl1.BackColor = Color.FromArgb(82, 82, 82);

            // صفحة واحدة ظاهرة في وقت واحد — أوضح للتنقل
            printPreviewControl1.Rows = 1;
            printPreviewControl1.Columns = 1;

            UpdateZoomLabel();
            UpdatePageLabel();
        }

        // ══════════════════════════════
        // #region Button Events
        // ══════════════════════════════
        // Print — نتحكم فيه بالكامل
        private void btnPrint_Click(object sender, EventArgs e)
        {
            using var dlg = new PrintDialog
            {
                Document = _printer.PrintDocument,
                AllowSomePages = true
            };

            if (dlg.ShowDialog() != DialogResult.OK) return;

            // أعد التهيئة ثم اطبع
            _printer.ResetState();
            _printer.PrintDocument.Print();

            // أعد المعاينة للصفحة الأولى بعد الطباعة
            _currentPage = 1;
            printPreviewControl1.StartPage = 0;
            UpdatePageLabel();
            UpdateNavigationButtons();

            MessageBox.Show(
                "Print job sent successfully!",
                "Print",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Page Setup — يُحدِّث المعاينة بعد التغيير
        private void btnPageSetup_Click(object sender, EventArgs e)
        {
            using var dlg = new PageSetupDialog
            {
                Document = _printer.PrintDocument
            };

            if (dlg.ShowDialog() != DialogResult.OK) return;

            // أعد رسم المعاينة بعد تغيير إعدادات الصفحة
            _printer.ResetState();
            _currentPage = 1;
            printPreviewControl1.InvalidatePreview();
            //UpdatePageLabel();


            // انتظر قليلاً ثم حدِّث العدد
            // InvalidatePreview يُعيد الرسم بشكل غير متزامن
            this.BeginInvoke(new Action(() =>
            {
                _totalPages = _printer.PageCount;
                UpdatePageLabel();
                UpdateNavigationButtons();
            }));
        }

        // Zoom Out
        private void btnZoomOut_Click(object sender, EventArgs e)
        {
            if (_zoomIndex <= 0) return;
            _zoomIndex--;
            ApplyZoom();
        }

        // Zoom In
        private void btnZoomIn_Click(object sender, EventArgs e)
        {
            if (_zoomIndex >= _zoomLevels.Length - 1) return;
            _zoomIndex++;
            ApplyZoom();
        }

        // Fit to Width
        private void btnFit_Click(object sender, EventArgs e)
        {
            printPreviewControl1.AutoZoom = true;
            lblZoom.Text = "Auto";
        }

        // ══════════════════════════════
        // #region Navigation — التنقل بين الصفحات
        // ══════════════════════════════

        // الصفحة السابقة
        private void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (_currentPage <= 1) return;
            _currentPage--;
            GoToPage(_currentPage);
        }

        // الصفحة التالية
        private void btnNextPage_Click(object sender, EventArgs e)
        {
            if (_currentPage >= _totalPages) return;
            _currentPage++;
            GoToPage(_currentPage);
        }

        // الانتقال لصفحة محددة
        private void GoToPage(int pageNumber)
        {
            // StartPage يبدأ من 0 داخلياً
            printPreviewControl1.StartPage = pageNumber - 1;
            UpdatePageLabel();
            UpdateNavigationButtons();
        }



        // ══════════════════════════════
        // #region Helpers
        // ══════════════════════════════
        private void ApplyZoom()
        {
            printPreviewControl1.AutoZoom = false;
            printPreviewControl1.Zoom = _zoomLevels[_zoomIndex];
            UpdateZoomLabel();
        }

        private void UpdateZoomLabel()
        {
            lblZoom.Text = $"{(int)(_zoomLevels[_zoomIndex] * 100)}%";
        }

        private void UpdatePageLabel()
        {
            lblPage.Text = $"{_currentPage} / {_totalPages}";
        }

        private void UpdateNavigationButtons()
        {
            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < _totalPages;

            // تغيير لون الأزرار المعطلة بصرياً
            btnPrevPage.ForeColor = btnPrevPage.Enabled ? Color.White : Color.Gray;
            btnNextPage.ForeColor = btnNextPage.Enabled ? Color.White : Color.Gray;
        }

        // ══════════════════════════════
        // #region OnShown — تحديث عدد الصفحات بعد رسم المعاينة
        // ══════════════════════════════
        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);

            // ✅ بعد اكتمال رسم المعاينة — اقرأ العدد الفعلي
            // PrintPreviewControl يرسم كل الصفحات عند الفتح
            // clsGenericPrinter يحدِّث PageCount في كل OnPrintPage
            _totalPages = _printer.PageCount;
            _currentPage = 1;

            UpdatePageLabel();
            UpdateNavigationButtons();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}