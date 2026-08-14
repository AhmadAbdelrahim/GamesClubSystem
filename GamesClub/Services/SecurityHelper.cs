using GamesClubShared.Session;
using System.Windows.Forms;

namespace GamesClub.Services
{
    /// <summary>
    /// دوال مساعدة للتحقق من الصلاحيات مع عرض رسائل للمستخدم
    /// هذا الكلاس موجود في طبقة الـ UI لأنه يستخدم MessageBox
    /// </summary>
    public static class SecurityHelper
    {
        private static bool ShowLoginRequiredMessage()
        {
            MessageBox.Show("يرجى تسجيل الدخول أولاً.", "غير مسجل الدخول", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private static bool ShowAccessDeniedMessage(string role = "")
        {
            string message = string.IsNullOrEmpty(role) ? "تم رفض الوصول! للمسؤولين فقط." : $"تم رفض الوصول! مطلوب صلاحية '{role}'.";
            MessageBox.Show(message, "غير مصرح به", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        public static bool RequireLogin()
        {
            return UserSession.IsLoggedIn() || ShowLoginRequiredMessage();
        }

        public static bool RequireAdmin()
        {
            if (!UserSession.IsLoggedIn())
                return ShowLoginRequiredMessage();

            if (UserSession.IsCurrentUserAdmin())
                return true;

            return ShowAccessDeniedMessage();
        }

        public static bool RequireRole(string role)
        {
            if (!UserSession.IsLoggedIn())
                return ShowLoginRequiredMessage();

            if (UserSession.HasRole(role))
                return true;

            return ShowAccessDeniedMessage(role);
        }
    }
}