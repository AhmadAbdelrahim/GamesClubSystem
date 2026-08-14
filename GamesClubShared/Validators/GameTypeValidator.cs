using GamesClubShared.Models;
using System;

namespace GamesClubShared.Validators
{
    /// <summary>
    /// التحقق من صحة بيانات نوع اللعبة (GameTypeModel)
    /// </summary>
    public static class GameTypeValidator
    {
        public static bool IsValid(GameTypeModel gameType)
        {
            if (gameType == null) return false;

            // الاسم: 2-50 حرف
            if (!CommonValidations.IsValidName(gameType.Name, 2, 50)) return false;

            // الوصف (اختياري)
            if (!string.IsNullOrWhiteSpace(gameType.Description))
            {
                if (gameType.Description.Length > 500) return false;
            }

            // الأيقونة واللون (اختياريان)
            if (!string.IsNullOrWhiteSpace(gameType.Icon))
            {
                if (gameType.Icon.Length > 200) return false;
            }

            if (!string.IsNullOrWhiteSpace(gameType.Color))
            {
                if (gameType.Color.Length > 20) return false;
            }

            // ترتيب العرض: غير سالب
            if (gameType.DisplayOrder < 0) return false;

            return true;
        }

        /// <summary>
        /// التحقق من صحة اسم نوع اللعبة (للبحث)
        /// </summary>
        public static bool IsGameTypeNameValid(string name)
        {
            return CommonValidations.IsValidName(name, 2, 50);
        }
    }
}