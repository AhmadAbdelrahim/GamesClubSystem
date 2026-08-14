
using GamesClubShared.Models;

namespace GamesClubShared.Validators
{
    /// <summary>
    /// التحقق من صحة بيانات اللاعب (PlayerModel)
    /// </summary>
    public static class PlayerValidator
    {
        public static bool IsValid(PlayerModel player)
        {
            if (player == null) return false;

            // اسم اللاعب: 2-100 حرف
            if (!CommonValidations.IsValidName(player.PlayerName, 2, 100)) return false;

            // البريد الإلكتروني (اختياري)
            if (!CommonValidations.IsValidEmail(player.Email)) return false;

            // رقم الهاتف (اختياري)
            if (!CommonValidations.IsValidPhone(player.PhoneNumber)) return false;

            // الخصم: 0-100%
            if (!CommonValidations.IsPercentage(player.DiscountPercentage)) return false;

            // إجمالي الإنفاق: غير سالب
            if (!CommonValidations.IsNonNegative(player.TotalSpent)) return false;

            // عدد الجلسات: غير سالب
            if (player.TotalSessions < 0) return false;

            // المعرفات المرجعية (اختيارية)
            // PreferredGameTypeId, PreferredTableId يمكن أن تكون null أو موجبة

            return true;
        }

        /// <summary>
        /// التحقق من صحة اسم اللاعب فقط (للبحث)
        /// </summary>
        public static bool IsPlayerNameValid(string playerName)
        {
            return CommonValidations.IsValidName(playerName, 2, 100);
        }
    }
}