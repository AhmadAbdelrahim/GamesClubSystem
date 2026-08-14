using GamesClubShared.Models;
using System;

namespace GamesClubShared.Validators
{
    /// <summary>
    /// التحقق من صحة بيانات الملخص اليومي (DailySummaryModel)
    /// </summary>
    public static class DailySummaryValidator
    {
        public static bool IsValid(DailySummaryModel summary)
        {
            if (summary == null) return false;

            // التاريخ: يجب أن يكون تاريخاً صحيحاً (ليس مستقبلياً)
            if (summary.SummaryDate > DateTime.Now.Date) return false;

            // الأعداد: غير سالبة
            if (summary.TotalSessions < 0) return false;
            if (!CommonValidations.IsNonNegative(summary.TotalRevenue)) return false;
            if (!CommonValidations.IsNonNegative(summary.TotalDiscount)) return false;
            if (!CommonValidations.IsNonNegative(summary.TotalPending)) return false;
            if (!CommonValidations.IsNonNegative(summary.CashPayments)) return false;
            if (!CommonValidations.IsNonNegative(summary.CardPayments)) return false;
            if (!CommonValidations.IsNonNegative(summary.DigitalPayments)) return false;
            if (!CommonValidations.IsNonNegative(summary.NetProfit)) return false;

            // GeneratedByUserId اختياري
            if (summary.GeneratedByUserId.HasValue)
            {
                if (!CommonValidations.IsValidId(summary.GeneratedByUserId.Value)) return false;
            }

            return true;
        }
    }
}