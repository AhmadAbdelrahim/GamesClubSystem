using GamesClubShared.Models;
using System;

namespace GamesClubShared.Validators
{
    /// <summary>
    /// التحقق من صحة بيانات الدفع (PaymentModel)
    /// </summary>
    public static class PaymentValidator
    {
        public static bool IsValid(PaymentModel payment)
        {
            if (payment == null) return false;

            // المعرفات الأساسية
            if (!CommonValidations.IsValidId(payment.PaidByUserId)) return false;
            if (!CommonValidations.IsValidId(payment.SessionId)) return false;

            // المبلغ: موجب
            if (!CommonValidations.IsPositive(payment.Amount)) return false;

            // طريقة الدفع
            if (!CommonValidations.IsValidPaymentMethod(payment.PaymentMethod)) return false;

            // حالة الدفع
            if (!CommonValidations.IsValidPaymentStatus(payment.Status)) return false;

            // تاريخ الدفع: لا يمكن أن يكون مستقبلياً
            if (!CommonValidations.IsNotFutureDate(payment.PaymentDate)) return false;

            // المعرفات المرجعية (اختيارية)
            // CreatedBy, UpdatedBy يمكن أن تكون null أو موجبة

            return true;
        }

        /// <summary>
        /// التحقق من صحة تسجيل دفعة جديدة (قبل حفظها)
        /// </summary>
        public static bool IsRecordPaymentValid(int sessionId, int userId, decimal amount, string paymentMethod)
        {
            if (!CommonValidations.IsValidId(sessionId)) return false;
            if (!CommonValidations.IsValidId(userId)) return false;
            if (!CommonValidations.IsPositive(amount)) return false;
            if (!CommonValidations.IsValidPaymentMethod(paymentMethod)) return false;
            return true;
        }

        /// <summary>
        /// التحقق من صحة تطبيق الخصم
        /// </summary>
        public static bool IsApplyDiscountValid(int sessionId, decimal discountValue, string discountType, string reason, int userId)
        {
            if (!CommonValidations.IsValidId(sessionId)) return false;
            if (discountValue <= 0) return false;
            if (!CommonValidations.IsValidName(reason, 2, 500)) return false;
            if (!CommonValidations.IsValidId(userId)) return false;

            var validTypes = new[] { "Percentage", "Fixed" };
            if (!validTypes.Contains(discountType)) return false;

            return true;
        }
    }
}