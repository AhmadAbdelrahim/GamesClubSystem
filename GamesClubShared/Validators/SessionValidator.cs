using GamesClubShared.Models;
using System;

namespace GamesClubShared.Validators
{
    /// <summary>
    /// التحقق من صحة بيانات الجلسة (SessionModel)
    /// </summary>
    public static class SessionValidator
    {
        public static bool IsValid(SessionModel session)
        {
            if (session == null) return false;

            // المعرفات الأساسية
            if (!CommonValidations.IsValidId(session.GameTableId)) return false;

            // اسم اللاعب: 2-100 حرف (إلزامي)
            if (!CommonValidations.IsValidName(session.PlayerName, 2, 100)) return false;

            // PlayerId اختياري (يمكن أن يكون null)

            // وقت البدء: لا يمكن أن يكون مستقبلياً
            if (!CommonValidations.IsNotFutureDate(session.SessionStartTime)) return false;

            // وقت الانتهاء: إذا وُجد، يجب أن يكون بعد وقت البدء
            if (session.SessionEndTime.HasValue && session.SessionEndTime.Value < session.SessionStartTime)
                return false;

            // المدة بالثواني: غير سالبة
            if (!CommonValidations.IsValidSeconds(session.DurationSeconds)) return false;

            // السعر بالساعة: موجب
            if (!CommonValidations.IsPositive(session.HourlyRate)) return false;

            // المبالغ: غير سالبة
            if (!CommonValidations.IsNonNegative(session.TotalFees)) return false;
            if (!CommonValidations.IsNonNegative(session.DiscountAmount)) return false;
            if (!CommonValidations.IsNonNegative(session.NetAmount)) return false;

            // حالة الدفع
            if (!CommonValidations.IsValidPaymentStatus(session.PaymentStatus)) return false;

            // طريقة الدفع (اختيارية)
            if (!string.IsNullOrWhiteSpace(session.PaymentMethod))
            {
                if (!CommonValidations.IsValidPaymentMethod(session.PaymentMethod)) return false;
            }

            return true;
        }

        /// <summary>
        /// التحقق من صحة بدء جلسة جديدة
        /// </summary>
        public static bool IsStartSessionValid(int tableId, string playerName, int? playerId)
        {
            if (!CommonValidations.IsValidId(tableId)) return false;
            if (!CommonValidations.IsValidName(playerName, 2, 100)) return false;
            // PlayerId اختياري
            return true;
        }

        /// <summary>
        /// التحقق من صحة إنهاء جلسة
        /// </summary>
        public static bool IsEndSessionValid(int sessionId, decimal discountAmount, string paymentMethod, decimal amountPaid)
        {
            if (!CommonValidations.IsValidId(sessionId)) return false;
            if (!CommonValidations.IsNonNegative(discountAmount)) return false;
            if (!CommonValidations.IsValidPaymentMethod(paymentMethod)) return false;
            if (!CommonValidations.IsPositive(amountPaid)) return false;
            return true;
        }

        /// <summary>
        /// التحقق من صحة إلغاء جلسة
        /// </summary>
        public static bool IsCancelSessionValid(int sessionId, int canceledByUserId, string reason)
        {
            if (!CommonValidations.IsValidId(sessionId)) return false;
            if (!CommonValidations.IsValidId(canceledByUserId)) return false;
            if (!CommonValidations.IsValidName(reason, 2, 500)) return false;
            return true;
        }
    }
}