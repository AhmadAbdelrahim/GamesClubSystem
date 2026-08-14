using GamesClubShared.Models;
using System;

namespace GamesClubShared.Validators
{
    /// <summary>
    /// التحقق من صحة بيانات عنصر الانتظار (QueueItemModel)
    /// </summary>
    public static class QueueItemValidator
    {
        public static bool IsValid(WaitingQueueModel item)
        {
            if (item == null) return false;

            // اسم اللاعب: 2-100 حرف
            if (!CommonValidations.IsValidName(item.PlayerName, 2, 100)) return false;

            // نوع اللعبة: موجبة
            if (!CommonValidations.IsValidId(item.GameTypeId)) return false;

            // PlayerId اختياري

            // تفضيل الطاولة (اختياري)
            if (!string.IsNullOrWhiteSpace(item.TablePref))
            {
                var validPrefs = new[] { "Any", "PoolOnly", "PS2" };
                if (!validPrefs.Contains(item.TablePref)) return false;
            }

            // الموضع: غير سالب
            if (item.Position < 0) return false;

            // الحالة
            if (!CommonValidations.IsValidQueueStatus(item.Status)) return false;

            // وقت الانتظار المقدر (اختياري)
            if (item.EstimatedWaitTime.HasValue && item.EstimatedWaitTime.Value < 0) return false;

            // التواريخ: لا يمكن أن تكون مستقبلية
            if (!CommonValidations.IsNotFutureDate(item.AddedAt)) return false;

            return true;
        }

        /// <summary>
        /// التحقق من صحة إضافة لاعب إلى قائمة الانتظار
        /// </summary>
        public static bool IsAddToQueueValid(string playerName, string tablePref, int? playerId, int gameTypeId)
        {
            if (!CommonValidations.IsValidName(playerName, 2, 100)) return false;
            if (!CommonValidations.IsValidId(gameTypeId)) return false;
            // PlayerId اختياري
            // TablePref اختياري
            return true;
        }
    }
}