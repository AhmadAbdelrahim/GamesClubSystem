using ClosedXML.Excel;
using QuestPDF;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using GamesClubShared.Logging;
using GamesClub_BeL.Entities;

namespace GamesClub_BeL.Services
{
    /// <summary>
    /// خدمة تصدير البيانات إلى تنسيقات مختلفة (CSV, Excel, PDF)
    /// تعتمد فقط على طبقة الأعمال (BL) وليس على الـ Repositories مباشرة
    /// </summary>
    public class ExportServiceB
    {
        private readonly Reports_BL _reportsBL;
        private readonly PLAYERS_BL _playersBL;
        private readonly WaitingQueue_BL _queueBL;

        public ExportServiceB(Reports_BL reportsBL, PLAYERS_BL playersBL, WaitingQueue_BL queueBL)
        {
            _reportsBL = reportsBL ?? throw new ArgumentNullException(nameof(reportsBL));
            _playersBL = playersBL ?? throw new ArgumentNullException(nameof(playersBL));
            _queueBL = queueBL ?? throw new ArgumentNullException(nameof(queueBL));

            // تهيئة QuestPDF مرة واحدة
            QuestPDF.Settings.License = LicenseType.Community;
        }

        // ─── تصدير تقارير الجلسات ───
        public byte[] ExportSessionsReport(DateTime from, DateTime to)
        {
            var data = _reportsBL.GetSessionsByDateRange(from, to);
            return ExportDataTableToCsv(data);
        }

        // ─── تصدير تقارير الإيرادات ───
        public byte[] ExportRevenueReport(DateTime from, DateTime to)
        {
            var data = _reportsBL.GetRevenueByDateRange(from, to);
            return ExportDataTableToCsv(data);
        }

        // ─── تصدير قائمة اللاعبين ───
        public byte[] ExportPlayersList()
        {
            var data = _playersBL.GetAllPlayers();
            return ExportDataTableToCsv(data);
        }

        // ─── تصدير قائمة الانتظار ───
        public byte[] ExportQueueList()
        {
            var data = _queueBL.GetWaitingQueue();
            return ExportDataTableToCsv(data);
        }

        // ─── تحويل DataTable إلى CSV ───
        private byte[] ExportDataTableToCsv(DataTable table)
        {
            if (table == null || table.Rows.Count == 0)
                return Array.Empty<byte>();

            var sb = new StringBuilder();

            for (int i = 0; i < table.Columns.Count; i++)
            {
                sb.Append(table.Columns[i].ColumnName);
                if (i < table.Columns.Count - 1)
                    sb.Append(",");
            }
            sb.AppendLine();

            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    var value = row[i]?.ToString() ?? "";
                    if (value.Contains(","))
                        value = $"\"{value}\"";
                    sb.Append(value);
                    if (i < table.Columns.Count - 1)
                        sb.Append(",");
                }
                sb.AppendLine();
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        // ─── تصدير إلى Excel باستخدام ClosedXML ───
        public static byte[] ExportToExcel(DataTable table, string sheetName = "Report")
        {
            if (table == null || table.Rows.Count == 0)
                return Array.Empty<byte>();

            try
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add(sheetName);

                worksheet.Cell(1, 1).InsertTable(table);

                var headerRange = worksheet.Range(1, 1, 1, table.Columns.Count);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
                headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                worksheet.Columns().AdjustToContents();

                using var stream = new MemoryStream();
                workbook.SaveAs(stream);
                return stream.ToArray();
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ ExportToExcel: {ex.Message}");
                return Array.Empty<byte>();
            }
        }

        // ─── تصدير إلى PDF باستخدام QuestPDF ─── (النسخة المصححة)
        public byte[] ExportToPdf(DataTable table, string title = "Report")
        {
            if (table == null || table.Rows.Count == 0)
                return Array.Empty<byte>();

            try
            {
                var headers = table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();
                var rows = new List<List<string>>();

                foreach (DataRow row in table.Rows)
                {
                    var rowData = new List<string>();
                    foreach (DataColumn col in table.Columns)
                    {
                        rowData.Add(row[col]?.ToString() ?? "");
                    }
                    rows.Add(rowData);
                }

                var document = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Margin(50);
                        page.Size(PageSizes.A4);

                        page.Header()
                            .Text(title)
                            .FontSize(20)
                            .Bold()
                            .FontColor(Colors.Blue.Darken2)
                            .AlignCenter();

                        page.Content()
                            .PaddingVertical(20)
                            .Table(tableComponent =>
                            {
                                tableComponent.ColumnsDefinition(columns =>
                                {
                                    foreach (var _ in headers)
                                        columns.RelativeColumn();
                                });

                                // ✅ الرأس (Header)
                                tableComponent.Header(header =>
                                {
                                    foreach (var headerText in headers)
                                    {
                                        header.Cell().Element(container =>
                                        {
                                            container.Background(Colors.Blue.Darken2)
                                                     .Padding(5)
                                                     .Border(1)
                                                     .BorderColor(Colors.Blue.Darken3)
                                                     .Text(headerText)
                                                     .Bold()
                                                     .FontSize(12)
                                                     .FontColor(Colors.White)
                                                     .AlignCenter();
                                        });
                                    }
                                });

                                // ✅ البيانات (Data)
                                foreach (var row in rows)
                                {
                                    foreach (var cellValue in row)
                                    {
                                        tableComponent.Cell().Element(container =>
                                        {
                                            container.Padding(5)
                                                     .Border(1)
                                                     .BorderColor(Colors.Grey.Lighten2)
                                                     .Text(cellValue)
                                                     .FontSize(10)
                                                     .AlignCenter();
                                        });
                                    }
                                }
                            });

                        page.Footer()
                            .AlignCenter()
                            .Text($"Generated on {DateTime.Now:dd/MM/yyyy HH:mm}")
                            .FontSize(8)
                            .FontColor(Colors.Grey.Medium);
                    });
                });

                using var stream = new MemoryStream();
                document.GeneratePdf(stream);
                return stream.ToArray();
            }
            catch (Exception ex)
            {
                Logger.Log($"❌ ExportToPdf: {ex.Message}");
                return Array.Empty<byte>();
            }
        }

        public enum ExportFormat { Csv, Excel, Pdf }
        // تحديد نوع الملف من الامتداد
        public byte[] Export(DataTable table, ExportFormat format, string title = "Report", string sheetName = "Sheet1")
        {
            return format switch
            {
                ExportFormat.Csv => ExportDataTableToCsv(table),
                ExportFormat.Excel => ExportToExcel(table, sheetName),
                ExportFormat.Pdf => ExportToPdf(table, title),
                _ => throw new NotSupportedException($"Format {format} is not supported.")
            };
        }
    }
}