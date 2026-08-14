using GamesClubShared.Models;
using System;

namespace GamesClubShared.Validators
{
    /// <summary>
    /// التحقق من صحة بيانات سجل التدقيق (AuditLogModel)
    /// </summary>
    public static class AuditLogValidator
    {
        public static bool IsValid(AuditLogModel log)
        {
            if (log == null) return false;

            // المعرفات الأساسية
            if (!CommonValidations.IsValidId(log.UserId)) return false;

            // الإجراء: مطلوب
            if (!CommonValidations.IsValidName(log.Action, 2, 50)) return false;

            // نوع الكيان (اختياري)
            if (!string.IsNullOrWhiteSpace(log.EntityType))
            {
                if (log.EntityType.Length > 50) return false;
            }

            // معرف الكيان (اختياري)
            if (log.EntityId.HasValue && !CommonValidations.IsValidId(log.EntityId.Value)) return false;

            // القيم القديمة والجديدة (اختيارية) - يمكن أن تكون كبيرة (JSON)
            // السبب، IP، التفاصيل (اختيارية)

            // التاريخ: لا يمكن أن يكون مستقبلياً
            if (!CommonValidations.IsNotFutureDate(log.Timestamp)) return false;

            return true;
        }

        /// <summary>
        /// التحقق من صحة تسجيل حدث جديد في AuditLog
        /// </summary>
        public static bool IsAddLogValid(int userId, string action, string entityType, int? entityId)
        {
            if (!CommonValidations.IsValidId(userId)) return false;
            if (!CommonValidations.IsValidName(action, 2, 50)) return false;
            // EntityType اختياري
            // EntityId اختياري
            return true;
        }
    }
}