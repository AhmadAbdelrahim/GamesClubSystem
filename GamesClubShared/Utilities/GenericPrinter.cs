using GamesClubShared.Interfaces.Services;
using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace GamesClubShared.Utilities
{
    /// <summary>
    /// كلاس عام لطباعة أي DataTable — يصلح لأي مشروع Windows Forms
    /// الاستخدام:
    ///   using var p = new clsGenericPrinter(myDataTable, "تقرير الجلسات");
    ///   p.PrintWithPreview();
    /// </summary>
    public class GenericPrinter : IDisposable
    {
        // ══════════════════════════════════════════
        // #region الخصائص — قابلة للتعديل { get; set; }
        // ══════════════════════════════════════════

        // init بدلاً من readonly — تُضبط عند الإنشاء أو قبل الطباعة
        public string Title { get; init; } = "Report";
        public string Footer { get; init; } = "";           // ملاحظة أسفل آخر صفحة
        public bool ShowPageNumbers { get; init; } = true;
        public bool RepeatHeader { get; init; } = true;       // هيدر في كل صفحة
        public bool PrintWithColors { get; init; } = true;
        public Margins PrintMargins { get; init; } = new Margins(50, 50, 50, 50);
        public int PageCount => _totalPages;

        //public int PageCount
        //{
        //    get
        //    {
        //        if (_totalPages == 0 && _dataSource.Rows.Count > 0)
        //            EstimateTotalPages();   // احسب إذا لم يكن محسوباً بعد
        //        return _totalPages;
        //    }
        //}

        // ألوان قابلة للتعديل
        public Color TitleColor { get; init; } = Color.Navy;
        public Color HeaderBackColor { get; init; } = Color.DarkBlue;
        public Color HeaderForeColor { get; init; } = Color.White;
        public Color RowEvenColor { get; init; } = Color.White;
        public Color RowOddColor { get; init; } = Color.FromArgb(235, 242, 255);
        public Color GridColor { get; init; } = Color.Gray;

        // أحجام الخطوط فقط — الكلاس ينشئها داخلياً ويحررها
        public float TitleFontSize { get; init; } = 16f;
        public float HeaderFontSize { get; init; } = 11f;
        public float BodyFontSize { get; init; } = 9f;
        public float FooterFontSize { get; init; } = 8f;
        public string FontFamily { get; init; } = "Arial";
        public static IPrintPreviewService? PreviewService { get; set; }

        // ══════════════════════════════════════════
        // #region الحقول الداخلية
        // ══════════════════════════════════════════
        private readonly DataTable _dataSource;       
        private readonly PrintDocument _printDocument;

        private int _currentRowIndex;
        private int _currentPageNumber;
        private int _totalPages;           // للـ "Page X of Y"
        private float[] _columnWidths;
        private bool _disposed;

        // ══════════════════════════════════════════
        // #region Constructor
        // ══════════════════════════════════════════
        public GenericPrinter(DataTable dataSource, string title = "Report")
        {
            _dataSource = dataSource ?? throw new ArgumentNullException(nameof(dataSource));

            Title = title;

            _printDocument = new PrintDocument();
            _printDocument.DefaultPageSettings.Margins = PrintMargins;
            _printDocument.BeginPrint += OnBeginPrint;
            _printDocument.PrintPage += OnPrintPage;
        }

        // أضف هذه الخاصية لتعريض PrintDocument للفورم الخاص
        public PrintDocument PrintDocument => _printDocument;

        // أضف هذه الدالة لإعادة التهيئة من الخارج
        public void ResetState()
        {
            _currentRowIndex = 0;
            _currentPageNumber = 0;
            _columnWidths = null;
        }

        // ══════════════════════════════════════════
        // #region API العام
        // ══════════════════════════════════════════
        public void PrintWithPreview()
        {
            if (!ValidateData()) return;

            EstimateTotalPages();

            // اضبط الحالة قبل المعاينة مباشرةً
            ResetState();

            // نافذتنا الخاصة — نتحكم فيها بالكامل
            //using var frm = new frmPrintPreview(this);
            //frm.ShowDialog();

            PreviewService?.Show(this);
        }

        public void PrintWithDialog()
        {
            if (!ValidateData()) return;

            EstimateTotalPages();
            ResetState();
            
            using var dlg = new PrintDialog { Document = _printDocument };
            if (dlg.ShowDialog() == DialogResult.OK)
                _printDocument.Print();            
        }

        public void PageSetup()
        {
            using var dlg = new PageSetupDialog { Document = _printDocument };
            dlg.ShowDialog();
        }

        // ══════════════════════════════════════════
        // #region أحداث الطباعة
        // ══════════════════════════════════════════

        // يُستدعى مرة واحدة قبل بدء الطباعة — تهيئة الحالة
        private void OnBeginPrint(object sender, PrintEventArgs e)
        {
            _currentRowIndex = 0;
            _currentPageNumber = 0;
            _columnWidths = null; // تُحسب عند أول صفحة
        }

        private void OnPrintPage(object sender, PrintPageEventArgs e)
        {
            var g = e.Graphics;
            float pageWidth = e.MarginBounds.Width;
            float pageHeight = e.MarginBounds.Height;
            float left = e.MarginBounds.Left;
            float y = e.MarginBounds.Top;

            _currentPageNumber++;

            // أنشئ الخطوط مرة واحدة بـ using — تُحرَّر تلقائياً
            using var fontTitle = new Font(FontFamily, TitleFontSize, FontStyle.Bold);
            using var fontHeader = new Font(FontFamily, HeaderFontSize, FontStyle.Bold);
            using var fontBody = new Font(FontFamily, BodyFontSize, FontStyle.Regular);
            using var fontFooter = new Font(FontFamily, FooterFontSize, FontStyle.Italic);
            // StringFormat مشتركة — تُنشأ مرة واحدة
            using var sfCenter = new StringFormat
            {
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };
            using var sfLeft = new StringFormat
            {
                Alignment = StringAlignment.Near,
                LineAlignment = StringAlignment.Center
            };

            // ── حساب عرض الأعمدة (مرة واحدة فقط) ────────────
            if (_columnWidths == null)
                _columnWidths = CalculateColumnWidths(g, fontHeader, fontBody, pageWidth);

            // ── عنوان (الصفحة الأولى فقط) ─────────────────────
            if (_currentPageNumber == 1)
                DrawTitle(g, fontTitle, sfCenter, ref y, left, pageWidth);

            // ── هيدر الأعمدة (كل صفحة لو RepeatHeader = true) ─
            if (_currentPageNumber == 1 || RepeatHeader)
                DrawHeaders(g, fontHeader, sfCenter, ref y, left);

            // ── صفوف البيانات ──────────────────────────────────
            float footerHeight = ShowPageNumbers ? fontFooter.GetHeight() + 10 : 0;
            float maxY = e.MarginBounds.Bottom - footerHeight;

            while (_currentRowIndex < _dataSource.Rows.Count)
            {
                float rowH = MeasureRowHeight(g, fontBody, _currentRowIndex);

                if (y + rowH > maxY)
                {
                    DrawPageFooter(g, fontFooter, sfCenter, e.MarginBounds);
                    e.HasMorePages = true;
                    return;
                }

                DrawDataRow(g, fontBody, sfLeft, ref y, left, _currentRowIndex);
                _currentRowIndex++;
            }

            // ── Footer آخر صفحة ────────────────────────────────
            DrawPageFooter(g, fontFooter, sfCenter, e.MarginBounds);
            if (!string.IsNullOrWhiteSpace(Footer))
                DrawFinalFooter(g, fontFooter, sfCenter, e.MarginBounds);


            // في نهاية الدالة — قبل return أو e.HasMorePages
            _totalPages = _currentPageNumber; // العدد الفعلي دائماً محدَّث

            // سطر واحد فقط يُضاف في النهاية
            // سواء HasMorePages = true أو false
            e.HasMorePages = false;            
        }

        // ══════════════════════════════════════════
        // #region دوال الرسم
        // ══════════════════════════════════════════
        private void DrawTitle(Graphics g, Font font, StringFormat sf, ref float y, float left, float pageWidth)
        {
            string text = $"{Title}\n{DateTime.Now:yyyy-MM-dd   HH:mm}";
            var size = g.MeasureString(text, font, (int)pageWidth);
            var rect = new RectangleF(left, y, pageWidth, size.Height + 10);


            // using يضمن تحرير الـ Brush
            using var brush = new SolidBrush(TitleColor);
            g.DrawString(text, font, brush, rect, sf);
            y += size.Height + 20;
        }

        private void DrawHeaders(Graphics g, Font font, StringFormat sf, ref float y, float left)
        {
            float x = left;
            float rowH = font.GetHeight() + 10;

            using var backBrush = new SolidBrush(PrintWithColors ? HeaderBackColor : Color.LightGray);
            using var foreBrush = new SolidBrush(HeaderForeColor);
            using var gridPen = new Pen(GridColor);

            for (int i = 0; i < _dataSource.Columns.Count; i++)
            {
                var rect = new RectangleF(x, y, _columnWidths[i], rowH);
                g.FillRectangle(backBrush, rect);
                g.DrawRectangle(gridPen, rect.X, rect.Y, rect.Width, rect.Height);
                g.DrawString(_dataSource.Columns[i].ColumnName, font, foreBrush, rect, sf);
                x += _columnWidths[i];
            }
            y += rowH;
        }

        private void DrawDataRow(Graphics g, Font font, StringFormat sf, ref float y, float left, int rowIndex)
        {
            float x = left;
            float rowH = MeasureRowHeight(g, font, rowIndex);
            var row = _dataSource.Rows[rowIndex];
            bool isEven = rowIndex % 2 == 0;

            // SolidBrush واحدة بـ using — لا تسريب
            using var backBrush = new SolidBrush(PrintWithColors ? (isEven ? RowEvenColor : RowOddColor) : Color.White);
            using var textBrush = new SolidBrush(Color.Black);
            using var gridPen = new Pen(GridColor);

            for (int i = 0; i < _dataSource.Columns.Count; i++)
            {
                string cell = row[i]?.ToString() ?? "";
                var rect = new RectangleF(x, y, _columnWidths[i], rowH);

                g.FillRectangle(backBrush, rect);
                g.DrawRectangle(gridPen, rect.X, rect.Y, rect.Width, rect.Height);
                g.DrawString(cell, font, textBrush, rect, sf);
                x += _columnWidths[i];
            }
            y += rowH;
        }

        // رقم الصفحة في أسفل كل صفحة
        private void DrawPageFooter(Graphics g, Font font, StringFormat sf, Rectangle bounds)
        {
            if (!ShowPageNumbers) return;

            string text = _totalPages > 0 ? $"Page {_currentPageNumber} of {_totalPages}" : $"Page {_currentPageNumber}";

            var rect = new RectangleF(bounds.Left, bounds.Bottom - 20, bounds.Width, 20);
            using var brush = new SolidBrush(Color.Gray);
            g.DrawString(text, font, brush, rect, sf);
        }

        // ملاحظة في آخر صفحة
        private void DrawFinalFooter(Graphics g, Font font, StringFormat sf, Rectangle bounds)
        {
            var rect = new RectangleF(bounds.Left, bounds.Bottom - 35, bounds.Width, 16);
            using var brush = new SolidBrush(Color.DimGray);
            g.DrawString(Footer, font, brush, rect, sf);
        }

        // ══════════════════════════════════════════
        // #region دوال المساعدة (Helpers)
        // ══════════════════════════════════════════

        // يُقيس ارتفاع صف حسب أطول خلية فيه
        private float MeasureRowHeight(Graphics g, Font font, int rowIndex)
        {
            float maxH = font.GetHeight() + 8;
            var row = _dataSource.Rows[rowIndex];

            for (int i = 0; i < _dataSource.Columns.Count; i++)
            {
                string cell = row[i]?.ToString() ?? "";
                float h = g.MeasureString(cell, font, (int)_columnWidths[i]).Height + 6;
                if (h > maxH) maxH = h;
            }
            return maxH;
        }

        // يُوزع عرض الأعمدة بما لا يتجاوز عرض الصفحة
        private float[] CalculateColumnWidths(Graphics g, Font headerFont, Font bodyFont, float pageWidth)
        {
            int count = _dataSource.Columns.Count;
            var widths = new float[count];

            for (int i = 0; i < count; i++)
            {
                float max = g.MeasureString(_dataSource.Columns[i].ColumnName, headerFont).Width + 40;

                foreach (DataRow row in _dataSource.Rows)
                {
                    string cell = row[i]?.ToString() ?? "";
                    float w = g.MeasureString(cell, bodyFont).Width + 40;
                    if (w > max) max = w;
                }
                widths[i] = max;
            }

            // لو المجموع يتجاوز الصفحة — وزّع نسبياً
            float total = 0;
            foreach (var w in widths) total += w;

            if (total > pageWidth)
            {
                float scale = pageWidth / total;
                for (int i = 0; i < count; i++)
                    widths[i] *= scale;
            }
            return widths;
        }

        // تقدير عدد الصفحات لـ "Page X of Y"
        private void EstimateTotalPages()
        {
            // تقدير بسيط وسريع — لا يتطلب طباعة فعلية
            _totalPages = 0;
            if (_dataSource.Rows.Count == 0) return;

            // افتراض متوسط ارتفاع صف = 20px وصفحة = 900px
            float pageH = _printDocument.DefaultPageSettings.PaperSize.Height - PrintMargins.Top - PrintMargins.Bottom;
            float rowH = BodyFontSize + 10;
            float headerH = TitleFontSize + HeaderFontSize + 40;

            int rowsPerFirstPage = (int)((pageH - headerH) / rowH);
            int rowsPerNextPage = (int)(pageH / rowH);

            if (_dataSource.Rows.Count <= rowsPerFirstPage)
                _totalPages = 1;
            else
            {
                int remaining = _dataSource.Rows.Count - rowsPerFirstPage;
                _totalPages = 1 + (int)Math.Ceiling((double)remaining / rowsPerNextPage);
            }
        }

        private bool ValidateData()
        {
            if (_dataSource.Rows.Count > 0) return true;

            MessageBox.Show("No data to print.", "Empty Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return false;
        }

        // ══════════════════════════════════════════
        // #region IDisposable
        // ══════════════════════════════════════════
        public void Dispose()
        {
            if (_disposed) return;
            _printDocument.BeginPrint -= OnBeginPrint;
            _printDocument.PrintPage -= OnPrintPage;
            _printDocument.Dispose();
            _disposed = true;
            GC.SuppressFinalize(this);
        }


    }
}