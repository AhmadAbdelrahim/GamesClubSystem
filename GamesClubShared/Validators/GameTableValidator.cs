using GamesClubShared.Models;
using System;

namespace GamesClubShared.Validators
{
    /// <summary>
    /// التحقق من صحة بيانات الطاولة (GameTableModel)
    /// </summary>
    public static class GameTableValidator
    {
        public static bool IsValid(GameTableModel table)
        {
            if (table == null) return false;

            // المعرفات الأساسية
            if (!CommonValidations.IsValidId(table.GameTypeId)) return false;

            // رقم الطاولة: موجب
            if (table.TableNumber <= 0) return false;

            // اسم الطاولة: 2-50 حرف
            if (!CommonValidations.IsValidName(table.TableName, 2, 50)) return false;

            // السعر بالساعة: موجب
            if (!CommonValidations.IsPositive(table.HourlyRate)) return false;

            // الموقع (اختياري)
            if (!string.IsNullOrWhiteSpace(table.Location))
            {
                if (table.Location.Length > 100) return false;
            }

            // ملاحظات (اختياري)
            if (!string.IsNullOrWhiteSpace(table.Notes))
            {
                if (table.Notes.Length > 500) return false;
            }

            return true;
        }

        /// <summary>
        /// التحقق من صحة اسم الطاولة (للبحث)
        /// </summary>
        public static bool IsTableNameValid(string tableName)
        {
            return CommonValidations.IsValidName(tableName, 2, 50);
        }
    }
}