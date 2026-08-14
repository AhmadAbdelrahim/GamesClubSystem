using GamesClubShared.Models;
using System;

namespace GamesClubShared.Validators
{
    /// <summary>
    /// التحقق من صحة بيانات الملخص الشهري (MonthlySummaryModel)
    /// </summary>
    public static class MonthlySummaryValidator
    {
        public static bool IsValid(MonthlySummaryModel summary)
        {
            if (summary == null) return false;

            // السنة: معقولة (2000-2100)
            if (summary.Year < 2000 || summary.Year > 2100) return false;

            // الشهر: 1-12
            if (summary.Month < 1 || summary.Month > 12) return false;

            // SummaryMonth: يجب أن يتطابق مع السنة والشهر
            var expectedMonth = $"{summary.Year:D4}-{summary.Month:D2}";
            if (summary.SummaryMonth != expectedMonth) return false;

            // الأعداد: غير سالبة
            if (summary.TotalSessions < 0) return false;
            if (!CommonValidations.IsNonNegative(summary.TotalRevenue)) return false;
            if (!CommonValidations.IsNonNegative(summary.TotalDiscount)) return false;
            if (!CommonValidations.IsNonNegative(summary.TotalPending)) return false;
            if (!CommonValidations.IsNonNegative(summary.CashPayments)) return false;
            if (!CommonValidations.IsNonNegative(summary.CardPayments)) return false;
            if (!CommonValidations.IsNonNegative(summary.DigitalPayments)) return false;
            if (!CommonValidations.IsNonNegative(summary.NetProfit)) return false;

            // متوسط مدة الجلسة: غير سالب
            if (summary.AverageSessionDuration < 0) return false;

            // المعرفات المرجعية (اختيارية)
            if (summary.GeneratedByUserId.HasValue)
            {
                if (!CommonValidations.IsValidId(summary.GeneratedByUserId.Value)) return false;
            }

            return true;
        }
    }
}