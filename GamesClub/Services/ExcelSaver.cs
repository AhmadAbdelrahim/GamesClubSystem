using System.Data;
using GamesClub_BeL.Services;

namespace GamesClub.Services
{
    public static class ExcelSaver
    {
        public static void Save(DataTable? data, string name)
        {
            if (data == null || data.Rows.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات للتصدير.");
                return;
            }

            using var dialog = new SaveFileDialog { Filter = "Excel|*.xlsx", FileName = $"{name}.xlsx" };
            if (dialog.ShowDialog() != DialogResult.OK) return;

            try
            {
                byte[] bytes = ExportServiceB.ExportToExcel(data);
                if (bytes.Length == 0) throw new InvalidOperationException("تعذر إنشاء الملف.");

                File.WriteAllBytes(dialog.FileName, bytes);
                MessageBox.Show("تم الحفظ بنجاح.");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
            {
                MessageBox.Show($"تعذر الحفظ. تأكد أن الملف غير مفتوح.\n{ex.Message}");
            }
        }
    }
}