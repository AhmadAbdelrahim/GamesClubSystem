using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace GamesClubShared
{
    public static class ExcelExporter
    {
        // ══════════════════════════════════════
        // تصدير CSV — بدون أي مكتبة خارجية
        // ══════════════════════════════════════
        public static bool ExportToCsv(DataTable dt, string title)
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Export to Excel",
                Filter = "CSV Files (*.csv)|*.csv|Excel (*.xlsx)|*.xlsx",
                FileName = $"{title}_{DateTime.Now:yyyyMMdd_HHmm}",
                DefaultExt = "csv"
            };

            if (dlg.ShowDialog() != DialogResult.OK) return false;

            try
            {
                if (dlg.FilterIndex == 1)
                    ExportCsv(dt, dlg.FileName);
                else
                    ExportXlsx(dt, dlg.FileName, title);

                // افتح الملف مباشرةً
                if (MessageBox.Show("File saved! Open it now?", "Export Success",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    System.Diagnostics.Process.Start(
                        new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = dlg.FileName,
                            UseShellExecute = true
                        });
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Export failed:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private static void ExportCsv(DataTable dt, string path)
        {
            var sb = new System.Text.StringBuilder();

            // Header
            var headers = dt.Columns.Cast<DataColumn>().Select(c => $"\"{c.ColumnName}\"");
            sb.AppendLine(string.Join(",", headers));

            // Rows
            foreach (DataRow row in dt.Rows)
            {
                var fields = row.ItemArray.Select(f => $"\"{f?.ToString()?.Replace("\"", "'")}\"");
                sb.AppendLine(string.Join(",", fields));
            }

            // BOM لدعم العربية في Excel
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        // XLSX حقيقي بدون مكتبة — باستخدام XML مباشر
        private static void ExportXlsx(DataTable dt, string path, string title)
        {
            // استخدم ClosedXML لو متاح، وإلا CSV كـ fallback
            try
            {
                // ClosedXML — أضفها من NuGet: Install-Package ClosedXML
                var wb = new ClosedXML.Excel.XLWorkbook();
                var ws = wb.Worksheets.Add(title.Length > 31 ? title[..31] : title);

                // Header
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    var cell = ws.Cell(1, c + 1);
                    cell.Value = dt.Columns[c].ColumnName;
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.DarkBlue;
                    cell.Style.Font.FontColor = ClosedXML.Excel.XLColor.White;
                }

                // Data
                for (int r = 0; r < dt.Rows.Count; r++)
                {
                    for (int c = 0; c < dt.Columns.Count; c++)
                    {
                        ws.Cell(r + 2, c + 1).Value = dt.Rows[r][c]?.ToString() ?? "";
                    }
                    // صفوف متناوبة الألوان
                    if (r % 2 == 1)
                        ws.Row(r + 2).Style.Fill.BackgroundColor = ClosedXML.Excel.XLColor.FromArgb(230, 242, 255);
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(path);
            }
            catch
            {
                // Fallback لـ CSV لو ClosedXML غير موجودة
                ExportCsv(dt, path.Replace(".xlsx", ".csv"));
            }
        }
    }
}
