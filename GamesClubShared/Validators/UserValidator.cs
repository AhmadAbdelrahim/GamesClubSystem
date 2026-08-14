
using GamesClubShared.Models;

namespace GamesClubShared.Validators
{
    /// <summary>
    /// التحقق من صحة بيانات المستخدم (UserModel)
    /// </summary>
    public static class UserValidator
    {
        public static bool IsValid(UserModel user)
        {
            if (user == null) return false;

            // اسم المستخدم: 3-50 حرف
            if (!CommonValidations.IsValidName(user.Username, 3, 50)) return false;

            // الاسم الكامل: 3-100 حرف
            if (!CommonValidations.IsValidName(user.FullName, 3, 100)) return false;

            // كلمة المرور: 8 أحرف على الأقل (عند الإضافة فقط، وليس التحديث)
            // ملاحظة: في حالة التحديث، قد تكون كلمة المرور مشفرة ولا نتحقق منها

            // البريد الإلكتروني
            if (!CommonValidations.IsValidEmail(user.Email)) return false;

            // رقم الهاتف
            if (!CommonValidations.IsValidPhone(user.PhoneNumber)) return false;

            // الدور (Role) يجب أن يكون أحد القيم المحددة
            if (string.IsNullOrWhiteSpace(user.Role)) return false;
            var validRoles = new[] { "Admin", "Cashier", "Manager" };
            if (!validRoles.Contains(user.Role)) return false;

            return true;
        }

        /// <summary>
        /// التحقق من صحة بيانات تسجيل الدخول (الاسم وكلمة المرور فقط)
        /// </summary>
        public static bool IsLoginValid(string username, string password)
        {
            return !string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password);
        }

        /// <summary>
        /// التحقق من صحة اسم المستخدم فقط (للبحث)
        /// </summary>
        public static bool IsUsernameValid(string username)
        {
            return CommonValidations.IsValidName(username, 3, 50);
        }

        /// <summary>
        /// التحقق من صحة كلمة المرور الجديدة
        /// </summary>
        public static bool IsNewPasswordValid(string password)
        {
            return CommonValidations.IsStrongPassword(password);
        }
    }
}